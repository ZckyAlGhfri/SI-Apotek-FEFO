using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSentinel.Data;
using PharmaSentinel.Models.ViewModels;

namespace PharmaSentinel.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            // Jika user sudah login, langsung lempar ke halamannya
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Dashboard", "Admin");
                if (User.IsInRole("Kasir")) return RedirectToAction("Index", "Kasir");
            }

            return View(new LoginViewModel());
        }

        // POST: /Account/Login (Verifikasi Kredensial Nyata ke MySQL)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Hash password input untuk dibandingkan dengan hash di MySQL
            var hashedInput = DbInitializer.HashPassword(model.Password);

            var user = await _context.Pengguna
                .FirstOrDefaultAsync(u => u.Username.ToLower() == model.Username.ToLower() && u.PasswordHash == hashedInput);

            if (user == null)
            {
                model.ErrorMessage = "Username atau kata sandi tidak valid!";
                return View(model);
            }

            await SignInUserAsync(user.Username, user.NamaLengkap, user.Peran);

            // Redirect sesuai peran hak akses (RBAC)
            if (user.Peran == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            return RedirectToAction("Index", "Kasir");
        }

        // GET: /Account/QuickLogin?role=Kasir (Pintasan 1-Klik untuk Presentasi Dosen)
        [HttpGet]
        public async Task<IActionResult> QuickLogin(string role)
        {
            var user = await _context.Pengguna.FirstOrDefaultAsync(u => u.Peran == role);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            await SignInUserAsync(user.Username, user.NamaLengkap, user.Peran);

            if (user.Peran == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            return RedirectToAction("Index", "Kasir");
        }

        // GET: /Account/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // Helper untuk Menerbitkan Cookie Sesi
        private async Task SignInUserAsync(string username, string namaLengkap, string peran)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.GivenName, namaLengkap),
                new Claim(ClaimTypes.Role, peran)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }
    }
}