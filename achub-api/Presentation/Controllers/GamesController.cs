using Microsoft.AspNetCore.Mvc;
using achub_api.Application.DTOs;
using achub_api.Application.Services;

namespace achub_api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameService _gameService;

    public GamesController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameDto>>> GetAll()
    {
        var games = await _gameService.GetAllAsync();
        return Ok(games);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GameDto>> GetById(Guid id)
    {
        var game = await _gameService.GetByIdAsync(id);
        if (game == null)
            return NotFound();

        return Ok(game);
    }

    [HttpPost]
    public async Task<ActionResult<GameDto>> Create([FromBody] CreateGameDto createGameDto)
    {
        var game = await _gameService.CreateAsync(createGameDto);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GameDto>> Update(Guid id, [FromBody] UpdateGameDto updateGameDto)
    {
        var game = await _gameService.UpdateAsync(id, updateGameDto);
        if (game == null)
            return NotFound();

        return Ok(game);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _gameService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

