using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("penjualan")]
    public class Penjualan
    {
        [Key]
        [Column("id_penjualan")]
        public int IdPenjualan { get; set; }

        [Required]
        [Column("id_pengguna")]
        public int IdPengguna { get; set; }
        [Column("id_sesi")]
        public int? IdSesi { get; set; } // Mengikat transaksi ke Sesi Shift spesifik

        [Required]
        [MaxLength(50)]
        [Column("no_faktur")]
        public string NoFaktur { get; set; } = string.Empty;

        [Column("tanggal_transaksi")]
        public DateTime TanggalTransaksi { get; set; } = DateTime.Now;

        [Column("total_bayar", TypeName = "decimal(12,2)")]
        public decimal TotalBayar { get; set; }

        // Navigasi Relasi
        [ForeignKey("IdPengguna")]
        public Pengguna? Pengguna { get; set; }

        public ICollection<DetailPenjualan> DetailItems { get; set; } = new List<DetailPenjualan>();
        
        [ForeignKey("IdSesi")]
        public SesiShift? SesiShift { get; set; }
    }
}