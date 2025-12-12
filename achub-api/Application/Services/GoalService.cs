using achub_api.Application.DTOs;
using achub_api.Domain.Entities;
using achub_api.Domain.Interfaces;

namespace achub_api.Application.Services;

public class GoalService : IGoalService
{
    private readonly IGoalRepository _goalRepository;

    public GoalService(IGoalRepository goalRepository)
    {
        _goalRepository = goalRepository;
    }

    public async Task<GoalDto?> GetByIdAsync(Guid id)
    {
        var goal = await _goalRepository.GetByIdAsync(id);
        return goal == null ? null : MapToDto(goal);
    }

    public async Task<IEnumerable<GoalDto>> GetAllAsync()
    {
        var goals = await _goalRepository.GetAllAsync();
        return goals.Select(MapToDto);
    }

    public async Task<IEnumerable<GoalDto>> GetByUserIdAsync(Guid userId)
    {
        var goals = await _goalRepository.GetByUserIdAsync(userId);
        return goals.Select(MapToDto);
    }

    public async Task<GoalDto> CreateAsync(CreateGoalDto createGoalDto)
    {
        var goal = new Goal
        {
            UserId = createGoalDto.UserId,
            GameId = createGoalDto.GameId ?? Guid.Empty,
            PercentageGoal = createGoalDto.PercentageGoal,
            AchievementsMissing = createGoalDto.AchievementsMissing
        };

        var createdGoal = await _goalRepository.CreateAsync(goal);
        return MapToDto(createdGoal);
    }

    public async Task<GoalDto?> UpdateAsync(Guid id, UpdateGoalDto updateGoalDto)
    {
        var goal = await _goalRepository.GetByIdAsync(id);
        if (goal == null) return null;

        if (updateGoalDto.GameId.HasValue)
            goal.GameId = updateGoalDto.GameId.Value;
        if (updateGoalDto.PercentageGoal.HasValue)
            goal.PercentageGoal = updateGoalDto.PercentageGoal.Value;
        if (updateGoalDto.AchievementsMissing.HasValue)
            goal.AchievementsMissing = updateGoalDto.AchievementsMissing.Value;

        goal.UpdatedAt = DateTime.UtcNow;

        var updatedGoal = await _goalRepository.UpdateAsync(goal);
        return MapToDto(updatedGoal);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _goalRepository.DeleteAsync(id);
    }

    private static GoalDto MapToDto(Goal goal)
    {
        return new GoalDto
        {
            Id = goal.Id,
            UserId = goal.UserId,
            GameId = goal.GameId,
            PercentageGoal = goal.PercentageGoal,
            AchievementsMissing = goal.AchievementsMissing,
            CreatedAt = goal.CreatedAt
        };
    }
}

