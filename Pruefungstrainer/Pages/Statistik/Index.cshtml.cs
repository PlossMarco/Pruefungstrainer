using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pruefungstrainer.Data;

namespace Pruefungstrainer.Pages.Statistik
{
    public class ThemaZeile
    {
        public string Name { get; set; } = "";
        public int Anzahl { get; set; }
        public int Punkte { get; set; }
        public int MaxPunkte { get; set; }
        public double Prozent => MaxPunkte == 0 ? 0 : Punkte * 100.0 / MaxPunkte;
    }

    public class IndexModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public IndexModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        public List<ThemaZeile> Zeilen { get; set; } = new();

        public ThemaZeile Gesamt { get; set; } = new();

        public async Task OnGetAsync()
        {
            var zeilen = await _context.Antwortversuche
                .Select(t => new { Thema = t.Frage.Thema!.Name, Punkte = t.ErreichtePunkte, t.Frage.MaxPunkte })
                .GroupBy(x => x.Thema)
                .Select(g => new ThemaZeile
                {
                    Name = g.Key,
                    Anzahl = g.Count(),
                    Punkte = g.Sum(x => x.Punkte),
                    MaxPunkte = g.Sum(x => x.MaxPunkte)
                })
                .ToListAsync();

            Zeilen = zeilen.OrderBy(z => z.Prozent).ToList();

            Gesamt = new ThemaZeile
            {
                Name = "Gesamt",
                Anzahl = Zeilen.Sum(z => z.Anzahl),
                Punkte = Zeilen.Sum(z => z.Punkte),
                MaxPunkte = Zeilen.Sum(z => z.MaxPunkte)
            };
        }
    }
}