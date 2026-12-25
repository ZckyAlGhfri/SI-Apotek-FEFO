using PharmaSentinel.Data;
using PharmaSentinel.Models.Entities;

namespace PharmaSentinel.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;

        public AuditService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CatatAktivitasAsync(string namaPengguna, string peran, string modul, string jenisAksi, string deskripsi, string? dataSebelum = null, string? dataSesudah = null)
        {
            try
            {
                var log = new AuditLog
                {
                    WaktuAktivitas = DateTime.Now,
                    NamaPengguna = namaPengguna,
                    Peran = peran,
                    Modul = modul,
                    JenisAksi = jenisAksi.ToUpper(),
                    DeskripsiRingkas = deskripsi,
                    DataSebelum = dataSebelum,
                    DataSesudah = dataSesudah
                };

                _context.AuditLog.Add(log);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Mencegah kegagalan audit menghentikan transaksi utama
            }
        }
    }
}