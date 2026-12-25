using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("audit_log")]
    public class AuditLog
    {
        [Key]
        [Column("id_audit")]
        public int IdAudit { get; set; }

        [Column("waktu_aktivitas")]
        public DateTime WaktuAktivitas { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(100)]
        [Column("nama_pengguna")]
        public string NamaPengguna { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("peran")]
        public string Peran { get; set; } = "Kasir";

        [Required]
        [MaxLength(50)]
        [Column("modul")]
        public string Modul { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [Column("jenis_aksi")]
        public string JenisAksi { get; set; } = "INFO"; // CREATE, UPDATE, SOFT_DELETE, TRANSAKSI_FEFO, dll

        [Required]
        [Column("deskripsi_ringkas", TypeName = "TEXT")]
        public string DeskripsiRingkas { get; set; } = string.Empty;

        [Column("data_sebelum", TypeName = "TEXT")]
        public string? DataSebelum { get; set; }

        [Column("data_sesudah", TypeName = "TEXT")]
        public string? DataSesudah { get; set; }
    }
}