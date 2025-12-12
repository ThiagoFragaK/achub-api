using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using achub_api.Domain.Entities;

namespace achub_api.Infrastructure.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(e => e.ImageUrl)
            .HasMaxLength(500);
        
        builder.Property(e => e.GameSteamId)
            .HasMaxLength(100);
        
        builder.HasIndex(e => e.GameSteamId);
        
        // Navigation properties
        builder.HasMany(e => e.Achievements)
            .WithOne(a => a.Game)
            .HasForeignKey(a => a.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.UsersGames)
            .WithOne(ug => ug.Game)
            .HasForeignKey(ug => ug.GameId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(e => e.Goals)
            .WithOne(g => g.Game)
            .HasForeignKey(g => g.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

