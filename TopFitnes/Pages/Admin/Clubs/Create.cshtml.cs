using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Clubs;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClubInput Club { get; set; } = new();

    public class ClubInput
    {
        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адрес обязателен")]
        [Display(Name = "Адрес")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Станция метро")]
        public string? MetroStation { get; set; }

        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "URL изображения")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var club = new Club
        {
            Name = Club.Name,
            Address = Club.Address,
            MetroStation = Club.MetroStation,
            Phone = Club.Phone,
            Description = Club.Description,
            ImageUrl = Club.ImageUrl,
            IsActive = Club.IsActive
        };

        _context.Clubs.Add(club);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Клуб создан";
        return RedirectToPage("Index");
    }
}
