namespace achub_api.Domain.Entities;

public class Achievement : BaseEntity
{
    public Guid GameId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrlLock { get; set; }
    public string? ImageUrlUnlock { get; set; }
    public decimal? GlobalPercentage { get; set; }
    
    // Navigation properties
    public virtual Game Game { get; set; } = null!;
    public virtual ICollection<UserAchievements> UserAchievements { get; set; } = new List<UserAchievements>();
    public virtual ICollection<GoalAchievement> GoalAchievements { get; set; } = new List<GoalAchievement>();
}

