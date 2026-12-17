using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadeDestinoPages;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public CidadeDestino CidadeDestino { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cidade = await _context.CidadesDestino
            .AsNoTracking()
            .Include(c => c.PaisDestino)
            .Include(c => c.PacotesTuristicos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cidade == null)
        {
            return NotFound();
        }

        CidadeDestino = cidade;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var cidade = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .Include(c => c.PacotesTuristicos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cidade == null)
        {
            return NotFound();
        }

        if (cidade.PacotesTuristicos.Any())
        {
            CidadeDestino = cidade;

            ModelState.AddModelError("",
                "Esta cidade possui pacotes associados e não pode ser excluída.");

            return Page();
        }

        cidade.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}