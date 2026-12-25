namespace PharmaSentinel.Models.ViewModels
{
    // Rincian item obat dan nomor batch yang terpotong pada suatu nota
    public class AuditItemBatchDto
    {
        public string NamaObat { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public string NomorBatch { get; set; } = string.Empty;
        public string TanggalKadaluwarsaFmt { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
    }

    // Baris nota transaksi untuk diaudit
    public class AuditTrxRowDto
    {
        public int IdPenjualan { get; set; }
        public string NoFaktur { get; set; } = string.Empty;
        public string WaktuFmt { get; set; } = string.Empty;
        public string WaktuIso { get; set; } = string.Empty;
        public decimal TotalBayar { get; set; }
        public string MetodeBayar { get; set; } = "Tunai";
        public bool IsSplitBatch { get; set; }
        public List<AuditItemBatchDto> RincianBatch { get; set; } = new();
    }

    // Item Baris pada Tabel Antrean Master Shift (Level 1)
    public class SesiShiftQueueItemDto
    {
        public int IdSesi { get; set; }
        public string NamaKasir { get; set; } = string.Empty;
        public string UsernameKasir { get; set; } = string.Empty;
        public DateTime WaktuBuka { get; set; }
        public string WaktuBukaFmt { get; set; } = string.Empty;
        public string WaktuTutupFmt { get; set; } = string.Empty;
        public decimal ModalAwal { get; set; }
        public decimal TotalPenjualan { get; set; }
        public decimal? FisikKasLaci { get; set; }
        public decimal? SelisihKas { get; set; }
        public string Status { get; set; } = "Aktif"; // Aktif, Menunggu_Audit, Disahkan
        public string? MetodePenyelesaian { get; set; }
        public string? NoBeritaAcara { get; set; }
        
        // Aturan FIFO: Apakah shift ini berhak diaudit saat ini?
        public bool IsEligibleToAudit { get; set; }
        public int? BlockedBySesiId { get; set; }
    }

    // ViewModel untuk Halaman Utama Antrean Shift (Master Queue)
    public class AdminAuditShiftQueueViewModel
    {
        public int TotalMenungguAudit { get; set; }
        public int TotalSesiAktif { get; set; }
        public int TotalDisahkan { get; set; }
        public List<SesiShiftQueueItemDto> AntreanSesi { get; set; } = new();
    }

    // ViewModel untuk Halaman Rincian Audit Per Sesi (Detail View)
    public class AdminAuditShiftDetailViewModel
    {
        public SesiShiftQueueItemDto Sesi { get; set; } = new();
        public List<AuditTrxRowDto> DaftarTransaksi { get; set; } = new();
    }
}