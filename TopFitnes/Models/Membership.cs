namespace TopFitnes.Models;

public class Membership
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationDays { get; set; } = 30;
    public string? Description { get; set; }
    public bool HasGymAccess { get; set; }
    public bool HasPoolAccess { get; set; }
    public bool HasGroupClasses { get; set; }
    public bool HasPersonalTrainer { get; set; }
    public bool HasAllClubsAccess { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<UserMembership> UserMemberships { get; set; } = new List<UserMembership>();
}
