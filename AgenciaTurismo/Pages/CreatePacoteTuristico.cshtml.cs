using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class CreatePacoteTuristicoModel : PageModel
    {
        private readonly TurismoService _turismoService;

        public CreatePacoteTuristicoModel(
            TurismoService turismoService)
        {
            _turismoService = turismoService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public List<PacoteTuristico> Pacotes { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "O nome é obrigatório.")]
            [MinLength(3, ErrorMessage =
                "O nome deve possuir pelo menos 3 caracteres.")]
            public string Titulo { get; set; } = "";

            [Required(ErrorMessage = "Informe a data de início.")]
            public DateTime? DataInicio { get; set; }

            [Required(ErrorMessage = "Informe a capacidade máxima.")]
            [Range(1, int.MaxValue, ErrorMessage =
                "A capacidade deve ser maior que zero.")]
            public int? CapacidadeMaxima { get; set; }

            [Required(ErrorMessage = "Informe o preço da diária.")]
            [Range(0.01, 1000000, ErrorMessage =
                "Informe um preço entre 0,01 e 1.000.000.")]
            public decimal? Preco { get; set; }
        }

        public void OnGet()
        {
            Pacotes = _turismoService.ListarPacotes();
        }

        public IActionResult OnPost()
        {
            if (Input.DataInicio <= DateTime.Today)
            {
                ModelState.AddModelError(
                    "Input.DataInicio",
                    "A data deve ser futura.");
            }

            if (!ModelState.IsValid)
            {
                Pacotes = _turismoService.ListarPacotes();

                return Page();
            }

            PacoteTuristico pacote = new PacoteTuristico
            {
                Titulo = Input.Titulo.Trim(),
                DataInicio = Input.DataInicio.GetValueOrDefault(),
                CapacidadeMaxima = Input.CapacidadeMaxima.GetValueOrDefault(),
                Preco = Input.Preco.GetValueOrDefault()
            };

            _turismoService.AdicionarPacote(pacote);

            return RedirectToPage();
        }
    }
}