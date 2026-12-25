using Microsoft.EntityFrameworkCore;
using PharmaSentinel.Models.Entities;

namespace PharmaSentinel.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // 7 Tabel Utama Basis Data Sesuai ERD
        public DbSet<Kategori> Kategori { get; set; } = null!;
        public DbSet<Pemasok> Pemasok { get; set; } = null!;
        public DbSet<Obat> Obat { get; set; } = null!;
        public DbSet<BatchObat> BatchObat { get; set; } = null!;
        public DbSet<Pengguna> Pengguna { get; set; } = null!;
        public DbSet<Penjualan> Penjualan { get; set; } = null!;
        public DbSet<DetailPenjualan> DetailPenjualan { get; set; } = null!;
        public DbSet<SesiShift> SesiShift { get; set; } = null!;
        public DbSet<KarantinaObat> KarantinaObat { get; set; } = null!;
        public DbSet<AuditLog> AuditLog { get; set; } = null!; // <-- Tambahkan ini
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optimasi Indeks untuk Performa Eksekusi Algoritma FEFO di Backend
            modelBuilder.Entity<BatchObat>()
                .HasIndex(b => b.TanggalKadaluwarsa)
                .HasDatabaseName("ix_batch_fefo_kadaluwarsa");

            // Mencegah penghapusan batch yang sudah pernah digunakan pada transaksi kasir (Integritas ACID)
            modelBuilder.Entity<DetailPenjualan>()
                .HasOne(d => d.BatchObat)
                .WithMany(b => b.DaftarDetailPenjualan)
                .HasForeignKey(d => d.IdBatch)
                .OnDelete(DeleteBehavior.Restrict);

            // GLOBAL QUERY FILTER: Otomatis sembunyikan obat yang dihapus dari seluruh query kasir/gudang
            modelBuilder.Entity<Obat>().HasQueryFilter(o => !o.IsDihapus);
            modelBuilder.Entity<Pemasok>().HasQueryFilter(p => !p.IsDihapus);
        }
    }
}