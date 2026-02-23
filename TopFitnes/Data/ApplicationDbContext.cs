using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TopFitnes.Models;

namespace TopFitnes.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Club> Clubs { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<UserMembership> UserMemberships { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<TrialRequest> TrialRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Membership>()
            .Property(m => m.Price)
            .HasPrecision(18, 2);

        // Удаляем старые данные и добавляем новые
        builder.Entity<Membership>().HasData(
            new Membership
            {
                Id = 1,
                Name = "Light",
                Price = 1700,
                DurationDays = 30,
                Description = "Идеальный старт для новичков",
                HasGymAccess = true,
                HasPoolAccess = false,
                HasGroupClasses = false,
                HasPersonalTrainer = true,
                HasAllClubsAccess = false
            },
            new Membership
            {
                Id = 2,
                Name = "Infinity",
                Price = 2800,
                DurationDays = 30,
                Description = "Максимум возможностей без ограничений",
                HasGymAccess = true,
                HasPoolAccess = true,
                HasGroupClasses = true,
                HasPersonalTrainer = true,
                HasAllClubsAccess = true
            },
            new Membership
            {
                Id = 3,
                Name = "Smart",
                Price = 2400,
                DurationDays = 30,
                Description = "Оптимальный баланс цены и возможностей",
                HasGymAccess = true,
                HasPoolAccess = false,
                HasGroupClasses = true,
                HasPersonalTrainer = true,
                HasAllClubsAccess = false
            }
        );
    }
}
