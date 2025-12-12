using achub_api.Application.DTOs;
using achub_api.Domain.Entities;
using achub_api.Domain.Interfaces;

namespace achub_api.Application.Services;

public class GameService : IGameService
{
    private readonly IGameRepository _gameRepository;

    public GameService(IGameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }

    public async Task<GameDto?> GetByIdAsync(Guid id)
    {
        var game = await _gameRepository.GetByIdAsync(id);
        return game == null ? null : MapToDto(game);
    }

    public async Task<IEnumerable<GameDto>> GetAllAsync()
    {
        var games = await _gameRepository.GetAllAsync();
        return games.Select(MapToDto);
    }

    public async Task<GameDto> CreateAsync(CreateGameDto createGameDto)
    {
        var game = new Game
        {
            Name = createGameDto.Name,
            Description = createGameDto.Description,
            Publisher = createGameDto.Publisher,
            ReleaseDate = createGameDto.ReleaseDate,
            Genre = createGameDto.Genre
        };

        var createdGame = await _gameRepository.CreateAsync(game);
        return MapToDto(createdGame);
    }

    public async Task<GameDto?> UpdateAsync(Guid id, UpdateGameDto updateGameDto)
    {
        var game = await _gameRepository.GetByIdAsync(id);
        if (game == null) return null;

        if (!string.IsNullOrEmpty(updateGameDto.Name))
            game.Name = updateGameDto.Name;
        if (updateGameDto.Description != null)
            game.Description = updateGameDto.Description;
        if (updateGameDto.Publisher != null)
            game.Publisher = updateGameDto.Publisher;
        if (updateGameDto.ReleaseDate.HasValue)
            game.ReleaseDate = updateGameDto.ReleaseDate;
        if (updateGameDto.Genre != null)
            game.Genre = updateGameDto.Genre;

        game.UpdatedAt = DateTime.UtcNow;

        var updatedGame = await _gameRepository.UpdateAsync(game);
        return MapToDto(updatedGame);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _gameRepository.DeleteAsync(id);
    }

    private static GameDto MapToDto(Game game)
    {
        return new GameDto
        {
            Id = game.Id,
            Name = game.Name,
            Description = game.Description,
            Publisher = game.Publisher,
            ReleaseDate = game.ReleaseDate,
            Genre = game.Genre,
            CreatedAt = game.CreatedAt
        };
    }
}

