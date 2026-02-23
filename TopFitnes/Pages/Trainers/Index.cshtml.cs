using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Trainers;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Trainer> Trainers { get; set; } = new();

    public async Task OnGetAsync()
    {
        Trainers = await _context.Trainers.Include(t => t.Club).ToListAsync();
    }
}
