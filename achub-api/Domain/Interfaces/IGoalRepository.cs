using achub_api.Domain.Entities;

namespace achub_api.Domain.Interfaces;

public interface IGoalRepository
{
    Task<Goal?> GetByIdAsync(Guid id);
    Task<IEnumerable<Goal>> GetAllAsync();
    Task<IEnumerable<Goal>> GetByUserIdAsync(Guid userId);
    Task<Goal> CreateAsync(Goal goal);
    Task<Goal> UpdateAsync(Goal goal);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}

