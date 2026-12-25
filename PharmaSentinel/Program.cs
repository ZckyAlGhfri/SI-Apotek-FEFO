using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller & Views
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<PharmaSentinel.Services.IFEFOEngineService, PharmaSentinel.Services.FEFOEngineService>();
// Registrasi Audit Service
builder.Services.AddScoped<PharmaSentinel.Services.IAuditService, PharmaSentinel.Services.AuditService>();

// 2. Database Context MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PharmaSentinel.Data.AppDbContext>(options =>
    options.UseMySQL(connectionString!));

// 3. Layanan Autentikasi Cookie (Sesi Login Pengguna)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

// 4. Eksekusi Database Seeder Otomatis
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<PharmaSentinel.Data.AppDbContext>();
        PharmaSentinel.Data.DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Terjadi kesalahan saat memeriksa database seeder.");
    }
}

// 5. Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// PENTING: Autentikasi harus sebelum Otorisasi
app.UseAuthentication();
app.UseAuthorization();

// Rute Default: Langsung Buka Halaman Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();