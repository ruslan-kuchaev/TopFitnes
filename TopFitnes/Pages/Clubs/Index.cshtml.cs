using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Clubs;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Club> Clubs { get; set; } = new();

    [BindProperty]
    public int? ClubId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Имя обязательно")]
    public string TrialName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Телефон обязателен")]
    [Phone(ErrorMessage = "Неверный формат телефона")]
    public string TrialPhone { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string TrialEmail { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        Clubs = await _context.Clubs.Where(c => c.IsActive).ToListAsync();
    }

    public async Task<IActionResult> OnPostSubmitTrialAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var trialRequest = new TrialRequest
        {
            ClubId = ClubId,
            Name = TrialName,
            Phone = TrialPhone,
            Email = TrialEmail
        };

        _context.TrialRequests.Add(trialRequest);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Спасибо! Мы свяжемся с вами в ближайшее время.";
        return RedirectToPage();
    }
}
