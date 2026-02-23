using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TopFitnes.Data;

namespace TopFitnes.Pages.Admin.Memberships;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public MembershipInput Membership { get; set; } = new();

    public class MembershipInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Цена обязательна")]
        [Display(Name = "Цена")]
        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Длительность обязательна")]
        [Display(Name = "Длительность (дней)")]
        [Range(1, 365)]
        public int DurationDays { get; set; }

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "Доступ в тренажерный зал")]
        public bool HasGymAccess { get; set; }

        [Display(Name = "Доступ в бассейн")]
        public bool HasPoolAccess { get; set; }

        [Display(Name = "Групповые занятия")]
        public bool HasGroupClasses { get; set; }

        [Display(Name = "Персональный тренер")]
        public bool HasPersonalTrainer { get; set; }

        [Display(Name = "Доступ ко всем клубам")]
        public bool HasAllClubsAccess { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var membership = await _context.Memberships.FindAsync(id);
        if (membership == null)
        {
            return NotFound();
        }

        Membership = new MembershipInput
        {
            Id = membership.Id,
            Name = membership.Name,
            Price = membership.Price,
            DurationDays = membership.DurationDays,
            Description = membership.Description,
            HasGymAccess = membership.HasGymAccess,
            HasPoolAccess = membership.HasPoolAccess,
            HasGroupClasses = membership.HasGroupClasses,
            HasPersonalTrainer = membership.HasPersonalTrainer,
            HasAllClubsAccess = membership.HasAllClubsAccess,
            IsActive = membership.IsActive
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var membership = await _context.Memberships.FindAsync(Membership.Id);
        if (membership == null)
        {
            return NotFound();
        }

        membership.Name = Membership.Name;
        membership.Price = Membership.Price;
        membership.DurationDays = Membership.DurationDays;
        membership.Description = Membership.Description;
        membership.HasGymAccess = Membership.HasGymAccess;
        membership.HasPoolAccess = Membership.HasPoolAccess;
        membership.HasGroupClasses = Membership.HasGroupClasses;
        membership.HasPersonalTrainer = Membership.HasPersonalTrainer;
        membership.HasAllClubsAccess = Membership.HasAllClubsAccess;
        membership.IsActive = Membership.IsActive;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Абонемент обновлен";
        return RedirectToPage("Index");
    }
}
