using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Clubs;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Club> Clubs { get; set; } = new();

    public async Task OnGetAsync()
    {
        Clubs = await _context.Clubs.ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club != null)
        {
            _context.Clubs.Remove(club);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Клуб удален";
        }
        return RedirectToPage();
    }
}
