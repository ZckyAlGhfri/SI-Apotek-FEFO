using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSentinel.Data;
using PharmaSentinel.DTOs;
using PharmaSentinel.Models.Entities;
using PharmaSentinel.Models.ViewModels;
using PharmaSentinel.Services;

namespace PharmaSentinel.Controllers
{
    public class TutupShiftRequestDto
    {
        public decimal TotalFisikLaci { get; set; }
        public string? Catatan { get; set; }
    }

    [Authorize(Roles = "Kasir,Admin")]
    public class KasirController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFEFOEngineService _fefoService;

        public KasirController(AppDbContext context, IFEFOEngineService fefoService)
        {
            _context = context;
            _fefoService = fefoService;
        }

        // GET: /Kasir/Index (Meja Kasir POS dengan Gerbang Buka Shift)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            var username = User.Identity?.Name ?? "kasir";
            var currentUser = await _context.Pengguna.FirstOrDefaultAsync(u => u.Username == username);
            int userId = currentUser?.IdPengguna ?? 1;
            string namaLengkap = currentUser?.NamaLengkap ?? "Petugas Kasir";

            // Cek apakah kasir sudah memiliki sesi shift berstatus "Aktif"
            var sesiAktif = await _context.SesiShift
                .Where(s => s.IdPengguna == userId && s.Status == "Aktif")
                .OrderByDescending(s => s.WaktuBuka)
                .FirstOrDefaultAsync();

            bool isShiftAktif = (sesiAktif != null);
            int totalNota = 0;
            decimal totalOmzet = 0;

            if (sesiAktif != null)
            {
                // Hitung transaksi KHUSUS yang terikat pada IdSesi aktif ini
                var shiftTrx = await _context.Penjualan
                    .Where(p => p.IdSesi == sesiAktif.IdSesi)
                    .ToListAsync();

                totalNota = shiftTrx.Count;
                totalOmzet = shiftTrx.Sum(p => p.TotalBayar);
            }

            var kategoriList = await _context.Kategori
                .Select(k => k.NamaKategori)
                .ToListAsync();

            var obatListRaw = await _context.Obat
                .Include(o => o.Kategori)
                .Include(o => o.DaftarBatch)
                .ToListAsync();

            var katalogPos = new List<ObatPosItemDto>();

            foreach (var obat in obatListRaw)
            {
                var activeBatches = obat.DaftarBatch
                    .Where(b => b.StokSisa > 0 && b.TanggalKadaluwarsa > today)
                    .OrderBy(b => b.TanggalKadaluwarsa)
                    .ToList();

                int totalStok = activeBatches.Sum(b => b.StokSisa);

                if (activeBatches.Any())
                {
                    var closest = activeBatches.First();
                    katalogPos.Add(new ObatPosItemDto
                    {
                        IdObat = obat.IdObat,
                        KodeObat = obat.KodeObat,
                        NamaObat = obat.NamaObat,
                        Kategori = obat.Kategori?.NamaKategori ?? "Umum",
                        BentukSediaan = obat.BentukSediaan,
                        HargaJual = obat.HargaJual,
                        TotalStok = totalStok,
                        StokMinimumAlert = obat.StokMinimumAlert,
                        ClosestBatchNo = closest.NomorBatch,
                        ClosestBatchED = closest.TanggalKadaluwarsa.ToString("dd MMM yyyy"),
                        ClosestBatchEDIso = closest.TanggalKadaluwarsa.ToString("yyyy-MM-dd"),
                        Batches = activeBatches.Select(b => new BatchItemPosDto
                        {
                            BatchNo = b.NomorBatch,
                            EdFormatted = b.TanggalKadaluwarsa.ToString("dd MMM yyyy"),
                            Stock = b.StokSisa
                        }).ToList()
                    });
                }
            }

            var viewModel = new KasirPosViewModel
            {
                IsShiftAktif = isShiftAktif,
                IdSesiAktif = sesiAktif?.IdSesi ?? 0,
                ModalAwalAktif = sesiAktif?.ModalAwal ?? 100000,
                NamaKasir = namaLengkap,
                TotalNotaShift = totalNota,
                TotalOmzetShift = totalOmzet,
                DaftarKategori = kategoriList,
                KatalogObat = katalogPos
            };

