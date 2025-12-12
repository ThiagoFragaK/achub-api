namespace achub_api.Application.DTOs;

public class GoalDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid GameId { get; set; }
    public decimal PercentageGoal { get; set; }
    public int AchievementsMissing { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateGoalDto
{
    public Guid UserId { get; set; }
    public Guid? GameId { get; set; }
    public decimal PercentageGoal { get; set; }
    public int AchievementsMissing { get; set; } = 0;
}

public class UpdateGoalDto
{
    public Guid? GameId { get; set; }
    public decimal? PercentageGoal { get; set; }
    public int? AchievementsMissing { get; set; }
}

