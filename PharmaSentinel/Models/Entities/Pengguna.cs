using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("pengguna")]
    public class Pengguna
    {
        [Key]
        [Column("id_pengguna")]
        public int IdPengguna { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("nama_lengkap")]
        public string NamaLengkap { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("peran")]
        public string Peran { get; set; } = "Kasir"; // "Admin", "Gudang", atau "Kasir"

        [Column("is_aktif")]
        public bool IsAktif { get; set; } = true;

        public ICollection<Penjualan> DaftarPenjualan { get; set; } = new List<Penjualan>();
    }
}