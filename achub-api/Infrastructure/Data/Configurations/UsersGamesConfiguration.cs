using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class UsersGamesConfiguration : IEntityTypeConfiguration<UsersGames>
{
    public void Configure(EntityTypeBuilder<UsersGames> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.GameId)
            .IsRequired();
        
        builder.Property(e => e.UserId)
            .IsRequired();
        
        builder.Property(e => e.AchievementsPercentage)
            .IsRequired()
            .HasPrecision(5, 2)
            .HasDefaultValue(0);
        
        builder.Property(e => e.PlayTime)
            .HasDefaultValue(0);
        
        // Navigation properties
        builder.HasOne(e => e.User)
            .WithMany(u => u.UsersGames)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(e => e.Game)
            .WithMany(g => g.UsersGames)
            .HasForeignKey(e => e.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Unique constraint: A user can only have one record per game
        builder.HasIndex(e => new { e.UserId, e.GameId })
            .IsUnique();
    }
}

