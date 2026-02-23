using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Memberships;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public MembershipInput Membership { get; set; } = new();

    public class MembershipInput
    {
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
        public int DurationDays { get; set; } = 30;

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
        public bool IsActive { get; set; } = true;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var membership = new Membership
        {
            Name = Membership.Name,
            Price = Membership.Price,
            DurationDays = Membership.DurationDays,
            Description = Membership.Description,
            HasGymAccess = Membership.HasGymAccess,
            HasPoolAccess = Membership.HasPoolAccess,
            HasGroupClasses = Membership.HasGroupClasses,
            HasPersonalTrainer = Membership.HasPersonalTrainer,
            HasAllClubsAccess = Membership.HasAllClubsAccess,
            IsActive = Membership.IsActive
        };

        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Абонемент создан";
        return RedirectToPage("Index");
    }
}
