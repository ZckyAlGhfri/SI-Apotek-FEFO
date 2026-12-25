namespace PharmaSentinel.Models.ViewModels
{
    // Item baris tabel Master Obat
    public class ObatKatalogRowDto
    {
        public int IdObat { get; set; }
        public string KodeObat { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = string.Empty;
        public decimal HargaJual { get; set; }
        public int StokMinimumAlert { get; set; }
        public int AkumulasiStokFisik { get; set; } // Dihitung dari batch aktif MySQL
        public bool IsStokTipis { get; set; }
        public bool IsDihapus { get; set; } = false;
    }

    // Item baris tabel Master Pemasok (PBF)
    public class PemasokRowDto
    {
        public int IdPemasok { get; set; }
        public string NamaPemasok { get; set; } = string.Empty;
        public string NoTelepon { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
        public int TotalBatchDisuplai { get; set; }
    }

    // ViewModel Utama Halaman Master Katalog
    public class AdminMasterKatalogViewModel
    {
        public int TotalSkuAktif { get; set; }
        public int TotalKategori { get; set; }
        public int SkuStokKritisCount { get; set; }
        public decimal RataRataHargaJual { get; set; }
        public List<string> DaftarKategori { get; set; } = new();
        public List<ObatKatalogRowDto> KatalogObat { get; set; } = new();
        public List<PemasokRowDto> KatalogPemasok { get; set; } = new();
    }

    // Request DTO untuk Simpan Obat Baru
    public class TambahObatRequestDto
    {
        public string KodeObat { get; set; } = string.Empty;
        public string NamaObat { get; set; } = string.Empty;
        public string NamaKategori { get; set; } = string.Empty;
        public string BentukSediaan { get; set; } = "Tablet";
        public decimal HargaJual { get; set; }
        public int StokMinimumAlert { get; set; } = 5;
    }

    // Request DTO untuk Update Ambang & Harga
    public class UpdateAmbangRequestDto
    {
        public int IdObat { get; set; }
        public decimal HargaJual { get; set; }
        public int StokMinimumAlert { get; set; }
    }

    // Request DTO untuk Tambah PBF
    public class TambahPemasokRequestDto
    {
        public string NamaPemasok { get; set; } = string.Empty;
        public string NoTelepon { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
    }
}