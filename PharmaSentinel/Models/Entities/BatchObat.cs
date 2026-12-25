using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("batch_obat")]
    public class BatchObat
    {
        [Key]
        [Column("id_batch")]
        public int IdBatch { get; set; }

        [Required]
        [Column("id_obat")]
        public int IdObat { get; set; }

        [Required]
        [Column("id_pemasok")]
        public int IdPemasok { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nomor_batch")]
        public string NomorBatch { get; set; } = string.Empty;

        [Column("tanggal_masuk")]
        public DateTime TanggalMasuk { get; set; }

        // Kolom Kunci Sorting Algoritma FEFO (Ascending)
        [Column("tanggal_kadaluwarsa")]
        public DateTime TanggalKadaluwarsa { get; set; }

        [Column("stok_sisa")]
        public int StokSisa { get; set; }

        [Column("harga_beli", TypeName = "decimal(12,2)")]
        public decimal HargaBeli { get; set; }

        // Navigasi Relasi
        [ForeignKey("IdObat")]
        public Obat? Obat { get; set; }

        [ForeignKey("IdPemasok")]
        public Pemasok? Pemasok { get; set; }

        public ICollection<DetailPenjualan> DaftarDetailPenjualan { get; set; } = new List<DetailPenjualan>();
    }
}