            return View(viewModel);
        }

        // POST: /Kasir/BukaShiftBaru (Admin-Locked Float = Rp 100.000)
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> BukaShiftBaru()
        {
            var username = User.Identity?.Name ?? "kasir";
            var user = await _context.Pengguna.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return Json(new { isSukses = false, pesan = "Akun tidak ditemukan!" });

            var existingActive = await _context.SesiShift
                .AnyAsync(s => s.IdPengguna == user.IdPengguna && s.Status == "Aktif");

            if (existingActive)
            {
                return Json(new { isSukses = false, pesan = "Anda masih memiliki shift yang berstatus Aktif!" });
            }

            decimal modalTetapManajemen = 100000m;

            var newSesi = new SesiShift
            {
                IdPengguna = user.IdPengguna,
                WaktuBuka = DateTime.Now,
                ModalAwal = modalTetapManajemen,
                Status = "Aktif"
            };

            _context.SesiShift.Add(newSesi);
            await _context.SaveChangesAsync();

            return Json(new { isSukses = true, pesan = $"Shift baru #{newSesi.IdSesi} berhasil dibuka dengan Modal Awal Rp 100.000! Selamat bertugas." });
        }

        // POST: /Kasir/Checkout
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            var username = User.Identity?.Name ?? "kasir";
            var user = await _context.Pengguna.FirstOrDefaultAsync(u => u.Username == username);
            int userId = user?.IdPengguna ?? 1;

            var hasil = await _fefoService.EksekusiPenjualanAsync(userId, request);
            return Json(hasil);
        }

        // GET: /Kasir/RiwayatShift (Hanya Menampilkan Transaksi Sesi Shift Aktif)
        [HttpGet]
        public async Task<IActionResult> RiwayatShift()
        {
            var username = User.Identity?.Name ?? "kasir";
            var user = await _context.Pengguna.FirstOrDefaultAsync(u => u.Username == username);
            int userId = user?.IdPengguna ?? 1;

            var sesiAktif = await _context.SesiShift
                .Where(s => s.IdPengguna == userId && s.Status == "Aktif")
                .OrderByDescending(s => s.WaktuBuka)
                .FirstOrDefaultAsync();

            if (sesiAktif == null)
            {
                return View(new KasirRiwayatShiftViewModel
                {
                    IsShiftAktif = false,
                    ModalAwalAktif = 100000,
                    TotalNota = 0,
                    TotalOmzet = 0,
                    DaftarTransaksi = new List<RiwayatTrxDto>()
                });
            }

            var transaksiList = await _context.Penjualan
                .IgnoreQueryFilters()
                .Where(p => p.IdSesi == sesiAktif.IdSesi)
                .Include(p => p.DetailItems)
                    .ThenInclude(d => d.BatchObat)
                        .ThenInclude(b => b!.Obat)
                .OrderByDescending(p => p.TanggalTransaksi)
                .ToListAsync();

            var dtoList = transaksiList.Select(p => new RiwayatTrxDto
            {
                Id = p.IdPenjualan,
                NoFaktur = p.NoFaktur,
                WaktuIso = p.TanggalTransaksi.ToString("yyyy-MM-ddTHH:mm:ss"),
                WaktuFmt = p.TanggalTransaksi.ToString("HH:mm") + " WIB",
                WaktuFull = p.TanggalTransaksi.ToString("dd/MM/yyyy HH:mm"),
                TotalBayar = p.TotalBayar,
                IsSplit = p.DetailItems.Count > 1,
                Items = p.DetailItems.Select(d => new RiwayatItemDto
                {
                    NamaObat = d.BatchObat?.Obat?.NamaObat ?? "Obat",
                    Jumlah = d.Jumlah,
                    NoBatch = d.BatchObat?.NomorBatch ?? "-",
                    Ed = d.BatchObat?.TanggalKadaluwarsa.ToString("dd MMM yyyy") ?? "-",
                    Subtotal = d.Subtotal
                }).ToList()
            }).ToList();

            var viewModel = new KasirRiwayatShiftViewModel
            {
                IsShiftAktif = true,
                ModalAwalAktif = sesiAktif.ModalAwal,
                TotalNota = dtoList.Count,
                TotalOmzet = dtoList.Sum(t => t.TotalBayar),
                DaftarTransaksi = dtoList
            };

            return View(viewModel);
        }

        // GET: /Kasir/CekStok
        [HttpGet]
        public async Task<IActionResult> CekStok()
        {
            var today = DateTime.Today;

            var obatList = await _context.Obat
                .Include(o => o.Kategori)
                .Include(o => o.DaftarBatch)
                .ToListAsync();

            var result = obatList.Select(o => {
                var activeBatches = o.DaftarBatch
                    .Where(b => b.StokSisa > 0 && b.TanggalKadaluwarsa > today)
                    .OrderBy(b => b.TanggalKadaluwarsa)
                    .ToList();

                var closest = activeBatches.FirstOrDefault();

                return new ObatPosItemDto
                {
                    IdObat = o.IdObat,
                    KodeObat = o.KodeObat,
                    NamaObat = o.NamaObat,
                    BentukSediaan = o.BentukSediaan,
                    Kategori = o.Kategori?.NamaKategori ?? "Umum",
                    HargaJual = o.HargaJual,
                    TotalStok = activeBatches.Sum(b => b.StokSisa),
                    StokMinimumAlert = o.StokMinimumAlert,
                    ClosestBatchNo = closest?.NomorBatch ?? "-",
                    ClosestBatchED = closest?.TanggalKadaluwarsa.ToString("dd MMM yyyy") ?? "Habis",
                    ClosestBatchEDIso = closest?.TanggalKadaluwarsa.ToString("yyyy-MM-dd") ?? "9999-12-31"
                };
            }).ToList();

            ViewBag.DaftarKategori = await _context.Kategori
                .Select(k => k.NamaKategori)
                .ToListAsync();

            return View(result);
        }

        // POST: /Kasir/ProsesTutupShift (Terkunci Ketat: Anti-Klik Ganda & Anti-Sesi Hantu)
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ProsesTutupShift([FromBody] TutupShiftRequestDto request)
        {
            var username = User.Identity?.Name ?? "kasir";
            var user = await _context.Pengguna.FirstOrDefaultAsync(u => u.Username == username);
            int userId = user?.IdPengguna ?? 2;
            var now = DateTime.Now;

            var sesiAktif = await _context.SesiShift
                .Where(s => s.IdPengguna == userId && s.Status == "Aktif")
                .OrderByDescending(s => s.WaktuBuka)
                .FirstOrDefaultAsync();

            if (sesiAktif == null)
            {
                return Json(new { isSukses = false, pesan = "Tidak ada shift aktif yang bisa ditutup! Sesi Anda sebelumnya sudah tertutup." });
            }

            var trxSesi = await _context.Penjualan
                .Where(p => p.IdSesi == sesiAktif.IdSesi)
                .ToListAsync();

            decimal totalPenjualan = trxSesi.Sum(p => p.TotalBayar);
            decimal totalTunai = totalPenjualan;
            decimal uangHarusnya = sesiAktif.ModalAwal + totalTunai;
            decimal selisih = request.TotalFisikLaci - uangHarusnya;

            sesiAktif.WaktuTutup = now;
            sesiAktif.TotalPenjualanTunai = totalTunai;
            sesiAktif.TotalPenjualanQris = 0;
            sesiAktif.TotalFisikLaci = request.TotalFisikLaci;
            sesiAktif.SelisihKas = selisih;
            sesiAktif.Status = "Menunggu_Audit";
            sesiAktif.CatatanKasir = request.Catatan;

            await _context.SaveChangesAsync();

            return Json(new { 
                isSukses = true, 
                pesan = $"Sesi Shift #{sesiAktif.IdSesi} resmi ditutup dan diserahkan ke antrean Audit Supervisor. Laci kasir Anda kini telah di-reset bersih." 
            });
        }

        // GET: /Kasir/CetakStruk?idPenjualan=...
        [HttpGet]
        public async Task<IActionResult> CetakStruk(int idPenjualan)
        {
            var trx = await _context.Penjualan
                .IgnoreQueryFilters()
                .Include(p => p.Pengguna)
                .Include(p => p.DetailItems)
                    .ThenInclude(d => d.BatchObat)
                        .ThenInclude(b => b!.Obat)
                .FirstOrDefaultAsync(p => p.IdPenjualan == idPenjualan);

            if (trx == null) return NotFound("Faktur transaksi tidak ditemukan.");
            return View(trx);
        }
    }
}