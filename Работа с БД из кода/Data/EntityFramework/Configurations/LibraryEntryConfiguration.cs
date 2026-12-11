using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице LibraryEntries.
/// </summary>
public sealed class LibraryEntryConfiguration :
    IEntityTypeConfiguration<LibraryEntry>
{
    /// <inheritdoc />
    public void Configure(
        EntityTypeBuilder<LibraryEntry> builder)
    {
        builder.ToTable("LibraryEntries", "dbo", table =>
        {
            table.HasCheckConstraint(
                "CK_LibraryEntries_PurchasePrice",
                "[PurchasePrice] >= 0");
            table.HasCheckConstraint(
                "CK_LibraryEntries_PlayTimeHours",
                "[PlayTimeHours] >= 0");
        });

        builder.HasKey(entity => new
        {
            entity.PlayerId,
            entity.GameId
        });

        builder.Property(entity => entity.PlayerId)
            .ValueGeneratedNever();

        builder.Property(entity => entity.GameId)
            .ValueGeneratedNever();

        builder.Property(entity => entity.PurchasedAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(entity => entity.PurchasePrice)
            .HasPrecision(10, 2);

        builder.Property(entity => entity.PlayTimeHours)
            .HasPrecision(10, 2)
            .HasDefaultValue(0m);

        builder.Property(entity => entity.IsCompleted)
            .HasDefaultValue(false);

        builder.HasOne<Player>()
            .WithMany()
            .HasForeignKey(entity => entity.PlayerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Game>()
            .WithMany()
            .HasForeignKey(entity => entity.GameId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
