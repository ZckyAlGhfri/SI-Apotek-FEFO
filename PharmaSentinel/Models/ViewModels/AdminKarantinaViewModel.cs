namespace PharmaSentinel.Models.ViewModels
{
    // Item baris tabel Karantina
    public class KarantinaRowDto
    {
        public int IdKarantina { get; set; }
        public int IdBatch { get; set; }
        public string NomorBatch { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = string.Empty;
        public string NamaPemasok { get; set; } = string.Empty;
        public string TanggalKadaluwarsaFmt { get; set; } = string.Empty;
        public string TanggalKadaluwarsaIso { get; set; } = string.Empty;
        public int SisaHariED { get; set; }
        public int JumlahDitarik { get; set; }
        public decimal EstimasiKerugian { get; set; }
        public string AlasanPenarikan { get; set; } = string.Empty;
        public bool IsBisaRetur { get; set; } // True = Near-ED, False = Expired
        public string StatusKelayakan { get; set; } = string.Empty;
        public string StatusPenyelesaian { get; set; } = string.Empty;
    }

    // ViewModel Utama Halaman Karantina
    public class AdminKarantinaViewModel
    {
        public int TotalBisaReturCount { get; set; }
        public int TotalWajibMusnahCount { get; set; }
        public decimal TotalEstimasiKlaimRetur { get; set; }
        public decimal TotalEstimasiKerugianMusnah { get; set; }
        public List<KarantinaRowDto> DaftarKarantina { get; set; } = new();
    }
}