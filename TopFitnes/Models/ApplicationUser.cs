using Microsoft.AspNetCore.Identity;

namespace TopFitnes.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    
    public ICollection<UserMembership> UserMemberships { get; set; } = new List<UserMembership>();
}
