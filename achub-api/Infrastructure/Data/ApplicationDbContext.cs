using Microsoft.EntityFrameworkCore;
using achub_api.Domain.Entities;
using achub_api.Infrastructure.Data.Configurations;

namespace achub_api.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<Goal> Goals { get; set; }
    public DbSet<UserAchievements> UserAchievements { get; set; }
    public DbSet<UsersGames> UsersGames { get; set; }
    public DbSet<GoalAchievement> GoalAchievements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

