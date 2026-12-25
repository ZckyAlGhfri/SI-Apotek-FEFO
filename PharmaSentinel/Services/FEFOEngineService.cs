using Microsoft.EntityFrameworkCore;
using PharmaSentinel.Data;
using PharmaSentinel.DTOs;
using PharmaSentinel.Models.Entities;

namespace PharmaSentinel.Services
{
    public class FEFOEngineService : IFEFOEngineService
    {
        private readonly AppDbContext _context;

        public FEFOEngineService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CheckoutResultDto> EksekusiPenjualanAsync(int idPengguna, CheckoutRequestDto request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return new CheckoutResultDto { IsSukses = false, Pesan = "Keranjang belanja kosong!" };
            }

            var today = DateTime.Today;
            var now = DateTime.Now;

            // VALIDASI WAJIB: Kasir tidak boleh menjual jika belum membuka laci shift!
            var sesiAktif = await _context.SesiShift
                .Where(s => s.IdPengguna == idPengguna && s.Status == "Aktif")
                .OrderByDescending(s => s.WaktuBuka)
                .FirstOrDefaultAsync();

            if (sesiAktif == null)
            {
                return new CheckoutResultDto
                {
                    IsSukses = false,
                    Pesan = "Laci kasir belum dibuka! Silakan buka shift baru terlebih dahulu sebelum melayani transaksi."
                };
            }

            // Membuka Transaksi Database ACID
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Generate Nomor Faktur Unik (#INV-yyyyMMdd-xxxx)
                var prefixFaktur = $"#INV-{now:yyyyMMdd}-";
                var countToday = await _context.Penjualan
                    .CountAsync(p => p.TanggalTransaksi.Date == now.Date);
                var noFaktur = $"{prefixFaktur}{(countToday + 1):D3}";

                decimal totalAkumulasiBelanja = 0;
                var rincianStrukList = new List<ItemStrukDto>();

                // Inisialisasi Header Transaksi
                var penjualanHeader = new Penjualan
                {
                    IdPengguna = idPengguna,
                    IdSesi = sesiAktif.IdSesi,
                    NoFaktur = noFaktur,
                    TanggalTransaksi = now,
                    TotalBayar = 0 // Diupdate setelah kalkulasi selesai
                };

                _context.Penjualan.Add(penjualanHeader);
                await _context.SaveChangesAsync(); // Simpan untuk mendapatkan IdPenjualan

                // 2. Loop Setiap Item Obat yang Dibeli Konsumen
                foreach (var itemReq in request.Items)
                {
                    var obat = await _context.Obat
                        .FirstOrDefaultAsync(o => o.IdObat == itemReq.IdObat);

                    if (obat == null)
                    {
                        await transaction.RollbackAsync();
                        return new CheckoutResultDto { IsSukses = false, Pesan = $"Obat dengan ID {itemReq.IdObat} tidak ditemukan!" };
                    }

                    // QUERY KUNCI FEFO: Ambil batch aktif, belum ED, urutkan tanggal terdekat (ASC)
                    var availableBatches = await _context.BatchObat
                        .Where(b => b.IdObat == itemReq.IdObat && b.StokSisa > 0 && b.TanggalKadaluwarsa > today)
                        .OrderBy(b => b.TanggalKadaluwarsa)
                        .ToListAsync();

                    int totalStokTersedia = availableBatches.Sum(b => b.StokSisa);

                    // Validasi: Cegah Overstock
                    if (totalStokTersedia < itemReq.Kuantitas)
                    {
                        await transaction.RollbackAsync();
                        return new CheckoutResultDto
                        {
                            IsSukses = false,
                            Pesan = $"Stok tidak mencukupi untuk {obat.NamaObat}! Permintaan: {itemReq.Kuantitas}, Tersedia: {totalStokTersedia} unit."
                        };
                    }

                    // Eksekusi Pemotongan Batch FEFO
                    int sisaKebutuhan = itemReq.Kuantitas;
                    var itemStruk = new ItemStrukDto
                    {
                        NamaObat = obat.NamaObat,
                        TotalBeli = itemReq.Kuantitas,
                        IsSplitBatch = false
                    };

                    int batchTerpakaiCount = 0;

                    foreach (var batch in availableBatches)
                    {
                        if (sisaKebutuhan <= 0) break;

                        batchTerpakaiCount++;
                        int alokasi = Math.Min(sisaKebutuhan, batch.StokSisa);

                        // Potong Stok Fisik di Batch Terkait
                        batch.StokSisa -= alokasi;
                        sisaKebutuhan -= alokasi;

                        decimal subtotalItem = alokasi * obat.HargaJual;
                        totalAkumulasiBelanja += subtotalItem;

                        // Catat ke Detail Penjualan (Terkait ke IdBatch spesifik)
                        var detail = new DetailPenjualan
                        {
                            IdPenjualan = penjualanHeader.IdPenjualan,
                            IdBatch = batch.IdBatch,
                            Jumlah = alokasi,
                            HargaSatuan = obat.HargaJual,
                            Subtotal = subtotalItem
                        };

                        _context.DetailPenjualan.Add(detail);

                        // Masukkan ke DTO pratinjau struk
                        itemStruk.AlokasiBatch.Add(new BatchAlokasiDetailDto
                        {
                            NomorBatch = batch.NomorBatch,
                            TanggalKadaluwarsa = batch.TanggalKadaluwarsa.ToString("dd MMM yyyy"),
                            JumlahDipenggal = alokasi,
                            HargaSatuan = obat.HargaJual,
                            Subtotal = subtotalItem
                        });
                    }

                    if (batchTerpakaiCount > 1)
                    {
                        itemStruk.IsSplitBatch = true;
                    }

                    rincianStrukList.Add(itemStruk);
                }

                // 3. Validasi Uang Pembayaran Konsumen
                if (request.NominalBayar < totalAkumulasiBelanja)
                {
                    await transaction.RollbackAsync();
                    return new CheckoutResultDto
                    {
                        IsSukses = false,
                        Pesan = $"Nominal uang yang diterima (Rp {request.NominalBayar:N0}) kurang dari total belanja (Rp {totalAkumulasiBelanja:N0})!"
                    };
                }

                // 4. Update Header Penjualan & Simpan Seluruh Perubahan ke MySQL
                penjualanHeader.TotalBayar = totalAkumulasiBelanja;
                await _context.SaveChangesAsync();

                // COMMIT TRANSAKSI: Seluruh pemotongan batch sah secara atomik
                await transaction.CommitAsync();

                return new CheckoutResultDto
                {
                    IsSukses = true,
                    Pesan = "Transaksi berhasil diproses via FEFO Engine!",
                    NoFaktur = noFaktur,
                    TanggalTransaksi = now.ToString("dd/MM/yyyy HH:mm"),
                    TotalBelanja = totalAkumulasiBelanja,
                    NominalBayar = request.NominalBayar,
                    Kembalian = request.NominalBayar - totalAkumulasiBelanja,
                    RincianStruk = rincianStrukList
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new CheckoutResultDto
                {
                    IsSukses = false,
                    Pesan = $"Terjadi kegagalan sistem transaksi (ACID Rollback): {ex.Message}"
                };
            }
        }
    }
}