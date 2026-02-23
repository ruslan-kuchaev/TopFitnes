using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<IndexModel> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    public List<Membership> Memberships { get; set; } = new();
    public List<Review> ApprovedReviews { get; set; } = new();

    [BindProperty]
    [Required(ErrorMessage = "Имя обязательно")]
    public string ReviewName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string ReviewEmail { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Сообщение обязательно")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Отзыв должен быть от 10 до 1000 символов")]
    public string ReviewMessage { get; set; } = string.Empty;

    [BindProperty]
    [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
    public int Rating { get; set; } = 5;

    public async Task OnGetAsync()
    {
        var memberships = await _context.Memberships
            .Where(m => m.IsActive)
            .ToListAsync();
        
        // Сортируем на клиенте, чтобы избежать проблем с SQLite
        Memberships = memberships.OrderBy(m => m.Price).ToList();

        // Загружаем одобренные отзывы
        ApprovedReviews = await _context.Reviews
            .Where(r => r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .Take(6)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostPurchaseAsync(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        var membership = await _context.Memberships.FindAsync(id);
        if (membership == null)
        {
            return NotFound();
        }

        var userMembership = new UserMembership
        {
            UserId = user.Id,
            MembershipId = membership.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(membership.DurationDays)
        };

        _context.UserMemberships.Add(userMembership);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Абонемент {membership.Name} успешно приобретен!";
        return RedirectToPage("/Account/MyMemberships");
    }

    public async Task<IActionResult> OnPostSubmitReviewAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var review = new Review
        {
            Name = ReviewName,
            Email = ReviewEmail,
            Message = ReviewMessage,
            Rating = Rating,
            IsApproved = false // Требует одобрения администратором
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Спасибо за ваш отзыв! Он будет опубликован после модерации.";
        return RedirectToPage();
    }
}