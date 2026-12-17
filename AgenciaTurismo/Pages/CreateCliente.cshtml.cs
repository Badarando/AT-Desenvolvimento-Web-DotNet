using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class CreateClienteModel : PageModel
    {
        private readonly TurismoService _turismoService;

        public CreateClienteModel(TurismoService turismoService)
        {
            _turismoService = turismoService;
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = new();

        public List<Cliente> Clientes { get; set; } = new();

        public void OnGet()
        {
            Clientes = _turismoService.ListarClientes();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Clientes = _turismoService.ListarClientes();

                return Page();
            }

            Cliente.Nome = Cliente.Nome.Trim();
            Cliente.Email = Cliente.Email.Trim();

            if (Cliente.Nome.Length < 3)
            {
                ModelState.AddModelError(
                    "Cliente.Nome",
                    "O nome deve possuir pelo menos 3 caracteres.");

                Clientes = _turismoService.ListarClientes();

                return Page();
            }

            bool cadastrado =
                _turismoService.AdicionarCliente(Cliente);

            if (!cadastrado)
            {
                ModelState.AddModelError(
                    "Cliente.Email",
                    "Este e-mail já está cadastrado.");

                Clientes = _turismoService.ListarClientes();

                return Page();
            }

            return RedirectToPage();
        }
    }
}