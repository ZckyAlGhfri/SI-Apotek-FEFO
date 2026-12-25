using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("sesi_shift")]
    public class SesiShift
    {
        [Key]
        [Column("id_sesi")]
        public int IdSesi { get; set; }

        [Required]
        [Column("id_pengguna")]
        public int IdPengguna { get; set; }

        [Column("waktu_buka")]
        public DateTime WaktuBuka { get; set; } = DateTime.Now;

        [Column("waktu_tutup")]
        public DateTime? WaktuTutup { get; set; }

        [Column("modal_awal", TypeName = "decimal(12,2)")]
        public decimal ModalAwal { get; set; } = 100000;

        [Column("total_penjualan_tunai", TypeName = "decimal(12,2)")]
        public decimal TotalPenjualanTunai { get; set; }

        [Column("total_penjualan_qris", TypeName = "decimal(12,2)")]
        public decimal TotalPenjualanQris { get; set; }

        [Column("total_fisik_laci", TypeName = "decimal(12,2)")]
        public decimal? TotalFisikLaci { get; set; }

        [Column("selisih_kas", TypeName = "decimal(12,2)")]
        public decimal? SelisihKas { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("status")]
        public string Status { get; set; } = "Aktif";

        [Column("catatan_kasir", TypeName = "TEXT")]
        public string? CatatanKasir { get; set; }

        [MaxLength(50)]
        [Column("metode_penyelesaian")]
        public string? MetodePenyelesaian { get; set; }

        [MaxLength(100)]
        [Column("no_berita_acara")]
        public string? NoBeritaAcara { get; set; }

        [Column("catatan_supervisor", TypeName = "TEXT")]
        public string? CatatanSupervisor { get; set; }

        [ForeignKey("IdPengguna")]
        public Pengguna? Pengguna { get; set; }
    }
}