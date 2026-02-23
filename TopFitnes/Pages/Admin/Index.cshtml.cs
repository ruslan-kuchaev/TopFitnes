using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;

namespace TopFitnes.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int TotalUsers { get; set; }
    public int TotalClubs { get; set; }
    public int TotalTrainers { get; set; }
    public int ActiveMemberships { get; set; }

    public async Task OnGetAsync()
    {
        TotalUsers = await _context.Users.CountAsync();
        TotalClubs = await _context.Clubs.CountAsync();
        TotalTrainers = await _context.Trainers.CountAsync();
        ActiveMemberships = await _context.UserMemberships
            .Where(um => um.IsActive && um.EndDate > DateTime.UtcNow)
            .CountAsync();
    }
}
