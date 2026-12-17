using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace AgenciaTurismo.Pages
{
    [Authorize]
    public class ViewNotesModel : PageModel
    {
        private readonly string _pasta;

        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _pasta = Path.Combine(
                environment.WebRootPath, "files");

            Directory.CreateDirectory(_pasta);
        }

        [BindProperty]
        [Required(ErrorMessage = "Digite uma anotação.")]
        [StringLength(5000, ErrorMessage =
            "A anotação deve possuir até 5000 caracteres.")]
        public string Nota { get; set; } = "";

        public List<string> Arquivos { get; set; } = new();

        public string? Conteudo { get; set; }

        public string? ArquivoSelecionado { get; set; }

        public async Task<IActionResult> OnGetAsync(string? arquivo)
        {
            CarregarArquivos();

            if (!string.IsNullOrWhiteSpace(arquivo))
            {
                if (!Arquivos.Contains(arquivo))
                {
                    return NotFound();
                }

                string caminho = Path.Combine(_pasta, arquivo);

                Conteudo = await System.IO.File.ReadAllTextAsync(caminho);

                ArquivoSelecionado = arquivo;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CarregarArquivos();
                return Page();
            }

            string nomeArquivo =
                $"nota_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.txt";

            string caminho = Path.Combine(_pasta, nomeArquivo);

            await System.IO.File.WriteAllTextAsync(
                caminho, Nota);

            return RedirectToPage(new { arquivo = nomeArquivo });
        }

        private void CarregarArquivos()
        {
            Arquivos = new DirectoryInfo(_pasta)
                .GetFiles("*.txt")
                .Where(a => !a.Attributes.HasFlag(
                    FileAttributes.ReparsePoint))
                .OrderByDescending(a => a.LastWriteTime)
                .Select(a => a.Name)
                .ToList();
        }
    }
}