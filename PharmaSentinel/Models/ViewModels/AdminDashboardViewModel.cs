namespace PharmaSentinel.Models.ViewModels
{
    // Item baris pada tabel Radar Antrean Kedaluwarsa
    public class RadarBatchItemDto
    {
        public string NomorBatch { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = string.Empty;
        public string NamaPemasok { get; set; } = string.Empty;
        public DateTime TanggalKadaluwarsa { get; set; }
        public string TanggalKadaluwarsaIso { get; set; } = string.Empty; // Tambahkan untuk sorting presisi JS
        public int SisaHari { get; set; }
        public int StokSisa { get; set; }
        public decimal TaksiranModal { get; set; }
        public string StatusTindakan { get; set; } = string.Empty;
        public string BadgeClass { get; set; } = string.Empty;
    }

    // Data lengkap untuk Dashboard Eksekutif Admin
    public class AdminDashboardViewModel
    {
        public decimal ValuasiStokFisik { get; set; }
        public int TotalSkuAktif { get; set; }
        public int BatchKritisCount { get; set; } // <= 30 Hari
        public int BatchWaspadaCount { get; set; } // 31 - 90 Hari
        public double EfisiensiPencegahanED { get; set; } = 99.2;
        public List<RadarBatchItemDto> RadarBatches { get; set; } = new();
    }
}