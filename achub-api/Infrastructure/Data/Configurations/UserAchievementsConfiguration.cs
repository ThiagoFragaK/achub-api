using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class UserAchievementsConfiguration : IEntityTypeConfiguration<UserAchievements>
{
    public void Configure(EntityTypeBuilder<UserAchievements> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.AchievementId)
            .IsRequired();
        
        builder.Property(e => e.UserId)
            .IsRequired();
        
        builder.Property(e => e.GameId)
            .IsRequired();
        
        // Navigation properties
        builder.HasOne(e => e.User)
            .WithMany(u => u.UserAchievements)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(e => e.Achievement)
            .WithMany(a => a.UserAchievements)
            .HasForeignKey(e => e.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(e => e.Game)
            .WithMany()
            .HasForeignKey(e => e.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Unique constraint: A user can only have one record per achievement
        builder.HasIndex(e => new { e.UserId, e.AchievementId })
            .IsUnique();
    }
}

