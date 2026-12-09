using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pruefungstrainer.Pages.Fragen
{
    public class CreateModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public CreateModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Frage Frage { get; set; } = new();

        public SelectList ThemaAuswahl { get; set; } = null!;

        public void OnGet()
        {
            ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");
                return Page();
            }

            _context.Fragen.Add(Frage);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
