using achub_api.Domain.Entities;

namespace achub_api.Domain.Interfaces;

public interface IAchievementRepository
{
    Task<Achievement?> GetByIdAsync(Guid id);
    Task<IEnumerable<Achievement>> GetAllAsync();
    Task<IEnumerable<Achievement>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Achievement>> GetByGameIdAsync(Guid gameId);
    Task<Achievement> CreateAsync(Achievement achievement);
    Task<Achievement> UpdateAsync(Achievement achievement);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}

