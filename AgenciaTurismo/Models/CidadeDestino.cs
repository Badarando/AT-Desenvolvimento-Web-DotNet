using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AgenciaTurismo.Models
{
    public class CidadeDestino
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = "";

        public int PaisDestinoId { get; set; }

        [ValidateNever]
        public PaisDestino PaisDestino { get; set; } = null!;

        public List<PacoteTuristico> PacotesTuristicos
        { get; set; } = new();

        public DateTime? DeletedAt { get; set; }
    }
}
