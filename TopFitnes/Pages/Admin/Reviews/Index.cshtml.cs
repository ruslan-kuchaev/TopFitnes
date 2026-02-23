using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Reviews;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Review> Reviews { get; set; } = new();
    public bool ShowPending { get; set; } = true;
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }

    public async Task OnGetAsync(bool pending = true)
    {
        ShowPending = pending;
        
        Reviews = await _context.Reviews
            .Where(r => r.IsApproved == !pending)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        PendingCount = await _context.Reviews.CountAsync(r => !r.IsApproved);
        ApprovedCount = await _context.Reviews.CountAsync(r => r.IsApproved);
    }

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            review.IsApproved = true;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Отзыв одобрен и опубликован";
        }
        return RedirectToPage(new { pending = true });
    }

    public async Task<IActionResult> OnPostUnapproveAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            review.IsApproved = false;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Отзыв снят с публикации";
        }
        return RedirectToPage(new { pending = false });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Отзыв удален";
        }
        return RedirectToPage();
    }
}
