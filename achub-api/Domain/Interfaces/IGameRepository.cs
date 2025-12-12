using achub_api.Domain.Entities;

namespace achub_api.Domain.Interfaces;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(Guid id);
    Task<IEnumerable<Game>> GetAllAsync();
    Task<Game> CreateAsync(Game game);
    Task<Game> UpdateAsync(Game game);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}

