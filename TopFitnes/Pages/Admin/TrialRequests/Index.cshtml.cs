using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.TrialRequests;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<TrialRequest> Requests { get; set; } = new();
    public bool ShowPending { get; set; } = true;
    public int PendingCount { get; set; }
    public int ProcessedCount { get; set; }

    public async Task OnGetAsync(bool pending = true)
    {
        ShowPending = pending;
        
        Requests = await _context.TrialRequests
            .Include(r => r.Club)
            .Where(r => r.IsProcessed == !pending)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        PendingCount = await _context.TrialRequests.CountAsync(r => !r.IsProcessed);
        ProcessedCount = await _context.TrialRequests.CountAsync(r => r.IsProcessed);
    }

    public async Task<IActionResult> OnPostMarkProcessedAsync(int id)
    {
        var request = await _context.TrialRequests.FindAsync(id);
        if (request != null)
        {
            request.IsProcessed = true;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Заявка отмечена как обработанная";
        }
        return RedirectToPage(new { pending = true });
    }
}
