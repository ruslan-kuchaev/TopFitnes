using Microsoft.AspNetCore.Identity;
using TopFitnes.Models;

namespace TopFitnes.Data;

public static class SeedData
{
    public static async Task Initialize(ApplicationDbContext context, 
        UserManager<ApplicationUser> userManager, 
        RoleManager<IdentityRole> roleManager)
    {
        context.Database.EnsureCreated();

        // Create roles
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }
        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
        }

        // Create admin user
        if (await userManager.FindByEmailAsync("admin@topfitnes.ru") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@topfitnes.ru",
                Email = "admin@topfitnes.ru",
                FullName = "Администратор",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "admin123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed clubs
        if (!context.Clubs.Any())
        {
            context.Clubs.AddRange(
                new Club
                {
                    Name = "ТопФит Арбатская",
                    Address = "ул. Арбат, 15",
                    Phone = "+7 (495) 775-85-86",
                    Description = "Премиум клуб в центре Москвы",
                    MetroStation = "Арбатская",
                    ImageUrl = "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=800&h=600&fit=crop"
                },
                new Club
                {
                    Name = "ТопФит Нагорная",
                    Address = "ул. Нагорная, 25",
                    Phone = "+7 (495) 775-85-87",
                    Description = "Современный клуб на юге Москвы",
                    MetroStation = "Нагорная",
                    ImageUrl = "https://images.unsplash.com/photo-1571902943202-507ec2618e8f?w=800&h=600&fit=crop"
                },
                new Club
                {
                    Name = "ТопФит Нагатинская",
                    Address = "ул. Нагатинская, 10",
                    Phone = "+7 (495) 775-85-88",
                    Description = "Уютный клуб с бассейном",
                    MetroStation = "Нагатинская",
                    ImageUrl = "https://images.unsplash.com/photo-1540497077202-7c8a3999166f?w=800&h=600&fit=crop"
                }
            );
            await context.SaveChangesAsync();
        }

        // Seed trainers
        if (!context.Trainers.Any())
        {
            var club = context.Clubs.First();
            context.Trainers.AddRange(
                new Trainer
                {
                    FullName = "Иван Петров",
                    Specialization = "Силовые тренировки",
                    Bio = "Мастер спорта, опыт работы 10 лет",
                    ClubId = club.Id
                },
                new Trainer
                {
                    FullName = "Мария Сидорова",
                    Specialization = "Йога и пилатес",
                    Bio = "Сертифицированный инструктор йоги",
                    ClubId = club.Id
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
