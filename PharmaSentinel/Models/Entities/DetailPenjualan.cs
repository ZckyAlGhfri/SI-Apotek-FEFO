using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("detail_penjualan")]
    public class DetailPenjualan
    {
        [Key]
        [Column("id_detail")]
        public int IdDetail { get; set; }

        [Required]
        [Column("id_penjualan")]
        public int IdPenjualan { get; set; }

        // Relasi langsung ke BATCH untuk menjamin ketelusuran FEFO
        [Required]
        [Column("id_batch")]
        public int IdBatch { get; set; }

        [Column("jumlah")]
        public int Jumlah { get; set; }

        [Column("harga_satuan", TypeName = "decimal(12,2)")]
        public decimal HargaSatuan { get; set; }

        [Column("subtotal", TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        // Navigasi Relasi
        [ForeignKey("IdPenjualan")]
        public Penjualan? Penjualan { get; set; }

        [ForeignKey("IdBatch")]
        public BatchObat? BatchObat { get; set; }
    }
}