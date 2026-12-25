namespace PharmaSentinel.Models.ViewModels
{
    // 1. Data per batch untuk kalkulasi preview FEFO
    public class BatchItemPosDto
    {
        public string BatchNo { get; set; } = string.Empty;
        public string EdFormatted { get; set; } = string.Empty;
        public int Stock { get; set; }
    }

    // 2. Data kartu obat siap jual
    public class ObatPosItemDto
    {
        public int IdObat { get; set; }
        public string KodeObat { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = string.Empty;
        public decimal HargaJual { get; set; }
        public int TotalStok { get; set; }
        public int StokMinimumAlert { get; set; } = 5;
        public string ClosestBatchNo { get; set; } = "-";
        public string ClosestBatchED { get; set; } = "-";
        public string ClosestBatchEDIso { get; set; } = "9999-12-31";
        public List<BatchItemPosDto> Batches { get; set; } = new();
    }

    // 3. ViewModel Utama Halaman Kasir POS
    public class KasirPosViewModel
    {
        public bool IsShiftAktif { get; set; }
        public int IdSesiAktif { get; set; }
        public decimal ModalAwalAktif { get; set; } = 100000;
        public string NamaKasir { get; set; } = string.Empty;
        public int TotalNotaShift { get; set; }
        public decimal TotalOmzetShift { get; set; }
        public List<string> DaftarKategori { get; set; } = new();
        public List<ObatPosItemDto> KatalogObat { get; set; } = new();
    }

    // DTO Khusus Riwayat Transaksi Shift Kasir
    public class RiwayatItemDto
    {
        public string NamaObat { get; set; } = string.Empty;
        public int Jumlah { get; set; }
        public string NoBatch { get; set; } = string.Empty;
        public string Ed { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
    }

    public class RiwayatTrxDto
    {
        public int Id { get; set; }
        public string NoFaktur { get; set; } = string.Empty;
        public string WaktuIso { get; set; } = string.Empty;
        public string WaktuFmt { get; set; } = string.Empty;
        public string WaktuFull { get; set; } = string.Empty;
        public decimal TotalBayar { get; set; }
        public bool IsSplit { get; set; }
        public List<RiwayatItemDto> Items { get; set; } = new();
    }

    public class KasirRiwayatShiftViewModel
    {
        public bool IsShiftAktif { get; set; }
        public decimal ModalAwalAktif { get; set; } = 100000;
        public int TotalNota { get; set; }
        public decimal TotalOmzet { get; set; }
        public List<RiwayatTrxDto> DaftarTransaksi { get; set; } = new();
    }
}