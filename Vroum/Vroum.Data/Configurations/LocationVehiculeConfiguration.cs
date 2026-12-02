using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class LocationVehiculeConfiguration : IEntityTypeConfiguration<LocationVehicule>
{
    public void Configure(EntityTypeBuilder<LocationVehicule> builder)
    {
        builder.ToTable("Locations");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.MontantTotal).HasPrecision(12, 2);
        builder.Property(l => l.Statut).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasOne(l => l.Client)
            .WithMany(c => c.Locations)
            .HasForeignKey(l => l.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
