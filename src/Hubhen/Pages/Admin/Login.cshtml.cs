using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Hubhen.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Hubhen.Pages.Admin;

[EnableRateLimiting("login")]
public class LoginModel(AppDbContext db, IPasswordHasher<AdminUser> hasher) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Informe o usuário.")]
    public string Username { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Informe a senha."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool NoAdminConfigured { get; private set; }

    public async Task OnGetAsync()
    {
        NoAdminConfigured = !await db.AdminUsers.AnyAsync();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        if (!ModelState.IsValid) return Page();

        var user = await db.AdminUsers.FirstOrDefaultAsync(u => u.Username == Username);
        var result = user is null
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, Password);

        if (user is null || result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Usuário ou senha incorretos.");
            return Page();
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, Password);
            await db.SaveChangesAsync();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, user.Username)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });

        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/Admin");
    }
}
