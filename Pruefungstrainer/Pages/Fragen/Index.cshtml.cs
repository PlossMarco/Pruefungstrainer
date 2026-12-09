using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;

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

        public async Task OnGetAsync()
        {
            Fragen = await _context.Fragen
            .Include(h => h.Thema)
            .ToListAsync();
        }
    }
}
