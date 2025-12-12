namespace achub_api.Domain.Entities;

public class Goal : BaseEntity
{
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public decimal PercentageGoal { get; set; }
    public int AchievementsMissing { get; set; }
    
    // Navigation properties
    public virtual Game Game { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual ICollection<GoalAchievement> GoalAchievements { get; set; } = new List<GoalAchievement>();
}

