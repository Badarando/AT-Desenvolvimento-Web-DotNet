using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.CidadeDestinoPages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public IList<CidadeDestino> CidadeDestino { get; set; }
        = new List<CidadeDestino>();

    public async Task OnGetAsync()
    {
        CidadeDestino = await _context.CidadesDestino
            .AsNoTracking()
            .Include(c => c.PaisDestino)
            .Include(c => c.PacotesTuristicos)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }
}