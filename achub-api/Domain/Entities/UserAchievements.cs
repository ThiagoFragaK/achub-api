namespace achub_api.Domain.Entities;

public class UserAchievements : BaseEntity
{
    public Guid AchievementId { get; set; }
    public Guid UserId { get; set; }
    public Guid GameId { get; set; }
    public DateTime? UnlockedAt { get; set; }
    
    // Navigation properties
    public virtual Achievement Achievement { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual Game Game { get; set; } = null!;
}

