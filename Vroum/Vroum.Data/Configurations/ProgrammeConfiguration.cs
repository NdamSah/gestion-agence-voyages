using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class ProgrammeConfiguration : IEntityTypeConfiguration<Programme>
{
    public void Configure(EntityTypeBuilder<Programme> builder)
    {
        builder.ToTable("Programmes");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Code).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Titre).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.DestinationDepart).HasMaxLength(100);
        builder.Property(p => p.DestinationArrivee).HasMaxLength(100);
        builder.Property(p => p.PrixParPersonne).HasPrecision(12, 2);
        builder.Property(p => p.Statut).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(p => p.Code).IsUnique();

        builder.HasMany(p => p.Transports)
            .WithOne(t => t.Programme)
            .HasForeignKey(t => t.ProgrammeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Places)
            .WithOne(pl => pl.Programme)
            .HasForeignKey(pl => pl.ProgrammeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Reservations)
            .WithOne(r => r.Programme)
            .HasForeignKey(r => r.ProgrammeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
