using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице Developers.
/// </summary>
public sealed class DeveloperConfiguration :
    IEntityTypeConfiguration<Developer>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Developer> builder)
    {
        builder.ToTable("Developers", "dbo");

        builder.HasKey(entity => entity.DeveloperId);

        builder.Property(entity => entity.DeveloperId)
            .UseIdentityColumn();

        builder.Property(entity => entity.Name)
            .HasMaxLength(100)
            .IsUnicode()
            .IsRequired();

        builder.Property(entity => entity.Country)
            .HasMaxLength(60)
            .IsUnicode();
    }
}
