namespace TopFitnes.Models;

public class Club
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? MetroStation { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
}
