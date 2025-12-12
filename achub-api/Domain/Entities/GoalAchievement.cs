namespace achub_api.Domain.Entities;

public class GoalAchievement : BaseEntity
{
    public Guid AchievementId { get; set; }
    public Guid GoalId { get; set; }
    public GoalAchievementStatus Status { get; set; } = GoalAchievementStatus.Pending;
    
    // Navigation properties
    public virtual Achievement Achievement { get; set; } = null!;
    public virtual Goal Goal { get; set; } = null!;
}

public enum GoalAchievementStatus
{
    Pending = 0,
    Completed = 1
}

