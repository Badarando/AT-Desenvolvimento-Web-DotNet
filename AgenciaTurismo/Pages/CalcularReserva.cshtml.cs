using AgenciaTurismo.Delegates;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class CalcularReservaModel : PageModel
    {
        private readonly LogService _logService;

        public CalcularReservaModel(LogService logService)
        {
            _logService = logService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Informe a quantidade de diárias.")]
        [Range(1, 365, ErrorMessage = "Informe entre 1 e 365 diárias.")]
        public int? Diarias { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Informe o preço da diária.")]
        [Range(0.01, 1000000, ErrorMessage = "Informe um preço válido.")]
        public decimal? Preco { get; set; }

        public decimal? ValorTotal { get; set; }

        public decimal? DiariaComDesconto { get; set; }

        public decimal? TotalComDesconto { get; set; }

        public List<string> Logs { get; set; } = new();

        public void OnGet()
        {
            Logs = _logService.ObterLogs();
        }

        public void OnPost()
        {
            Logs = _logService.ObterLogs();

            if (!ModelState.IsValid ||
                !Diarias.HasValue ||
                !Preco.HasValue)
            {
                return;
            }

            // Ex.1 - Delegate
            CalculateDelegate calcularDesconto = AplicarDesconto;

            DiariaComDesconto = calcularDesconto(Preco.Value);

            // Ex. 3 - Func com expressão lambda
            Func<int, int, decimal> calcularTotal =
                (diarias, precoCentavos) =>
                    diarias * (precoCentavos / 100m);

            int precoCentavos = Convert.ToInt32(Preco.Value * 100);

            ValorTotal = calcularTotal(Diarias.Value, precoCentavos);

            TotalComDesconto = calcularDesconto(ValorTotal.Value);

            // Ex. 2 - Multicast Delegate
            _logService.RegistrarLog(
                $"Reserva simulada: {Diarias} diárias. " +
                $"Total: R$ {ValorTotal:F2}. " +
                $"Com desconto: R$ {TotalComDesconto:F2}");

            Logs = _logService.ObterLogs();
        }

        private decimal AplicarDesconto(decimal preco)
        {
            return preco * 0.90m;
        }
    }
}