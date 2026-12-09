using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pruefungstrainer.Pages.Fragen
{

public class IndexModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public IndexModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        public List<Frage>
        Fragen
        { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? ThemaId { get; set; }

        public SelectList ThemaAuswahl { get; set; } = null!;

        public async Task OnGetAsync()
        {
            ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");

            var abfrage = _context.Fragen.Include(h => h.Thema).AsQueryable();

            if (ThemaId != null)
            {
                abfrage = abfrage.Where(h => h.ThemaId == ThemaId);
            }

            Fragen = await abfrage.ToListAsync();
        }
    }
}
