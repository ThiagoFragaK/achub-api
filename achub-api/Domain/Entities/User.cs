namespace achub_api.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string? SteamId { get; set; }
    public string Password { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<UsersGames> UsersGames { get; set; } = new List<UsersGames>();
    public virtual ICollection<UserAchievements> UserAchievements { get; set; } = new List<UserAchievements>();
    public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
}

