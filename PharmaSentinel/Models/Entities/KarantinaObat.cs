using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaSentinel.Models.Entities
{
    [Table("karantina_obat")]
    public class KarantinaObat
    {
        [Key]
        [Column("id_karantina")]
        public int IdKarantina { get; set; }

        [Required]
        [Column("id_batch")]
        public int IdBatch { get; set; }

        [Column("jumlah_ditarik")]
        public int JumlahDitarik { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("alasan_penarikan")]
        public string AlasanPenarikan { get; set; } = string.Empty;

        [Column("tanggal_penarikan")]
        public DateTime TanggalPenarikan { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        [Column("status_kelayakan")]
        public string StatusKelayakan { get; set; } = "Bisa_Retur"; // "Bisa_Retur" atau "Wajib_Musnah"

        [Required]
        [MaxLength(50)]
        [Column("status_penyelesaian")]
        public string StatusPenyelesaian { get; set; } = "Diisolasi"; // "Diisolasi", "Diretur", "Dimusnahkan"

        [Column("tanggal_penyelesaian")]
        public DateTime? TanggalPenyelesaian { get; set; }

        [MaxLength(100)]
        [Column("no_berita_acara")]
        public string? NoBeritaAcara { get; set; }

        [ForeignKey("IdBatch")]
        public BatchObat? BatchObat { get; set; }
    }
}