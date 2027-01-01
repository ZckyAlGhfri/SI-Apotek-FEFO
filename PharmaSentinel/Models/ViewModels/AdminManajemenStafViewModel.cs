namespace PharmaSentinel.Models.ViewModels
{
    public class StafRowDto
    {
        public int IdPengguna { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string Peran { get; set; } = string.Empty;
        public bool IsAktif { get; set; }
        public int JumlahTransaksi { get; set; }
        public int JumlahShift { get; set; }
    }

    public class AdminManajemenStafViewModel
    {
        public int TotalStaf { get; set; }
        public int TotalAktif { get; set; }
        public int TotalNonaktif { get; set; }
        public int TotalAdmin { get; set; }
        public int TotalGudang { get; set; }
        public int TotalKasir { get; set; }
        public string CurrentUsername { get; set; } = string.Empty;
        public List<StafRowDto> DaftarStaf { get; set; } = new();
    }

    public class TambahStafRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string Peran { get; set; } = "Kasir";
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateStafRequestDto
    {
        public int IdPengguna { get; set; }
        public string NamaLengkap { get; set; } = string.Empty;
        public string Peran { get; set; } = "Kasir";
    }

    public class ToggleAktifStafRequestDto
    {
        public int IdPengguna { get; set; }
    }

    public class ResetPasswordStafRequestDto
    {
        public int IdPengguna { get; set; }
        public string PasswordBaru { get; set; } = string.Empty;
    }
}
