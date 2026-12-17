using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class CreateReservaModel : PageModel
    {
        private readonly TurismoService _turismoService;
        private readonly LogService _logService;

        public CreateReservaModel(
            TurismoService turismoService,
            LogService logService)
        {
            _turismoService = turismoService;
            _logService = logService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public SelectList Pacotes { get; set; } = null!;

        public List<Reserva> Reservas { get; set; } = new();

        public class InputModel
        {
            [Required(ErrorMessage = "O nome é obrigatório.")]
            [MinLength(3, ErrorMessage =
                "O nome deve possuir pelo menos 3 caracteres.")]
            public string NomeCliente { get; set; } = "";

            [Required(ErrorMessage = "O e-mail é obrigatório.")]
            [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
            public string EmailCliente { get; set; } = "";

            [Required(ErrorMessage = "Selecione um pacote.")]
            public int? PacoteTuristicoId { get; set; }
        }

        public void OnGet()
        {
            CarregarDados();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CarregarDados();
                return Page();
            }

            Reserva reserva = new Reserva
            {
                PacoteTuristicoId =
                    Input.PacoteTuristicoId.GetValueOrDefault()
            };

            string? erro = _turismoService.AdicionarReserva(
                reserva,
                Input.NomeCliente.Trim(),
                Input.EmailCliente.Trim());

            if (erro != null)
            {
                ModelState.AddModelError("", erro);
                CarregarDados();
                return Page();
            }

            _logService.RegistrarLog(
                $"Reserva {reserva.Id} realizada para o pacote " +
                $"{reserva.PacoteTuristicoId}.");

            return RedirectToPage();
        }

        private void CarregarDados()
        {
            Pacotes = new SelectList(
                _turismoService.ListarPacotes(),
                "Id",
                "Titulo");

            Reservas = _turismoService.ListarReservas();
        }
    }
}