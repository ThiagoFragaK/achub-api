using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.GameId)
            .IsRequired();
        
        builder.Property(e => e.UserId)
            .IsRequired();
        
        builder.Property(e => e.PercentageGoal)
            .IsRequired()
            .HasPrecision(5, 2);
        
        builder.Property(e => e.AchievementsMissing)
            .IsRequired()
            .HasDefaultValue(0);
        
        // Navigation properties
        builder.HasOne(e => e.Game)
            .WithMany(g => g.Goals)
            .HasForeignKey(e => e.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(e => e.User)
            .WithMany(u => u.Goals)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.GoalAchievements)
            .WithOne(ga => ga.Goal)
            .HasForeignKey(ga => ga.GoalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

