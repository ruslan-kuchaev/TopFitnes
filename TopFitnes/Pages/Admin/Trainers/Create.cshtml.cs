using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Data;
using TopFitnes.Models;

namespace TopFitnes.Pages.Admin.Trainers;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public TrainerInput Trainer { get; set; } = new();

    public SelectList Clubs { get; set; } = null!;

    public class TrainerInput
    {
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

    public async Task OnGetAsync()
    {
        var clubs = await _context.Clubs.Where(c => c.IsActive).ToListAsync();
        Clubs = new SelectList(clubs, "Id", "Name");
    }

    public async Task<IActionResult> OnPostAsync(IFormFile? ImageFile)
    {
        if (!ModelState.IsValid)
        {
            var clubs = await _context.Clubs.Where(c => c.IsActive).ToListAsync();
            Clubs = new SelectList(clubs, "Id", "Name");
            return Page();
        }

        var trainer = new Trainer
        {
            FullName = Trainer.FullName,
            Specialization = Trainer.Specialization,
            Bio = Trainer.Bio,
            ClubId = Trainer.ClubId
        };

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

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Тренер создан";
        return RedirectToPage("Index");
    }
}
