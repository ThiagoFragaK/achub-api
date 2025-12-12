using Microsoft.AspNetCore.Mvc;
using achub_api.Application.DTOs;
using achub_api.Application.Services;

namespace achub_api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AchievementsController : ControllerBase
{
    private readonly IAchievementService _achievementService;

    public AchievementsController(IAchievementService achievementService)
    {
        _achievementService = achievementService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AchievementDto>>> GetAll()
    {
        var achievements = await _achievementService.GetAllAsync();
        return Ok(achievements);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AchievementDto>> GetById(Guid id)
    {
        var achievement = await _achievementService.GetByIdAsync(id);
        if (achievement == null)
            return NotFound();

        return Ok(achievement);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<AchievementDto>>> GetByUserId(Guid userId)
    {
        var achievements = await _achievementService.GetByUserIdAsync(userId);
        return Ok(achievements);
    }

    [HttpGet("game/{gameId}")]
    public async Task<ActionResult<IEnumerable<AchievementDto>>> GetByGameId(Guid gameId)
    {
        var achievements = await _achievementService.GetByGameIdAsync(gameId);
        return Ok(achievements);
    }

    [HttpPost]
    public async Task<ActionResult<AchievementDto>> Create([FromBody] CreateAchievementDto createAchievementDto)
    {
        var achievement = await _achievementService.CreateAsync(createAchievementDto);
        return CreatedAtAction(nameof(GetById), new { id = achievement.Id }, achievement);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AchievementDto>> Update(Guid id, [FromBody] UpdateAchievementDto updateAchievementDto)
    {
        var achievement = await _achievementService.UpdateAsync(id, updateAchievementDto);
        if (achievement == null)
            return NotFound();

        return Ok(achievement);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _achievementService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

