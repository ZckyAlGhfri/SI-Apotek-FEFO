namespace PharmaSentinel.DTOs
{
    // Data yang dikirim dari keranjang kasir ke backend saat tombol bayar ditekan
    public class CheckoutItemDto
    {
        public int IdObat { get; set; }
        public int Kuantitas { get; set; }
    }

    public class CheckoutRequestDto
    {
        public List<CheckoutItemDto> Items { get; set; } = new();
        public decimal NominalBayar { get; set; } // Uang yang diserahkan konsumen
        public string MetodePembayaran { get; set; } = "Tunai"; // "Tunai" atau "QRIS"
    }

    // Informasi rincian batch yang berhasil dipotong untuk ditampilkan di struk kasir
    public class BatchAlokasiDetailDto
    {
        public string NomorBatch { get; set; } = string.Empty;
        public string TanggalKadaluwarsa { get; set; } = string.Empty;
        public int JumlahDipenggal { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class ItemStrukDto
    {
        public string NamaObat { get; set; } = string.Empty;
        public int TotalBeli { get; set; }
        public bool IsSplitBatch { get; set; } // True jika memotong > 1 batch
        public List<BatchAlokasiDetailDto> AlokasiBatch { get; set; } = new();
    }

    // Hasil balikan dari backend ke layar kasir
    public class CheckoutResultDto
    {
        public bool IsSukses { get; set; }
        public string Pesan { get; set; } = string.Empty;
        public string NoFaktur { get; set; } = string.Empty;
        public string TanggalTransaksi { get; set; } = string.Empty;
        public decimal TotalBelanja { get; set; }
        public decimal NominalBayar { get; set; }
        public decimal Kembalian { get; set; }
        public List<ItemStrukDto> RincianStruk { get; set; } = new();
    }
}