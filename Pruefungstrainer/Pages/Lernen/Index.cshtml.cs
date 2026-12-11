using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pruefungstrainer.Data;

namespace Pruefungstrainer.Pages.Lernen
{
    public class IndexModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public IndexModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        public SelectList ThemaAuswahl { get; set; } = null!;

        public void OnGet()
        {
            ThemaAuswahl = new SelectList(_context.Themen, "Id", "Name");
        }
    }
}
