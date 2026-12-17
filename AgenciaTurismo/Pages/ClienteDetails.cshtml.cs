using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class ClienteDetailsModel : PageModel
    {
        private readonly TurismoService _turismoService;

        public ClienteDetailsModel(TurismoService turismoService)
        {
            _turismoService = turismoService;
        }

        public Cliente Cliente { get; set; } = null!;

        public IActionResult OnGet(int id)
        {
            var cliente = _turismoService.BuscarClientePorId(id);

            if (cliente == null)
            {
                return NotFound();
            }

            Cliente = cliente;

            return Page();
        }
    }
}
