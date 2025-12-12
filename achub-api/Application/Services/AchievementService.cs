using achub_api.Application.DTOs;
using achub_api.Domain.Entities;
using achub_api.Domain.Interfaces;

namespace achub_api.Application.Services;

public class AchievementService : IAchievementService
{
    private readonly IAchievementRepository _achievementRepository;

    public AchievementService(IAchievementRepository achievementRepository)
    {
        _achievementRepository = achievementRepository;
    }

    public async Task<AchievementDto?> GetByIdAsync(Guid id)
    {
        var achievement = await _achievementRepository.GetByIdAsync(id);
        return achievement == null ? null : MapToDto(achievement);
    }

    public async Task<IEnumerable<AchievementDto>> GetAllAsync()
    {
        var achievements = await _achievementRepository.GetAllAsync();
        return achievements.Select(MapToDto);
    }

    public async Task<IEnumerable<AchievementDto>> GetByUserIdAsync(Guid userId)
    {
        var achievements = await _achievementRepository.GetByUserIdAsync(userId);
        return achievements.Select(MapToDto);
    }

    public async Task<IEnumerable<AchievementDto>> GetByGameIdAsync(Guid gameId)
    {
        var achievements = await _achievementRepository.GetByGameIdAsync(gameId);
        return achievements.Select(MapToDto);
    }

    public async Task<AchievementDto> CreateAsync(CreateAchievementDto createAchievementDto)
    {
        var achievement = new Achievement
        {
            Title = createAchievementDto.Title,
            Description = createAchievementDto.Description,
            Points = createAchievementDto.Points,
            IconUrl = createAchievementDto.IconUrl,
            UserId = createAchievementDto.UserId,
            GameId = createAchievementDto.GameId
        };

        var createdAchievement = await _achievementRepository.CreateAsync(achievement);
        return MapToDto(createdAchievement);
    }

    public async Task<AchievementDto?> UpdateAsync(Guid id, UpdateAchievementDto updateAchievementDto)
    {
        var achievement = await _achievementRepository.GetByIdAsync(id);
        if (achievement == null) return null;

        if (!string.IsNullOrEmpty(updateAchievementDto.Title))
            achievement.Title = updateAchievementDto.Title;
        if (updateAchievementDto.Description != null)
            achievement.Description = updateAchievementDto.Description;
        if (updateAchievementDto.Points.HasValue)
            achievement.Points = updateAchievementDto.Points.Value;
        if (updateAchievementDto.IconUrl != null)
            achievement.IconUrl = updateAchievementDto.IconUrl;
        if (updateAchievementDto.IsUnlocked.HasValue)
        {
            achievement.IsUnlocked = updateAchievementDto.IsUnlocked.Value;
            if (updateAchievementDto.IsUnlocked.Value && !achievement.UnlockedAt.HasValue)
                achievement.UnlockedAt = DateTime.UtcNow;
        }
        if (updateAchievementDto.UserId.HasValue)
            achievement.UserId = updateAchievementDto.UserId;
        if (updateAchievementDto.GameId.HasValue)
            achievement.GameId = updateAchievementDto.GameId;

        achievement.UpdatedAt = DateTime.UtcNow;

        var updatedAchievement = await _achievementRepository.UpdateAsync(achievement);
        return MapToDto(updatedAchievement);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _achievementRepository.DeleteAsync(id);
    }

    private static AchievementDto MapToDto(Achievement achievement)
    {
        return new AchievementDto
        {
            Id = achievement.Id,
            Title = achievement.Title,
            Description = achievement.Description,
            Points = achievement.Points,
            IconUrl = achievement.IconUrl,
            IsUnlocked = achievement.IsUnlocked,
            UnlockedAt = achievement.UnlockedAt,
            UserId = achievement.UserId,
            GameId = achievement.GameId,
            CreatedAt = achievement.CreatedAt
        };
    }
}

