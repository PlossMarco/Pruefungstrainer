using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pruefungstrainer.Pages.Fragen
{
    public class EditModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public EditModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Frage Frage { get; set; } = new();

        public SelectList ThemaAuswahl { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var frage = await _context.Fragen.FindAsync(id);

            if (frage == null)
            {
                return NotFound();
            }

            Frage = frage;
            ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");
                return Page();
            }

            _context.Fragen.Update(Frage);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}