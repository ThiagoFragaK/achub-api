using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.GameId)
            .IsRequired();
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(e => e.Description)
            .HasMaxLength(1000);
        
        builder.Property(e => e.ImageUrlLock)
            .HasMaxLength(500);
        
        builder.Property(e => e.ImageUrlUnlock)
            .HasMaxLength(500);
        
        builder.Property(e => e.GlobalPercentage)
            .HasPrecision(5, 2);
        
        // Navigation properties
        builder.HasOne(e => e.Game)
            .WithMany(g => g.Achievements)
            .HasForeignKey(e => e.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.UserAchievements)
            .WithOne(ua => ua.Achievement)
            .HasForeignKey(ua => ua.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.GoalAchievements)
            .WithOne(ga => ga.Achievement)
            .HasForeignKey(ga => ga.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

