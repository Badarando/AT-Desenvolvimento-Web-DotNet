using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models
{
    public class PaisDestino
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = "";

        public List<CidadeDestino> Cidades { get; set; } = new();
    }
}
