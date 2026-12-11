using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице GameGenres.
/// </summary>
public sealed class GameGenreConfiguration :
    IEntityTypeConfiguration<GameGenre>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<GameGenre> builder)
    {
        builder.ToTable("GameGenres", "dbo");

        builder.HasKey(entity => new
        {
            entity.GameId,
            entity.GenreId
        });

        builder.Property(entity => entity.GameId)
            .ValueGeneratedNever();

        builder.Property(entity => entity.GenreId)
            .ValueGeneratedNever();

        builder.HasOne<Game>()
            .WithMany()
            .HasForeignKey(entity => entity.GameId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Genre>()
            .WithMany()
            .HasForeignKey(entity => entity.GenreId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
