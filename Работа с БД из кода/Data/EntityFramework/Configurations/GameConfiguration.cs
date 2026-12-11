using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице Games.
/// </summary>
public sealed class GameConfiguration :
    IEntityTypeConfiguration<Game>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games", "dbo", table =>
            table.HasCheckConstraint(
                "CK_Games_Price", "[Price] >= 0"));

        builder.HasKey(entity => entity.GameId);

        builder.Property(entity => entity.GameId)
            .UseIdentityColumn();

        builder.Property(entity => entity.Title)
            .HasMaxLength(120)
            .IsUnicode()
            .IsRequired();

        builder.Property(entity => entity.Price)
            .HasPrecision(10, 2);

        builder.Property(entity => entity.ReleasedAt)
            .HasColumnType("datetime2(0)");

        builder.Property(entity => entity.IsAvailable)
            .HasDefaultValue(true);

        builder.HasOne<Developer>()
            .WithMany()
            .HasForeignKey(entity => entity.DeveloperId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
