using achub_api.Application.DTOs;

namespace achub_api.Application.Services;

public interface IGoalService
{
    Task<GoalDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<GoalDto>> GetAllAsync();
    Task<IEnumerable<GoalDto>> GetByUserIdAsync(Guid userId);
    Task<GoalDto> CreateAsync(CreateGoalDto createGoalDto);
    Task<GoalDto?> UpdateAsync(Guid id, UpdateGoalDto updateGoalDto);
    Task<bool> DeleteAsync(Guid id);
}

