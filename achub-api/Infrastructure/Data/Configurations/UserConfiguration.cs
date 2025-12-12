using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(e => e.Password)
            .IsRequired();
        
        builder.Property(e => e.SteamId)
            .HasMaxLength(100);
        
        builder.HasIndex(e => e.Email)
            .IsUnique();
        
        builder.HasIndex(e => e.SteamId)
            .IsUnique()
            .HasFilter("\"SteamId\" IS NOT NULL");
        
        // Navigation properties
        builder.HasMany(e => e.UsersGames)
            .WithOne(ug => ug.User)
            .HasForeignKey(ug => ug.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.UserAchievements)
            .WithOne(ua => ua.User)
            .HasForeignKey(ua => ua.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.Goals)
            .WithOne(g => g.User)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

