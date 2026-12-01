using System.Threading.RateLimiting;
using Hubhen.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// No Azure App Service, a pasta do site é substituída a cada deploy; %HOME%/data persiste.
var dataDir = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME") is not null
    ? Path.Combine(Environment.GetEnvironmentVariable("HOME")!, "data")
    : Path.Combine(builder.Environment.ContentRootPath, "App_Data");
var dbPath = Path.Combine(dataDir, "hubhen.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? $"Data Source={dbPath}"));

builder.Services.AddSingleton<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Admin/Login";
        o.Cookie.Name = "hubhen.auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// Limita tentativas de login por IP (10 por minuto)
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/Admin");
    o.Conventions.AllowAnonymousToPage("/Admin/Login");
});

var app = builder.Build();

// Aplica migrações do banco ao iniciar
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// Comando: dotnet run -- set-admin <usuario> <senha>
if (args is ["set-admin", var username, var password])
{
    await SetAdminAsync(app.Services, username, password);
    return;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();

static async Task SetAdminAsync(IServiceProvider services, string username, string password)
{
    if (password.Length < 8)
    {
        Console.WriteLine("A senha precisa ter pelo menos 8 caracteres.");
        return;
    }

    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>();

    var user = await db.AdminUsers.FirstOrDefaultAsync(u => u.Username == username);
    if (user is null)
    {
        user = new AdminUser { Username = username };
        db.AdminUsers.Add(user);
    }
    user.PasswordHash = hasher.HashPassword(user, password);
    await db.SaveChangesAsync();
    Console.WriteLine($"Admin '{username}' salvo.");
}
