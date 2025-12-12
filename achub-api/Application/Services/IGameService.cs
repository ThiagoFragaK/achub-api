using achub_api.Application.DTOs;

namespace achub_api.Application.Services;

public interface IGameService
{
    Task<GameDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<GameDto>> GetAllAsync();
    Task<GameDto> CreateAsync(CreateGameDto createGameDto);
    Task<GameDto?> UpdateAsync(Guid id, UpdateGameDto updateGameDto);
    Task<bool> DeleteAsync(Guid id);
}

