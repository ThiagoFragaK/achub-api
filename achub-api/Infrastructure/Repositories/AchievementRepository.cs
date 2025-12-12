using Microsoft.EntityFrameworkCore;
using achub_api.Domain.Entities;
using achub_api.Domain.Interfaces;
using achub_api.Infrastructure.Data;

namespace achub_api.Infrastructure.Repositories;

public class AchievementRepository : IAchievementRepository
{
    private readonly ApplicationDbContext _context;

    public AchievementRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Achievement?> GetByIdAsync(Guid id)
    {
        return await _context.Achievements.FindAsync(id);
    }

    public async Task<IEnumerable<Achievement>> GetAllAsync()
    {
        return await _context.Achievements.ToListAsync();
    }

    public async Task<IEnumerable<Achievement>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Achievements
            .Where(a => a.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Achievement>> GetByGameIdAsync(Guid gameId)
    {
        return await _context.Achievements
            .Where(a => a.GameId == gameId)
            .ToListAsync();
    }

    public async Task<Achievement> CreateAsync(Achievement achievement)
    {
        _context.Achievements.Add(achievement);
        await _context.SaveChangesAsync();
        return achievement;
    }

    public async Task<Achievement> UpdateAsync(Achievement achievement)
    {
        _context.Achievements.Update(achievement);
        await _context.SaveChangesAsync();
        return achievement;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var achievement = await _context.Achievements.FindAsync(id);
        if (achievement == null) return false;

        _context.Achievements.Remove(achievement);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Achievements.AnyAsync(a => a.Id == id);
    }
}

