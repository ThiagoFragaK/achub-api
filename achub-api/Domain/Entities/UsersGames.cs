namespace achub_api.Domain.Entities;

public class UsersGames : BaseEntity
{
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public decimal AchievementsPercentage { get; set; }
    public int? PlayTime { get; set; }
    
    // Navigation properties
    public virtual Game Game { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}

