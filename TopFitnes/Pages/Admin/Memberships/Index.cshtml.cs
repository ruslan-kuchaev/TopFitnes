using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Memberships;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Membership> Memberships { get; set; } = new();

    public async Task OnGetAsync()
    {
        Memberships = await _context.Memberships.ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var membership = await _context.Memberships.FindAsync(id);
        if (membership != null)
        {
            _context.Memberships.Remove(membership);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Абонемент удален";
        }
        return RedirectToPage();
    }
}
