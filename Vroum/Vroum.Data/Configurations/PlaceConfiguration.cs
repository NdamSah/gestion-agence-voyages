using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.ToTable("Places");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Numero).IsRequired().HasMaxLength(10);
        builder.Property(p => p.EstDisponible).HasDefaultValue(true);

        builder.HasIndex(p => new { p.ProgrammeId, p.Numero }).IsUnique();
    }
}
