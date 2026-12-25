using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("pemasok")]
    public class Pemasok
    {
        [Key]
        [Column("id_pemasok")]
        public int IdPemasok { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nama_pemasok")]
        public string NamaPemasok { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("no_telepon")]
        public string? NoTelepon { get; set; }

        [Column("alamat", TypeName = "TEXT")]
        public string? Alamat { get; set; }

        // Relasi 1-ke-N ke Batch
        public ICollection<BatchObat> DaftarBatch { get; set; } = new List<BatchObat>();
        [Column("is_dihapus")]
        public bool IsDihapus { get; set; } = false;

        [Column("dihapus_pada")]
        public DateTime? DihapusPada { get; set; }

        [Column("dihapus_oleh")]
        public string? DihapusOleh { get; set; }
    }
}