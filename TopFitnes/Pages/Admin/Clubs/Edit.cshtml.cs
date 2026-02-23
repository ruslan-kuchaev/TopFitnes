using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TopFitnes.Data;

namespace TopFitnes.Pages.Admin.Clubs;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ClubInput Club { get; set; } = new();

    public class ClubInput
    {
        public int Id { get; set; }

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
        public bool IsActive { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club == null)
        {
            return NotFound();
        }

        Club = new ClubInput
        {
            Id = club.Id,
            Name = club.Name,
            Address = club.Address,
            MetroStation = club.MetroStation,
            Phone = club.Phone,
            Description = club.Description,
            ImageUrl = club.ImageUrl,
            IsActive = club.IsActive
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var club = await _context.Clubs.FindAsync(Club.Id);
        if (club == null)
        {
            return NotFound();
        }

        club.Name = Club.Name;
        club.Address = Club.Address;
        club.MetroStation = Club.MetroStation;
        club.Phone = Club.Phone;
        club.Description = Club.Description;
        club.ImageUrl = Club.ImageUrl;
        club.IsActive = Club.IsActive;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Клуб обновлен";
        return RedirectToPage("Index");
    }
}
