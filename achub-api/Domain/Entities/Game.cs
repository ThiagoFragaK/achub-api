namespace achub_api.Domain.Entities;

public class Game : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? GameSteamId { get; set; }
    
    // Navigation properties
    public virtual ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
    public virtual ICollection<UsersGames> UsersGames { get; set; } = new List<UsersGames>();
    public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
}

