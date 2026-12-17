using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AgenciaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        [ValidateNever]
        public Cliente Cliente { get; set; } = null!;

        public int PacoteTuristicoId { get; set; }

        [ValidateNever]
        public PacoteTuristico PacoteTuristico { get; set; } = null!;

        public DateTime DataReserva { get; set; }

        public event Action<string>? CapacityReached;

        public bool VerificarCapacidade(
            int reservasAtuais,
            int capacidadeMaxima)
        {
            if (reservasAtuais >= capacidadeMaxima)
            {
                CapacityReached?.Invoke(
                    "Capacidade máxima atingida. " +
                    "Não é possível realizar uma nova reserva.");

                return false;
            }

            return true;
        }
    }
}