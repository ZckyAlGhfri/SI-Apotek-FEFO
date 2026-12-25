namespace PharmaSentinel.Services
{
    public interface IAuditService
    {
        Task CatatAktivitasAsync(string namaPengguna, string peran, string modul, string jenisAksi, string deskripsi, string? dataSebelum = null, string? dataSesudah = null);
    }
}