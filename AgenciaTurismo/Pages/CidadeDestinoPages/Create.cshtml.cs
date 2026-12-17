using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Pages.CidadeDestinoPages;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public SelectList Paises { get; set; } = null!;

    public List<PacoteTuristico> Pacotes { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Informe o nome da cidade.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "O nome deve possuir entre 2 e 100 caracteres.")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "Selecione um país.")]
        public int? PaisDestinoId { get; set; }

        public List<int> PacotesSelecionados { get; set; } = new();
    }

    public async Task OnGetAsync()
    {
        await CarregarDadosAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarDadosAsync();
            return Page();
        }

        int paisId = Input.PaisDestinoId.GetValueOrDefault();

        bool paisExiste = await _context.PaisesDestino
            .AnyAsync(p => p.Id == paisId);

        if (!paisExiste)
        {
            ModelState.AddModelError(
                "Input.PaisDestinoId",
                "País inválido.");

            await CarregarDadosAsync();
            return Page();
        }

        var pacotes = await _context.PacotesTuristicos
            .Where(p => Input.PacotesSelecionados.Contains(p.Id))
            .ToListAsync();

        if (pacotes.Count != Input.PacotesSelecionados.Distinct().Count())
        {
            ModelState.AddModelError(
                "",
                "Um dos pacotes selecionados é inválido.");

            await CarregarDadosAsync();
            return Page();
        }

        var cidade = new CidadeDestino
        {
            Nome = Input.Nome.Trim(),
            PaisDestinoId = paisId,
            PacotesTuristicos = pacotes
        };

        _context.CidadesDestino.Add(cidade);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task CarregarDadosAsync()
    {
        var paises = await _context.PaisesDestino
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync();

        Paises = new SelectList(paises, "Id", "Nome");

        Pacotes = await _context.PacotesTuristicos
            .AsNoTracking()
            .OrderBy(p => p.Titulo)
            .ToListAsync();
    }
}