using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("obat")]
    public class Obat
    {
        [Key]
        [Column("id_obat")]
        public int IdObat { get; set; }

        [Required]
        [Column("id_kategori")]
        public int IdKategori { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("kode_obat")]
        public string KodeObat { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("nama_obat")]
        public string NamaObat { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("bentuk_sediaan")]
        public string BentukSediaan { get; set; } = "Tablet";

        [Column("harga_jual", TypeName = "decimal(12,2)")]
        public decimal HargaJual { get; set; }

        [Column("stok_minimum_alert")]
        public int StokMinimumAlert { get; set; } = 5;

        // Navigasi Relasi
        [ForeignKey("IdKategori")]
        public Kategori? Kategori { get; set; }

        public ICollection<BatchObat> DaftarBatch { get; set; } = new List<BatchObat>();
        [Column("is_dihapus")]
        public bool IsDihapus { get; set; } = false;

        [Column("dihapus_pada")]
        public DateTime? DihapusPada { get; set; }

        [Column("dihapus_oleh")]
        public string? DihapusOleh { get; set; }
    }
}