namespace PharmaSentinel.Models.ViewModels
{
    // Item baris tabel riwayat batch masuk
    public class BatchLogRowDto
    {
        public int IdBatch { get; set; }
        public string NomorBatch { get; set; } = string.Empty;
        public string TanggalMasukFmt { get; set; } = string.Empty;
        public string TanggalMasukIso { get; set; } = string.Empty;
        public string TanggalKadaluwarsaFmt { get; set; } = string.Empty;
        public string TanggalKadaluwarsaIso { get; set; } = string.Empty;
        public int StokSisa { get; set; }
        public bool IsHabis => StokSisa <= 0; // Penanda otomatis jika stok fisik kosong
        public decimal HargaBeli { get; set; }
        public string NamaObat { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = string.Empty;
        public string NamaPemasok { get; set; } = string.Empty;
        public string StatusFefo { get; set; } = string.Empty;
        public string BadgeClass { get; set; } = string.Empty;
    }

    // Dropdown Item DTO
    public class SelectItemDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    // ViewModel Utama Halaman Penerimaan Batch
    public class AdminPenerimaanBatchViewModel
    {
        public int TotalBatchAktif { get; set; }
        public List<SelectItemDto> DaftarObat { get; set; } = new();
        public List<SelectItemDto> DaftarPemasok { get; set; } = new();
        public List<BatchLogRowDto> LogBatches { get; set; } = new();
    }

    // Request DTO untuk Simpan Batch Baru
    public class SimpanBatchRequestDto
    {
        public int IdObat { get; set; }
        public int IdPemasok { get; set; }
        public string NomorBatch { get; set; } = string.Empty;
        public DateTime TanggalKadaluwarsa { get; set; }
        public int Kuantitas { get; set; }
        public decimal HargaBeli { get; set; }
    }

    // Request DTO untuk Tarik Karantina Manual
    public class TarikKarantinaRequestDto
    {
        public int IdBatch { get; set; }
        public int JumlahTarik { get; set; }
        public string Alasan { get; set; } = string.Empty;
    }

    // Request DTO untuk Koreksi Batch
    public class KoreksiBatchRequestDto
    {
        public int IdBatch { get; set; }
        public string NomorBatchBaru { get; set; } = string.Empty;
        public DateTime TanggalKadaluwarsaBaru { get; set; }
    }
}