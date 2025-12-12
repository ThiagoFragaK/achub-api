using achub_api.Application.DTOs;

namespace achub_api.Application.Services;

public interface IAchievementService
{
    Task<AchievementDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<AchievementDto>> GetAllAsync();
    Task<IEnumerable<AchievementDto>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<AchievementDto>> GetByGameIdAsync(Guid gameId);
    Task<AchievementDto> CreateAsync(CreateAchievementDto createAchievementDto);
    Task<AchievementDto?> UpdateAsync(Guid id, UpdateAchievementDto updateAchievementDto);
    Task<bool> DeleteAsync(Guid id);
}

