using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AgenciaTurismo.Pages
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Informe o usuário.")]
        public string Usuario { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Informe a senha.")]
        public string Senha { get; set; } = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync(
            string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Usuario == "admin" && Senha == "Turismo@2026")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Usuario),
                    new Claim(ClaimTypes.Role, "Administrador")
                };

                var identidade = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identidade);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                if (Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl!);
                }

                return RedirectToPage("/Index");
            }

            ModelState.AddModelError("",
                "Usuário ou senha inválidos.");

            return Page();
        }
    }
}