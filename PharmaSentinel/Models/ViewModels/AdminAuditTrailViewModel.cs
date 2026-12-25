namespace PharmaSentinel.Models.ViewModels
{
    public class AuditTrailRowDto
    {
        public int IdAudit { get; set; }
        public string WaktuFmt { get; set; } = string.Empty;
        public string WaktuIso { get; set; } = string.Empty;
        public string NamaPengguna { get; set; } = string.Empty;
        public string Peran { get; set; } = string.Empty;
        public string Modul { get; set; } = string.Empty;
        public string JenisAksi { get; set; } = string.Empty;
        public string DeskripsiRingkas { get; set; } = string.Empty;
        public string? DataSebelum { get; set; }
        public string? DataSesudah { get; set; }
        public string BadgeClass { get; set; } = string.Empty;
    }

    public class AdminAuditTrailViewModel
    {
        public int TotalLogTercatat { get; set; }
        public int TotalAksiHariIni { get; set; }
        public List<string> DaftarModul { get; set; } = new();
        public List<string> DaftarJenisAksi { get; set; } = new();
        public List<AuditTrailRowDto> LogEntries { get; set; } = new();
    }
}