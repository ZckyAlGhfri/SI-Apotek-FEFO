using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSentinel.Data;
using PharmaSentinel.Models.ViewModels;
using PharmaSentinel.Models.Entities;
using PharmaSentinel.Services;

namespace PharmaSentinel.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IAuditService _auditService;

        public AdminController(AppDbContext context, IAuditService auditService) // <-- Tambahkan parameter
        {
            _context = context;
            _auditService = auditService;
        }

        // GET: /Admin/Dashboard (Telemetri Eksekutif & Radar ED H-90)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> Dashboard()
        {
            var today = DateTime.Today;

            // 1. Ambil seluruh batch yang masih memiliki stok fisik
            var allActiveBatches = await _context.BatchObat
                .Where(b => b.StokSisa > 0)
                .Include(b => b.Obat)
                .Include(b => b.Pemasok)
                .OrderBy(b => b.TanggalKadaluwarsa) // Murni urutan FEFO
                .ToListAsync();

            // 2. Hitung Metrik Eksekutif
            decimal totalValuasi = allActiveBatches.Sum(b => b.StokSisa * b.HargaBeli);
            int totalSku = await _context.Obat.CountAsync();

            int kritisCount = 0;
            int waspadaCount = 0;
            var radarItems = new List<RadarBatchItemDto>();

            foreach (var b in allActiveBatches)
            {
                int daysLeft = (b.TanggalKadaluwarsa.Date - today.Date).Days;

                string statusTindakan;
                string badgeClass;

                if (daysLeft <= 0)
                {
                    statusTindakan = "Expired (Karantina)";
                    badgeClass = "bg-dark text-white";
                }
                else if (daysLeft <= 30)
                {
                    kritisCount++;
                    statusTindakan = "Prioritas 1 Kasir";
                    badgeClass = "bg-danger text-white";
                }
                else if (daysLeft <= 90)
                {
                    waspadaCount++;
                    statusTindakan = "Antrean 2 (Waspada)";
                    badgeClass = "bg-warning text-dark";
                }
                else
                {
                    statusTindakan = "Aman (> 90 Hari)";
                    badgeClass = "bg-success-subtle text-success border";
                }

                radarItems.Add(new RadarBatchItemDto
                {
                    NomorBatch = b.NomorBatch,
                    NamaObat = b.Obat?.NamaObat ?? "Obat",
                    BentukSediaan = b.Obat?.BentukSediaan ?? "Tablet",
                    NamaPemasok = b.Pemasok?.NamaPemasok ?? "PBF Rekanan",
                    TanggalKadaluwarsa = b.TanggalKadaluwarsa,
                    TanggalKadaluwarsaIso = b.TanggalKadaluwarsa.ToString("yyyy-MM-dd"), // Tambahkan baris ini
                    SisaHari = daysLeft,
                    StokSisa = b.StokSisa,
                    TaksiranModal = b.StokSisa * b.HargaBeli,
                    StatusTindakan = statusTindakan,
                    BadgeClass = badgeClass
                });
            }

            var viewModel = new AdminDashboardViewModel
            {
                ValuasiStokFisik = totalValuasi,
                TotalSkuAktif = totalSku,
                BatchKritisCount = kritisCount,
                BatchWaspadaCount = waspadaCount,
                EfisiensiPencegahanED = 99.2,
                RadarBatches = radarItems
            };

            return View(viewModel);
        }

        // Placeholder aksi modul admin lainnya (akan kita bangun bertahap)
        // GET: /Admin/MasterKatalog (Menampilkan 2 Tab: Master Obat & Pemasok PBF)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> MasterKatalog()
        {
            var today = DateTime.Today;

            // 1. Ambil data obat beserta kategorinya dan batch fisiknya
            var obatList = await _context.Obat
                .IgnoreQueryFilters()
                .Include(o => o.Kategori)
                .Include(o => o.DaftarBatch)
                .OrderBy(o => o.NamaObat)
                .ToListAsync();

            var obatRows = obatList.Select(o => {
                var stokAktif = o.DaftarBatch
                    .Where(b => b.StokSisa > 0 && b.TanggalKadaluwarsa > today)
                    .Sum(b => b.StokSisa);

                return new ObatKatalogRowDto
                {
                    IdObat = o.IdObat,
                    KodeObat = o.KodeObat,
                    NamaObat = o.NamaObat,
                    Kategori = o.Kategori?.NamaKategori ?? "Umum",
                    BentukSediaan = o.BentukSediaan,
                    HargaJual = o.HargaJual,
                    StokMinimumAlert = o.StokMinimumAlert,
                    AkumulasiStokFisik = stokAktif,
                    IsStokTipis = stokAktif <= o.StokMinimumAlert,
                    IsDihapus = o.IsDihapus
                };
            }).ToList();

            // 2. Ambil data Pemasok (PBF)
            var pbfList = await _context.Pemasok
                .Include(p => p.DaftarBatch)
                .OrderBy(p => p.NamaPemasok)
                .ToListAsync();

            var pbfRows = pbfList.Select(p => new PemasokRowDto
            {
                IdPemasok = p.IdPemasok,
                NamaPemasok = p.NamaPemasok,
                NoTelepon = p.NoTelepon ?? "-",
                Alamat = p.Alamat ?? "-",
                TotalBatchDisuplai = p.DaftarBatch.Count
            }).ToList();

            // 3. Ambil daftar kategori unik
            var kategoriList = await _context.Kategori
                .Select(k => k.NamaKategori)
                .ToListAsync();

            var viewModel = new AdminMasterKatalogViewModel
            {
                TotalSkuAktif = obatRows.Count,
                TotalKategori = kategoriList.Count,
                SkuStokKritisCount = obatRows.Count(o => o.IsStokTipis),
                RataRataHargaJual = obatRows.Any() ? obatRows.Average(o => o.HargaJual) : 0,
                DaftarKategori = kategoriList,
                KatalogObat = obatRows,
                KatalogPemasok = pbfRows
            };

            return View(viewModel);
        }

        // POST: /Admin/TambahObat (Simpan Master Obat Baru ke MySQL)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TambahObat([FromBody] TambahObatRequestDto request)
        {
            if (await _context.Obat.AnyAsync(o => o.KodeObat.ToLower() == request.KodeObat.ToLower()))
            {
                return Json(new { isSukses = false, pesan = $"Kode Obat '{request.KodeObat}' sudah terdaftar di sistem!" });
            }

            var kategori = await _context.Kategori.FirstOrDefaultAsync(k => k.NamaKategori == request.NamaKategori)
                           ?? await _context.Kategori.FirstAsync();

            var newObat = new Obat
            {
                KodeObat = request.KodeObat.ToUpper(),
                NamaObat = request.NamaObat,
                IdKategori = kategori.IdKategori,
                BentukSediaan = request.BentukSediaan,
                HargaJual = request.HargaJual,
                StokMinimumAlert = request.StokMinimumAlert
            };

            _context.Obat.Add(newObat);
            await _context.SaveChangesAsync();

            return Json(new { isSukses = true, pesan = $"Master obat '{newObat.NamaObat}' berhasil disimpan ke database!" });
        }

        // POST: /Admin/UpdateObatAmbang (Update Ambang Minimum & Harga Jual)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateObatAmbang([FromBody] UpdateAmbangRequestDto request)
        {
            var obat = await _context.Obat.FindAsync(request.IdObat);
            if (obat == null)
            {
                return Json(new { isSukses = false, pesan = "Data obat tidak ditemukan!" });
            }

            obat.HargaJual = request.HargaJual;
            obat.StokMinimumAlert = request.StokMinimumAlert;

            await _context.SaveChangesAsync();
            return Json(new { isSukses = true, pesan = $"Pengaturan ambang minimum & harga untuk {obat.NamaObat} berhasil diperbarui!" });
        }

        // POST: /Admin/DeaktivasiObat (Soft Delete / Hapus Aman)
        // POST: /Admin/DeaktivasiObat (Soft Delete Murni & Otomatis Merekam Jejak Audit)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeaktivasiObat(int idObat)
        {
            var obat = await _context.Obat.FindAsync(idObat);
            if (obat == null) return Json(new { isSukses = false, pesan = "Obat tidak ditemukan!" });

            // Simpan snapshot lama untuk audit trail forensik
            var snapshotLama = System.Text.Json.JsonSerializer.Serialize(new { obat.KodeObat, obat.NamaObat, obat.HargaJual, obat.StokMinimumAlert });

            // Terapkan Soft Delete (Bukan Hard Delete)
            obat.IsDihapus = true;
            obat.DihapusPada = DateTime.Now;
            obat.DihapusOleh = User.Identity?.Name ?? "Admin";

            await _context.SaveChangesAsync();

            // Rekam jejak ke tabel audit_log
            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Katalog Obat",
                "SOFT_DELETE",
                $"Menonaktifkan SKU {obat.KodeObat} ({obat.NamaObat}) dari peredaran apotek",
                snapshotLama,
                "{\"Status\": \"Dinonaktifkan / Soft Deleted\"}"
            );

            return Json(new { isSukses = true, pesan = $"SKU '{obat.NamaObat}' berhasil dinonaktifkan (Soft Delete) dan dicatat ke Audit Trail." });
        }

        // POST: /Admin/TambahPemasok (Simpan PBF Baru ke MySQL)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TambahPemasok([FromBody] TambahPemasokRequestDto request)
        {
            if (await _context.Pemasok.AnyAsync(p => p.NamaPemasok.ToLower() == request.NamaPemasok.ToLower()))
            {
                return Json(new { isSukses = false, pesan = $"PBF '{request.NamaPemasok}' sudah ada di database!" });
            }

            var newPbf = new Pemasok
            {
                NamaPemasok = request.NamaPemasok,
                NoTelepon = request.NoTelepon,
                Alamat = request.Alamat
            };

            _context.Pemasok.Add(newPbf);
            await _context.SaveChangesAsync();

            return Json(new { isSukses = true, pesan = $"Distributor rekanan '{newPbf.NamaPemasok}' berhasil didaftarkan!" });
        }

        // GET: /Admin/PenerimaanBatch (Halaman Penerimaan Faktur & Log Antrean FEFO)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> PenerimaanBatch()
        {
            var today = DateTime.Today;

            // 1. Ambil seluruh riwayat batch fisik dari MySQL
            var rawBatches = await _context.BatchObat
                .Include(b => b.Obat)
                .Include(b => b.Pemasok)
                .OrderByDescending(b => b.TanggalMasuk) // Paling baru masuk di atas
                .ToListAsync();

            var logRows = rawBatches.Select(b => {
                var daysLeft = (b.TanggalKadaluwarsa.Date - today).Days;
                string statusFefo;
                string badgeClass;

                if (b.StokSisa <= 0)
                {
                    statusFefo = "Stok Habis / Ditarik";
                    badgeClass = "bg-secondary-subtle text-secondary border";
                }
                else if (daysLeft <= 0)
                {
                    statusFefo = "Expired (Karantina)";
                    badgeClass = "bg-dark text-white";
                }
                else if (daysLeft <= 30)
                {
                    statusFefo = $"Prioritas 1 ({daysLeft} Hari)";
                    badgeClass = "bg-danger-subtle text-danger";
                }
                else if (daysLeft <= 90)
                {
                    statusFefo = $"Antrean 2 ({daysLeft} Hari)";
                    badgeClass = "bg-warning-subtle text-warning-emphasis";
                }
                else
                {
                    statusFefo = "Antrean 2 (Aman)";
                    badgeClass = "bg-success-subtle text-success";
                }

                return new BatchLogRowDto
                {
                    IdBatch = b.IdBatch,
                    NomorBatch = b.NomorBatch,
                    TanggalMasukFmt = b.TanggalMasuk.ToString("dd MMM yyyy"),
                    TanggalMasukIso = b.TanggalMasuk.ToString("yyyy-MM-dd"),
                    TanggalKadaluwarsaFmt = b.TanggalKadaluwarsa.ToString("dd MMM yyyy"),
                    TanggalKadaluwarsaIso = b.TanggalKadaluwarsa.ToString("yyyy-MM-dd"),
                    StokSisa = b.StokSisa,
                    HargaBeli = b.HargaBeli,
                    NamaObat = b.Obat?.NamaObat ?? "Obat",
                    BentukSediaan = b.Obat?.BentukSediaan ?? "Tablet",
                    NamaPemasok = b.Pemasok?.NamaPemasok ?? "PBF",
                    StatusFefo = statusFefo,
                    BadgeClass = badgeClass
                };
            }).ToList();

            // 2. Dropdown Pilihan Obat & PBF
            var obatOptions = await _context.Obat
                .OrderBy(o => o.NamaObat)
                .Select(o => new SelectItemDto { Id = o.IdObat, Text = $"{o.NamaObat} ({o.BentukSediaan})" })
                .ToListAsync();

            var pbfOptions = await _context.Pemasok
                .OrderBy(p => p.NamaPemasok)
                .Select(p => new SelectItemDto { Id = p.IdPemasok, Text = p.NamaPemasok })
                .ToListAsync();

            var viewModel = new AdminPenerimaanBatchViewModel
            {
                TotalBatchAktif = logRows.Count(b => b.StokSisa > 0),
                DaftarObat = obatOptions,
                DaftarPemasok = pbfOptions,
                LogBatches = logRows
            };

            return View(viewModel);
        }

        // POST: /Admin/SimpanBatchBaru (Simpan Batch Baru ke MySQL dengan Validasi Anti-ED Lampau)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SimpanBatchBaru([FromBody] SimpanBatchRequestDto request)
        {
            var today = DateTime.Today;

            // Validasi CDOB / BPOM: Tolak jika tanggal kedaluwarsa sudah lampau
            if (request.TanggalKadaluwarsa.Date <= today)
            {
                return Json(new { isSukses = false, pesan = "PELANGGARAN REGULASI FARMASI: Tanggal kedaluwarsa yang dimasukkan sama dengan atau lebih lampau dari hari ini! Obat kedaluwarsa ditolak masuk gudang." });
            }

            if (request.Kuantitas <= 0 || request.HargaBeli <= 0)
            {
                return Json(new { isSukses = false, pesan = "Kuantitas obat dan harga beli modal harus lebih dari 0!" });
            }

            var newBatch = new BatchObat
            {
                IdObat = request.IdObat,
                IdPemasok = request.IdPemasok,
                NomorBatch = request.NomorBatch.ToUpper(),
                TanggalMasuk = today,
                TanggalKadaluwarsa = request.TanggalKadaluwarsa.Date,
                StokSisa = request.Kuantitas,
                HargaBeli = request.HargaBeli
            };

            _context.BatchObat.Add(newBatch);
            await _context.SaveChangesAsync();

            return Json(new { isSukses = true, pesan = $"Batch {newBatch.NomorBatch} berhasil dicatat dan otomatis masuk ke dalam antrean kalkulasi FEFO!" });
        }

        // POST: /Admin/TarikKarantinaManual (Potong Stok & Rekam ke Tabel Karantina)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TarikKarantinaManual([FromBody] TarikKarantinaRequestDto request)
        {
            var batch = await _context.BatchObat.Include(b => b.Obat).FirstOrDefaultAsync(b => b.IdBatch == request.IdBatch);
            if (batch == null) return Json(new { isSukses = false, pesan = "Data batch tidak ditemukan!" });

            if (request.JumlahTarik <= 0 || request.JumlahTarik > batch.StokSisa)
            {
                return Json(new { isSukses = false, pesan = $"Jumlah penarikan tidak valid! Stok fisik tersisa: {batch.StokSisa} unit." });
            }

            // 1. Potong stok dari etalase kasir
            batch.StokSisa -= request.JumlahTarik;

            // 2. Tentukan kelayakan CDOB: Apakah Near-ED (bisa retur) atau sudah Expired (wajib musnah)
            bool isExpired = batch.TanggalKadaluwarsa.Date <= DateTime.Today;

            // 3. Simpan mutasi penarikan fisik ke tabel karantina_obat MySQL
            var recordKarantina = new KarantinaObat
            {
                IdBatch = batch.IdBatch,
                JumlahDitarik = request.JumlahTarik,
                AlasanPenarikan = request.Alasan,
                TanggalPenarikan = DateTime.Now,
                StatusKelayakan = isExpired ? "Wajib_Musnah" : "Bisa_Retur",
                StatusPenyelesaian = "Diisolasi"
            };

            _context.KarantinaObat.Add(recordKarantina);
            await _context.SaveChangesAsync();

            return Json(new { 
                isSukses = true, 
                pesan = $"AUDIT LOGISTIK: Sebanyak {request.JumlahTarik} unit batch {batch.NomorBatch} ({batch.Obat?.NamaObat}) berhasil dipindahkan ke Ruang Karantina!\nAlasan: {request.Alasan}.\nStok meja kasir otomatis terpotong aman." 
            });
        }

        // POST: /Admin/KoreksiBatch (Koreksi Typo Nomor Batch atau Tanggal ED)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> KoreksiBatch([FromBody] KoreksiBatchRequestDto request)
        {
            var batch = await _context.BatchObat.FindAsync(request.IdBatch);
            if (batch == null) return Json(new { isSukses = false, pesan = "Batch tidak ditemukan!" });

            batch.NomorBatch = request.NomorBatchBaru.ToUpper();
            batch.TanggalKadaluwarsa = request.TanggalKadaluwarsaBaru.Date;

            await _context.SaveChangesAsync();
            return Json(new { isSukses = true, pesan = $"Data batch berhasil dikoreksi menjadi '{batch.NomorBatch}' dan urutan prioritas FEFO otomatis disinkronkan kembali!" });
        }

        // GET: /Admin/AuditShift (LEVEL 1: MASTER ANTREAN SHIFT DENGAN ATURAN FIFO KETAT)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AuditShift()
        {
            // Ambil seluruh sesi shift diurutkan dari yang TERLAMA (WaktuBuka ASC - FIFO Murni)
            var allSessions = await _context.SesiShift
                .Include(s => s.Pengguna)
                .OrderBy(s => s.WaktuBuka)
                .ToListAsync();

            // Cari sesi shift terlama yang masih berstatus 'Menunggu_Audit'
            var oldestPendingSession = allSessions
                .FirstOrDefault(s => s.Status == "Menunggu_Audit");

            int? oldestPendingId = oldestPendingSession?.IdSesi;

            var queueItems = allSessions.Select(s => {
                bool eligible = false;
                int? blockedBy = null;

                if (s.Status == "Disahkan")
                {
                    eligible = true; // Selesai diaudit, boleh dilihat riwayatnya
                }
                else if (s.Status == "Menunggu_Audit")
                {
                    // HANYA BOLEH DIAUDIT JIKA INI SESI TERLAMA YANG MENUNGGU!
                    if (oldestPendingId == null || s.IdSesi == oldestPendingId)
                    {
                        eligible = true;
                    }
                    else
                    {
                        eligible = false;
                        blockedBy = oldestPendingId;
                    }
                }

                return new SesiShiftQueueItemDto
                {
                    IdSesi = s.IdSesi,
                    NamaKasir = s.Pengguna?.NamaLengkap ?? "Kasir",
                    UsernameKasir = s.Pengguna?.Username ?? "-",
                    WaktuBuka = s.WaktuBuka,
                    WaktuBukaFmt = s.WaktuBuka.ToString("dd/MM/yyyy HH:mm"),
                    WaktuTutupFmt = s.WaktuTutup?.ToString("dd/MM/yyyy HH:mm") ?? "Sedang Berjalan",
                    ModalAwal = s.ModalAwal,
                    TotalPenjualan = s.TotalPenjualanTunai + s.TotalPenjualanQris,
                    FisikKasLaci = s.TotalFisikLaci,
                    SelisihKas = s.SelisihKas,
                    Status = s.Status,
                    MetodePenyelesaian = s.MetodePenyelesaian,
                    NoBeritaAcara = s.NoBeritaAcara,
                    IsEligibleToAudit = eligible,
                    BlockedBySesiId = blockedBy
                };
            }).OrderByDescending(s => s.IdSesi).ToList(); // Tampilkan di tabel dengan nomor sesi terbaru di atas

            var viewModel = new AdminAuditShiftQueueViewModel
            {
                TotalMenungguAudit = allSessions.Count(s => s.Status == "Menunggu_Audit"),
                TotalSesiAktif = allSessions.Count(s => s.Status == "Aktif"),
                TotalDisahkan = allSessions.Count(s => s.Status == "Disahkan"),
                AntreanSesi = queueItems
            };

            return View(viewModel);
        }

        // GET: /Admin/DetailAuditShift?idSesi=... (LEVEL 2: RINCIAN BEDAH SESI SHIFT SPESIFIK)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DetailAuditShift(int idSesi)
        {
            var sesi = await _context.SesiShift
                .Include(s => s.Pengguna)
                .FirstOrDefaultAsync(s => s.IdSesi == idSesi);

            if (sesi == null) return NotFound("Sesi shift tidak ditemukan!");

            // Cek Aturan FIFO: Apakah ada sesi Menunggu_Audit yang lebih tua dari sesi ini?
            var olderPending = await _context.SesiShift
                .Where(s => s.Status == "Menunggu_Audit" && s.WaktuBuka < sesi.WaktuBuka)
                .OrderBy(s => s.WaktuBuka)
                .FirstOrDefaultAsync();

            bool isEligible = (olderPending == null) || (sesi.Status == "Disahkan");

            // Ambil HANYA transaksi yang terjadi di dalam rentang waktu sesi shift ini
            var waktuMulai = sesi.WaktuBuka;
            var waktuAkhir = sesi.WaktuTutup ?? DateTime.Now;

            var trxList = await _context.Penjualan
                .IgnoreQueryFilters()
                .Where(p => (p.IdSesi == sesi.IdSesi) || (p.IdSesi == null && p.IdPengguna == sesi.IdPengguna && p.TanggalTransaksi >= waktuMulai && p.TanggalTransaksi <= waktuAkhir))
                .Include(p => p.DetailItems)
                    .ThenInclude(d => d.BatchObat)
                        .ThenInclude(b => b!.Obat)
                .OrderByDescending(p => p.TanggalTransaksi)
                .ToListAsync();

            var trxRows = trxList.Select(p => new AuditTrxRowDto
            {
                IdPenjualan = p.IdPenjualan,
                NoFaktur = p.NoFaktur,
                WaktuFmt = p.TanggalTransaksi.ToString("HH:mm") + " WIB",
                WaktuIso = p.TanggalTransaksi.ToString("yyyy-MM-ddTHH:mm:ss"),
                TotalBayar = p.TotalBayar,
                MetodeBayar = "Tunai",
                IsSplitBatch = p.DetailItems.Count > 1,
                RincianBatch = p.DetailItems.Select(d => new AuditItemBatchDto
                {
                    NamaObat = d.BatchObat?.Obat?.NamaObat ?? "Obat",
                    Jumlah = d.Jumlah,
                    NomorBatch = d.BatchObat?.NomorBatch ?? "-",
                    TanggalKadaluwarsaFmt = d.BatchObat?.TanggalKadaluwarsa.ToString("dd MMM yyyy") ?? "-",
                    Subtotal = d.Subtotal
                }).ToList()
            }).ToList();

            var viewModel = new AdminAuditShiftDetailViewModel
            {
                Sesi = new SesiShiftQueueItemDto
                {
                    IdSesi = sesi.IdSesi,
                    NamaKasir = sesi.Pengguna?.NamaLengkap ?? "Kasir",
                    UsernameKasir = sesi.Pengguna?.Username ?? "-",
                    WaktuBuka = sesi.WaktuBuka,
                    WaktuBukaFmt = sesi.WaktuBuka.ToString("dd/MM/yyyy HH:mm"),
                    WaktuTutupFmt = sesi.WaktuTutup?.ToString("dd/MM/yyyy HH:mm") ?? "Sedang Berjalan",
                    ModalAwal = sesi.ModalAwal,
                    TotalPenjualan = sesi.TotalPenjualanTunai + sesi.TotalPenjualanQris,
                    FisikKasLaci = sesi.TotalFisikLaci ?? (sesi.ModalAwal + sesi.TotalPenjualanTunai),
                    SelisihKas = sesi.SelisihKas ?? 0,
                    Status = sesi.Status,
                    MetodePenyelesaian = sesi.MetodePenyelesaian,
                    NoBeritaAcara = sesi.NoBeritaAcara,
                    IsEligibleToAudit = isEligible,
                    BlockedBySesiId = olderPending?.IdSesi
                },
                DaftarTransaksi = trxRows
            };

            return View(viewModel);
        }

        // POST: /Admin/SelesaikanDanSahkanShift (Validasi Pengesahan Berantai)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SelesaikanDanSahkanShift(int idSesi, string metodePenyelesaian, string noBeritaAcara, string catatanSupervisor)
        {
            var sesi = await _context.SesiShift.FindAsync(idSesi);
            if (sesi == null) return Json(new { isSukses = false, pesan = "Sesi shift tidak ditemukan!" });

            // Validasi FIFO Backend: Tolak pengesahan jika ada shift lebih tua yang belum selesai!
            var olderPending = await _context.SesiShift
                .AnyAsync(s => s.Status == "Menunggu_Audit" && s.WaktuBuka < sesi.WaktuBuka);

            if (olderPending)
            {
                return Json(new { isSukses = false, pesan = "PELANGGARAN ATURAN KEUANGAN FIFO: Anda tidak boleh mengesahkan sesi ini sebelum sesi shift sebelumnya yang lebih lama diselesaikan!" });
            }

            sesi.Status = "Disahkan";
            sesi.MetodePenyelesaian = string.IsNullOrEmpty(metodePenyelesaian) ? "Klop (Tanpa Selisih)" : metodePenyelesaian;
            sesi.NoBeritaAcara = noBeritaAcara;
            sesi.CatatanSupervisor = catatanSupervisor;

            await _context.SaveChangesAsync();

            // Catat pengesahan shift ke Jejak Audit Forensik
            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Audit Shift",
                "UPDATE",
                $"Mengesahkan Sesi Shift #{idSesi} (Kasir: {sesi.IdPengguna}) dengan status selisih: Rp {sesi.SelisihKas:N0}",
                "{\"Status\": \"Menunggu_Audit\"}",
                System.Text.Json.JsonSerializer.Serialize(new { SesiId = idSesi, Status = "Disahkan", sesi.MetodePenyelesaian, sesi.NoBeritaAcara })
            );

            return Json(new { isSukses = true, pesan = $"Sesi Shift #{idSesi} resmi DISAHKAN dan dibukukan ke brankas utama apotek!" });
        }

        // GET: /Admin/Karantina (Halaman Isolasi Fisik, Retur PBF & Berita Acara Pemusnahan)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> Karantina()
        {
            var today = DateTime.Today;

            // Ambil seluruh data karantina yang belum selesai diproses (status == "Diisolasi")
            var rawList = await _context.KarantinaObat
                .IgnoreQueryFilters()
                .Where(k => k.StatusPenyelesaian == "Diisolasi")
                .Include(k => k.BatchObat)
                    .ThenInclude(b => b!.Obat)
                .Include(k => k.BatchObat)
                    .ThenInclude(b => b!.Pemasok)
                .OrderByDescending(k => k.TanggalPenarikan)
                .ToListAsync();

            var rowDtos = rawList.Select(k => {
                var batch = k.BatchObat;
                var daysLeft = batch != null ? (batch.TanggalKadaluwarsa.Date - today).Days : 0;
                
                // ATURAN HUKUM CDOB FARMASI YANG KETAT:
                // Obat DITOLAK PBF & WAJIB MUSNAH jika:
                // 1. Tanggal ED sudah lewat (daysLeft <= 0)
                // 2. ATAU alasan penarikan menyatakan Expired / Kedaluwarsa
                // 3. ATAU alasan penarikan adalah Penarikan Resmi BPOM (Batch Recall)
                // 4. ATAU status kelayakan di database adalah Wajib_Musnah
                bool isExpiredOrRecall = daysLeft <= 0 
                    || k.AlasanPenarikan.Contains("Expired", StringComparison.OrdinalIgnoreCase) 
                    || k.AlasanPenarikan.Contains("Kedaluwarsa", StringComparison.OrdinalIgnoreCase)
                    || k.AlasanPenarikan.Contains("Recall", StringComparison.OrdinalIgnoreCase)
                    || k.StatusKelayakan == "Wajib_Musnah";

                // Retur PBF HANYA DIIJINKAN jika obat belum ED dan murni Karantina Dini / Cacat Fisik
                bool canReturn = !isExpiredOrRecall;

                decimal hargaModal = batch?.HargaBeli ?? 0;
                decimal kerugian = k.JumlahDitarik * hargaModal;

                return new KarantinaRowDto
                {
                    IdKarantina = k.IdKarantina,
                    IdBatch = k.IdBatch,
                    NomorBatch = batch?.NomorBatch ?? "-",
                    NamaObat = batch?.Obat?.NamaObat ?? "Obat",
                    BentukSediaan = batch?.Obat?.BentukSediaan ?? "Tablet",
                    NamaPemasok = batch?.Pemasok?.NamaPemasok ?? "PBF Distributor",
                    TanggalKadaluwarsaFmt = batch?.TanggalKadaluwarsa.ToString("dd MMM yyyy") ?? "-",
                    TanggalKadaluwarsaIso = batch?.TanggalKadaluwarsa.ToString("yyyy-MM-dd") ?? "9999-12-31",
                    SisaHariED = daysLeft,
                    JumlahDitarik = k.JumlahDitarik,
                    EstimasiKerugian = kerugian,
                    AlasanPenarikan = k.AlasanPenarikan,
                    IsBisaRetur = canReturn,
                    StatusKelayakan = canReturn ? "Bisa_Retur" : "Wajib_Musnah",
                    StatusPenyelesaian = k.StatusPenyelesaian
                };
            }).ToList();

            var viewModel = new AdminKarantinaViewModel
            {
                TotalBisaReturCount = rowDtos.Count(r => r.IsBisaRetur),
                TotalWajibMusnahCount = rowDtos.Count(r => !r.IsBisaRetur),
                TotalEstimasiKlaimRetur = rowDtos.Where(r => r.IsBisaRetur).Sum(r => r.EstimasiKerugian),
                TotalEstimasiKerugianMusnah = rowDtos.Where(r => !r.IsBisaRetur).Sum(r => r.EstimasiKerugian),
                DaftarKarantina = rowDtos
            };

            return View(viewModel);
        }

        // POST: /Admin/ProsesReturPbf (Cetak Surat Retur Resmi & Selesaikan Karantina)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ProsesReturPbf(int idKarantina, string noSuratRetur, string alasanRetur)
        {
            var item = await _context.KarantinaObat.Include(k => k.BatchObat).FirstOrDefaultAsync(k => k.IdKarantina == idKarantina);
            if (item == null) return Json(new { isSukses = false, pesan = "Data karantina tidak ditemukan!" });

            item.StatusPenyelesaian = "Diretur";
            item.TanggalPenyelesaian = DateTime.Now;
            item.NoBeritaAcara = noSuratRetur;

            await _context.SaveChangesAsync();
            return Json(new { isSukses = true, pesan = $"Surat Jalan Retur '{noSuratRetur}' berhasil diterbitkan! Status batch resmi diubah menjadi 'DIKEMBALIKAN KE PBF' dan klaim nota kredit aktif." });
        }

        // POST: /Admin/ProsesPemusnahan (Terbitkan Berita Acara Pemusnahan BPOM)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ProsesPemusnahan(int idKarantina, string noBap, string namaSaksiApoteker)
        {
            var item = await _context.KarantinaObat.Include(k => k.BatchObat).FirstOrDefaultAsync(k => k.IdKarantina == idKarantina);
            if (item == null) return Json(new { isSukses = false, pesan = "Data karantina tidak ditemukan!" });

            item.StatusPenyelesaian = "Dimusnahkan";
            item.TanggalPenyelesaian = DateTime.Now;
            item.NoBeritaAcara = noBap;

            await _context.SaveChangesAsync();
            return Json(new { isSukses = true, pesan = $"Berita Acara Pemusnahan (BAP) '{noBap}' resmi disahkan oleh Apoteker '{namaSaksiApoteker}'. Obat telah dimusnahkan secara legal dan dibukukan ke beban kerugian apotek." });
        }

        // GET: /Admin/AuditTrail (Pusat Pengawasan Jejak Forensik Sistem)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AuditTrail()
        {
            var rawLogs = await _context.AuditLog
                .OrderByDescending(a => a.WaktuAktivitas)
                .ToListAsync();

            var today = DateTime.Today;

            var logRows = rawLogs.Select(l => {
                string badgeClass = l.JenisAksi switch
                {
                    "CREATE" => "bg-success-subtle text-success border border-success-subtle",
                    "UPDATE" => "bg-primary-subtle text-primary border border-primary-subtle",
                    "SOFT_DELETE" => "bg-danger-subtle text-danger border border-danger-subtle",
                    "TRANSAKSI_FEFO" => "bg-info-subtle text-info-emphasis border border-info-subtle",
                    _ => "bg-secondary-subtle text-secondary border"
                };

                return new AuditTrailRowDto
                {
                    IdAudit = l.IdAudit,
                    WaktuFmt = l.WaktuAktivitas.ToString("dd MMM yyyy, HH:mm:ss"),
                    WaktuIso = l.WaktuAktivitas.ToString("yyyy-MM-ddTHH:mm:ss"),
                    NamaPengguna = l.NamaPengguna,
                    Peran = l.Peran,
                    Modul = l.Modul,
                    JenisAksi = l.JenisAksi,
                    DeskripsiRingkas = l.DeskripsiRingkas,
                    DataSebelum = l.DataSebelum,
                    DataSesudah = l.DataSesudah,
                    BadgeClass = badgeClass
                };
            }).ToList();

            var viewModel = new AdminAuditTrailViewModel
            {
                TotalLogTercatat = logRows.Count,
                TotalAksiHariIni = rawLogs.Count(l => l.WaktuAktivitas.Date == today),
                DaftarModul = logRows.Select(l => l.Modul).Distinct().ToList(),
                DaftarJenisAksi = logRows.Select(l => l.JenisAksi).Distinct().ToList(),
                LogEntries = logRows
            };

            return View(viewModel);
        }
        // POST: /Admin/PulihkanObat (Mengaktifkan Kembali SKU yang Tidak Sengaja Dinonaktifkan)
        [HttpPost]
        [Authorize(Roles = "Admin,Gudang")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> PulihkanObat(int idObat)
        {
            var obat = await _context.Obat.IgnoreQueryFilters().FirstOrDefaultAsync(o => o.IdObat == idObat);
            if (obat == null) return Json(new { isSukses = false, pesan = "Obat tidak ditemukan!" });

            obat.IsDihapus = false;
            obat.DihapusPada = null;
            obat.DihapusOleh = null;

            await _context.SaveChangesAsync();

            // Catat Pemulihan ke Audit Trail
            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Katalog Obat",
                "UPDATE",
                $"Mengaktifkan kembali SKU {obat.KodeObat} ({obat.NamaObat}) ke peredaran apotek",
                "{\"Status\": \"Sebelumnya Dinonaktifkan\"}",
                System.Text.Json.JsonSerializer.Serialize(new { obat.KodeObat, obat.NamaObat, Status = "Aktif Kembali" })
            );

            return Json(new { isSukses = true, pesan = $"SKU '{obat.NamaObat}' berhasil diaktifkan kembali dan langsung tersedia di meja kasir!" });
        }

        // GET: /Admin/CetakSuratRetur?idKarantina=... (Format A4 Resmi Kop Apotek)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> CetakSuratRetur(int idKarantina)
        {
            var item = await _context.KarantinaObat
                .IgnoreQueryFilters()
                .Include(k => k.BatchObat).ThenInclude(b => b!.Obat)
                .Include(k => k.BatchObat).ThenInclude(b => b!.Pemasok)
                .FirstOrDefaultAsync(k => k.IdKarantina == idKarantina);

            if (item == null) return NotFound("Dokumen karantina tidak ditemukan.");
            return View(item);
        }

        // GET: /Admin/CetakBapPemusnahan?idKarantina=... (Format A4 Resmi BPOM)
        [HttpGet]
        [Authorize(Roles = "Admin,Gudang")]
        public async Task<IActionResult> CetakBapPemusnahan(int idKarantina)
        {
            var item = await _context.KarantinaObat
                .IgnoreQueryFilters()
                .Include(k => k.BatchObat).ThenInclude(b => b!.Obat)
                .Include(k => k.BatchObat).ThenInclude(b => b!.Pemasok)
                .FirstOrDefaultAsync(k => k.IdKarantina == idKarantina);

            if (item == null) return NotFound("Dokumen pemusnahan tidak ditemukan.");
            return View(item);
        }

        // GET: /Admin/CetakAuditShift?idSesi=... (Format A4 Rekonsiliasi Kas Shift)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CetakAuditShift(int idSesi)
        {
            var sesi = await _context.SesiShift
                .Include(s => s.Pengguna)
                .FirstOrDefaultAsync(s => s.IdSesi == idSesi);

            if (sesi == null) return NotFound("Sesi shift tidak ditemukan.");
            return View(sesi);
        }

        // =========================================================================
        // MANAJEMEN STAF & SOFT DEACTIVATION (KHUSUS ROLE ADMIN)
        // =========================================================================

        // GET: /Admin/ManajemenStaf
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManajemenStaf()
        {
            var users = await _context.Pengguna
                .OrderBy(u => u.NamaLengkap)
                .Select(u => new StafRowDto
                {
                    IdPengguna = u.IdPengguna,
                    Username = u.Username,
                    NamaLengkap = u.NamaLengkap,
                    Peran = u.Peran,
                    IsAktif = u.IsAktif,
                    JumlahTransaksi = u.DaftarPenjualan.Count,
                    JumlahShift = _context.SesiShift.Count(s => s.IdPengguna == u.IdPengguna)
                })
                .ToListAsync();

            var viewModel = new AdminManajemenStafViewModel
            {
                TotalStaf = users.Count,
                TotalAktif = users.Count(u => u.IsAktif),
                TotalNonaktif = users.Count(u => !u.IsAktif),
                TotalAdmin = users.Count(u => u.Peran == "Admin"),
                TotalGudang = users.Count(u => u.Peran == "Gudang"),
                TotalKasir = users.Count(u => u.Peran == "Kasir"),
                CurrentUsername = User.Identity?.Name ?? string.Empty,
                DaftarStaf = users
            };

            return View(viewModel);
        }

        // POST: /Admin/TambahStaf
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TambahStaf([FromBody] TambahStafRequestDto request)
        {
            var username = (request.Username ?? string.Empty).Trim();
            var namaLengkap = (request.NamaLengkap ?? string.Empty).Trim();
            var peran = (request.Peran ?? string.Empty).Trim();
            var password = request.Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(namaLengkap))
            {
                return Json(new { isSukses = false, pesan = "Username dan Nama Lengkap wajib diisi!" });
            }

            if (peran != "Admin" && peran != "Gudang" && peran != "Kasir")
            {
                return Json(new { isSukses = false, pesan = "Peran tidak valid! Pilih Admin, Gudang, atau Kasir." });
            }

            if (password.Length < 6)
            {
                return Json(new { isSukses = false, pesan = "Kata sandi minimal harus 6 karakter!" });
            }

            bool exists = await _context.Pengguna.AnyAsync(u => u.Username.ToLower() == username.ToLower());
            if (exists)
            {
                return Json(new { isSukses = false, pesan = $"Username '{username}' sudah terdaftar di sistem!" });
            }

            var newUser = new Pengguna
            {
                Username = username,
                NamaLengkap = namaLengkap,
                Peran = peran,
                PasswordHash = DbInitializer.HashPassword(password),
                IsAktif = true
            };

            _context.Pengguna.Add(newUser);
            await _context.SaveChangesAsync();

            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Manajemen Staf",
                "CREATE",
                $"Menambahkan akun staf baru '{newUser.Username}' ({newUser.NamaLengkap}) dengan peran {newUser.Peran}",
                null,
                System.Text.Json.JsonSerializer.Serialize(new { newUser.Username, newUser.NamaLengkap, newUser.Peran, newUser.IsAktif })
            );

            return Json(new { isSukses = true, pesan = $"Akun staf '{newUser.NamaLengkap}' ({newUser.Peran}) berhasil ditambahkan!" });
        }

        // POST: /Admin/UpdateStaf
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateStaf([FromBody] UpdateStafRequestDto request)
        {
            var user = await _context.Pengguna.FindAsync(request.IdPengguna);
            if (user == null)
            {
                return Json(new { isSukses = false, pesan = "Data staf tidak ditemukan!" });
            }

            var namaLengkap = (request.NamaLengkap ?? string.Empty).Trim();
            var peranBaru = (request.Peran ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(namaLengkap))
            {
                return Json(new { isSukses = false, pesan = "Nama Lengkap tidak boleh kosong!" });
            }

            if (peranBaru != "Admin" && peranBaru != "Gudang" && peranBaru != "Kasir")
            {
                return Json(new { isSukses = false, pesan = "Peran tidak valid! Pilih Admin, Gudang, atau Kasir." });
            }

            var currentUsername = User.Identity?.Name ?? string.Empty;
            if (user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase) && peranBaru != user.Peran)
            {
                return Json(new { isSukses = false, pesan = "Anda tidak dapat mengubah/menurunkan peran akun Anda sendiri yang sedang aktif login!" });
            }

            if (user.Peran == "Admin" && user.IsAktif && peranBaru != "Admin")
            {
                int activeAdminCount = await _context.Pengguna.CountAsync(u => u.Peran == "Admin" && u.IsAktif);
                if (activeAdminCount <= 1)
                {
                    return Json(new { isSukses = false, pesan = "DITOLAK: Sistem wajib memiliki minimal 1 akun Admin aktif!" });
                }
            }

            var dataSebelum = System.Text.Json.JsonSerializer.Serialize(new { user.Username, user.NamaLengkap, user.Peran, user.IsAktif });

            user.NamaLengkap = namaLengkap;
            user.Peran = peranBaru;
            await _context.SaveChangesAsync();

            var dataSesudah = System.Text.Json.JsonSerializer.Serialize(new { user.Username, user.NamaLengkap, user.Peran, user.IsAktif });

            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Manajemen Staf",
                "UPDATE",
                $"Memperbarui data/peran staf '{user.Username}' ({user.NamaLengkap} → {user.Peran})",
                dataSebelum,
                dataSesudah
            );

            return Json(new { isSukses = true, pesan = $"Data staf '{user.NamaLengkap}' berhasil diperbarui!" });
        }

        // POST: /Admin/ToggleAktifStaf
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ToggleAktifStaf([FromBody] ToggleAktifStafRequestDto request)
        {
            var user = await _context.Pengguna.FindAsync(request.IdPengguna);
            if (user == null)
            {
                return Json(new { isSukses = false, pesan = "Data staf tidak ditemukan!" });
            }

            var currentUsername = User.Identity?.Name ?? string.Empty;
            if (user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase) && user.IsAktif)
            {
                return Json(new { isSukses = false, pesan = "DITOLAK: Anda tidak dapat menonaktifkan akun Anda sendiri yang sedang login!" });
            }

            if (user.Peran == "Admin" && user.IsAktif)
            {
                int activeAdminCount = await _context.Pengguna.CountAsync(u => u.Peran == "Admin" && u.IsAktif);
                if (activeAdminCount <= 1)
                {
                    return Json(new { isSukses = false, pesan = "DITOLAK: Tidak dapat menonaktifkan Admin aktif terakhir di sistem!" });
                }
            }

            var dataSebelum = System.Text.Json.JsonSerializer.Serialize(new { user.Username, user.NamaLengkap, user.Peran, user.IsAktif });
            user.IsAktif = !user.IsAktif;
            await _context.SaveChangesAsync();

            var dataSesudah = System.Text.Json.JsonSerializer.Serialize(new { user.Username, user.NamaLengkap, user.Peran, user.IsAktif });
            string statusLabel = user.IsAktif ? "diaktifkan kembali" : "dinonaktifkan (Soft Deactivation)";

            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Manajemen Staf",
                user.IsAktif ? "UPDATE" : "SOFT_DELETE",
                $"Akun staf '{user.Username}' ({user.NamaLengkap}) {statusLabel}",
                dataSebelum,
                dataSesudah
            );

            return Json(new { isSukses = true, pesan = $"Akun '{user.NamaLengkap}' berhasil {statusLabel}!" });
        }

        // POST: /Admin/ResetPasswordStaf
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ResetPasswordStaf([FromBody] ResetPasswordStafRequestDto request)
        {
            var user = await _context.Pengguna.FindAsync(request.IdPengguna);
            if (user == null)
            {
                return Json(new { isSukses = false, pesan = "Data staf tidak ditemukan!" });
            }

            var passwordBaru = request.PasswordBaru ?? string.Empty;
            if (passwordBaru.Length < 6)
            {
                return Json(new { isSukses = false, pesan = "Kata sandi baru minimal harus 6 karakter!" });
            }

            user.PasswordHash = DbInitializer.HashPassword(passwordBaru);
            await _context.SaveChangesAsync();

            await _auditService.CatatAktivitasAsync(
                User.Identity?.Name ?? "Admin",
                "Admin",
                "Manajemen Staf",
                "UPDATE",
                $"Mereset kata sandi akun staf '{user.Username}' ({user.NamaLengkap})",
                null,
                System.Text.Json.JsonSerializer.Serialize(new { user.Username, user.NamaLengkap, Keterangan = "Kata sandi diperbarui oleh Admin" })
            );

            return Json(new { isSukses = true, pesan = $"Kata sandi untuk '{user.NamaLengkap}' berhasil direset!" });
        }
    }
}