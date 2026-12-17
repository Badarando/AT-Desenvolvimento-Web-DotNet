using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadeDestinoPages;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public CreateModel.InputModel Input { get; set; } = new();

    public SelectList Paises { get; set; } = null!;

    public List<PacoteTuristico> Pacotes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cidade = await _context.CidadesDestino
            .Include(c => c.PacotesTuristicos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cidade == null)
        {
            return NotFound();
        }

        Input.Nome = cidade.Nome;
        Input.PaisDestinoId = cidade.PaisDestinoId;

        Input.PacotesSelecionados = cidade.PacotesTuristicos
            .Select(p => p.Id)
            .ToList();

        await CarregarDadosAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var cidade = await _context.CidadesDestino
            .Include(c => c.PacotesTuristicos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cidade == null)
        {
            return NotFound();
        }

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
                "Input.PaisDestinoId", "País inválido.");

            await CarregarDadosAsync();
            return Page();
        }

        var pacotes = await _context.PacotesTuristicos
            .Where(p => Input.PacotesSelecionados.Contains(p.Id))
            .ToListAsync();

        if (pacotes.Count != Input.PacotesSelecionados.Distinct().Count())
        {
            ModelState.AddModelError("", "Pacote inválido.");

            await CarregarDadosAsync();
            return Page();
        }

        cidade.Nome = Input.Nome.Trim();
        cidade.PaisDestinoId = paisId;

        cidade.PacotesTuristicos.Clear();

        foreach (var pacote in pacotes)
        {
            cidade.PacotesTuristicos.Add(pacote);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task CarregarDadosAsync()
    {
        var paises = await _context.PaisesDestino
            .OrderBy(p => p.Nome)
            .ToListAsync();

        Paises = new SelectList(paises, "Id", "Nome");

        Pacotes = await _context.PacotesTuristicos
            .AsNoTracking()
            .OrderBy(p => p.Titulo)
            .ToListAsync();
    }
}