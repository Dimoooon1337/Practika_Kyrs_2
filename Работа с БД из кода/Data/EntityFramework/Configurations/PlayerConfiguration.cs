using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице Players.
/// </summary>
public sealed class PlayerConfiguration :
    IEntityTypeConfiguration<Player>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("Players", "dbo", table =>
            table.HasCheckConstraint(
                "CK_Players_Username",
                "LEN(LTRIM(RTRIM([Username]))) >= 3"));

        builder.HasKey(entity => entity.PlayerId);

        builder.Property(entity => entity.PlayerId)
            .HasDefaultValueSql("NEWID()");

        builder.Property(entity => entity.Username)
            .HasMaxLength(40)
            .IsUnicode()
            .IsRequired()
            .UseCollation("Latin1_General_100_CI_AS");

        builder.Property(entity => entity.RegisteredAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(entity => entity.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(entity => entity.Username)
            .IsUnique()
            .HasDatabaseName("UX_Players_Username");
    }
}
