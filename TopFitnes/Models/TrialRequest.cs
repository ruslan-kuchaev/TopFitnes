namespace TopFitnes.Models;

public class TrialRequest
{
    public int Id { get; set; }
    public int? ClubId { get; set; }
    public Club? Club { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsProcessed { get; set; } = false;
}
