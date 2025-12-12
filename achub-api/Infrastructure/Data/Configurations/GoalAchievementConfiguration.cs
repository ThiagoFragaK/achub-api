using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class GoalAchievementConfiguration : IEntityTypeConfiguration<GoalAchievement>
{
    public void Configure(EntityTypeBuilder<GoalAchievement> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.AchievementId)
            .IsRequired();
        
        builder.Property(e => e.GoalId)
            .IsRequired();
        
        builder.Property(e => e.Status)
            .IsRequired()
            .HasDefaultValue(GoalAchievementStatus.Pending);
        
        // Navigation properties
        builder.HasOne(e => e.Goal)
            .WithMany(g => g.GoalAchievements)
            .HasForeignKey(e => e.GoalId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(e => e.Achievement)
            .WithMany(a => a.GoalAchievements)
            .HasForeignKey(e => e.AchievementId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Unique constraint: An achievement can only be linked once per goal
        builder.HasIndex(e => new { e.GoalId, e.AchievementId })
            .IsUnique();
    }
}

