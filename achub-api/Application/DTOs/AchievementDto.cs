namespace achub_api.Application.DTOs;

public class AchievementDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Points { get; set; }
    public string? IconUrl { get; set; }
    public bool IsUnlocked { get; set; }
    public DateTime? UnlockedAt { get; set; }
    public Guid? UserId { get; set; }
    public Guid? GameId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAchievementDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Points { get; set; }
    public string? IconUrl { get; set; }
    public Guid? UserId { get; set; }
    public Guid? GameId { get; set; }
}

public class UpdateAchievementDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? Points { get; set; }
    public string? IconUrl { get; set; }
    public bool? IsUnlocked { get; set; }
    public Guid? UserId { get; set; }
    public Guid? GameId { get; set; }
}

