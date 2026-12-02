using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class VehiculeConfiguration : IEntityTypeConfiguration<Vehicule>
{
    public void Configure(EntityTypeBuilder<Vehicule> builder)
    {
        builder.ToTable("Vehicules");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Immatriculation).IsRequired().HasMaxLength(20);
        builder.Property(v => v.Marque).HasMaxLength(60);
        builder.Property(v => v.Modele).HasMaxLength(60);
        builder.Property(v => v.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(v => v.TarifJour).HasPrecision(10, 2);
        builder.Property(v => v.EstDisponible).HasDefaultValue(true);

        builder.HasIndex(v => v.Immatriculation).IsUnique();

        builder.HasMany(v => v.Locations)
            .WithOne(l => l.Vehicule)
            .HasForeignKey(l => l.VehiculeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
