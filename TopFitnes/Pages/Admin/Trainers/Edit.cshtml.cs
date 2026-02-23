using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;

namespace TopFitnes.Pages.Admin.Trainers;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public TrainerInput Trainer { get; set; } = new();

    public SelectList Clubs { get; set; } = null!;
    public string? CurrentImageUrl { get; set; }

    public class TrainerInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "Полное имя")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Специализация обязательна")]
        [Display(Name = "Специализация")]
        public string Specialization { get; set; } = string.Empty;

        [Display(Name = "Биография")]
        public string? Bio { get; set; }

        [Display(Name = "Клуб")]
        public int? ClubId { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
        {
            return NotFound();
        }

        Trainer = new TrainerInput
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Specialization = trainer.Specialization,
            Bio = trainer.Bio,
            ClubId = trainer.ClubId
        };

        CurrentImageUrl = trainer.ImageUrl;

        var clubs = await _context.Clubs.Where(c => c.IsActive).ToListAsync();
        Clubs = new SelectList(clubs, "Id", "Name");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(IFormFile? ImageFile)
    {
        if (!ModelState.IsValid)
        {
            var clubs = await _context.Clubs.Where(c => c.IsActive).ToListAsync();
            Clubs = new SelectList(clubs, "Id", "Name");
            return Page();
        }

        var trainer = await _context.Trainers.FindAsync(Trainer.Id);
        if (trainer == null)
        {
            return NotFound();
        }

        trainer.FullName = Trainer.FullName;
        trainer.Specialization = Trainer.Specialization;
        trainer.Bio = Trainer.Bio;
        trainer.ClubId = Trainer.ClubId;

        // Handle image upload
        if (ImageFile != null && ImageFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "trainers");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(fileStream);
            }

            trainer.ImageUrl = "/uploads/trainers/" + uniqueFileName;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Тренер обновлен";
        return RedirectToPage("Index");
    }
}
