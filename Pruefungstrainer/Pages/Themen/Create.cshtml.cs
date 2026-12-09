using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pruefungstrainer.Data;
using Pruefungstrainer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pruefungstrainer.Pages.Themen
{
    public class CreateModel : PageModel
    {
        private readonly PruefungstrainerContext _context;

        public CreateModel(PruefungstrainerContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Thema Thema { get; set; } = new();

        public void OnGet()
        {
            
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Themen.Add(Thema);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Fragen/Index");
        }
    }
}
