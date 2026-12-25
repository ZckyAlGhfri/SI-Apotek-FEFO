using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("kategori")]
    public class Kategori
    {
        [Key]
        [Column("id_kategori")]
        public int IdKategori { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nama_kategori")]
        public string NamaKategori { get; set; } = string.Empty;

        // Relasi 1-ke-N ke Obat
        public ICollection<Obat> DaftarObat { get; set; } = new List<Obat>();
    }
}