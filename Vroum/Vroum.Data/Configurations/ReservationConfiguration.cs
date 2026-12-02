using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Reference).IsRequired().HasMaxLength(30);
        builder.Property(r => r.MontantTotal).HasPrecision(12, 2);
        builder.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(r => r.Reference).IsUnique();
        builder.HasIndex(r => r.DateReservation);

        builder.HasMany(r => r.Places)
            .WithOne(p => p.Reservation)
            .HasForeignKey(p => p.ReservationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.Paiements)
            .WithOne(p => p.Reservation)
            .HasForeignKey(p => p.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Factures)
            .WithOne(f => f.Reservation)
            .HasForeignKey(f => f.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Documents)
            .WithOne(d => d.Reservation)
            .HasForeignKey(d => d.ReservationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
