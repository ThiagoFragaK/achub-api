using Microsoft.AspNetCore.Mvc;
using achub_api.Application.DTOs;
using achub_api.Application.Services;

namespace achub_api.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalsController : ControllerBase
{
    private readonly IGoalService _goalService;

    public GoalsController(IGoalService goalService)
    {
        _goalService = goalService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GoalDto>>> GetAll()
    {
        var goals = await _goalService.GetAllAsync();
        return Ok(goals);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GoalDto>> GetById(Guid id)
    {
        var goal = await _goalService.GetByIdAsync(id);
        if (goal == null)
            return NotFound();

        return Ok(goal);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<GoalDto>>> GetByUserId(Guid userId)
    {
        var goals = await _goalService.GetByUserIdAsync(userId);
        return Ok(goals);
    }

    [HttpPost]
    public async Task<ActionResult<GoalDto>> Create([FromBody] CreateGoalDto createGoalDto)
    {
        var goal = await _goalService.CreateAsync(createGoalDto);
        return CreatedAtAction(nameof(GetById), new { id = goal.Id }, goal);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GoalDto>> Update(Guid id, [FromBody] UpdateGoalDto updateGoalDto)
    {
        var goal = await _goalService.UpdateAsync(id, updateGoalDto);
        if (goal == null)
            return NotFound();

        return Ok(goal);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _goalService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

