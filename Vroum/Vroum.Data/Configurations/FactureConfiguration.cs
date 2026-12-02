using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class FactureConfiguration : IEntityTypeConfiguration<Facture>
{
    public void Configure(EntityTypeBuilder<Facture> builder)
    {
        builder.ToTable("Factures");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Numero).IsRequired().HasMaxLength(30);
        builder.Property(f => f.MontantHt).HasPrecision(12, 2);
        builder.Property(f => f.TauxTva).HasPrecision(5, 2);
        builder.Property(f => f.MontantTotal).HasPrecision(12, 2);
        builder.Property(f => f.Statut).HasConversion<string>().HasMaxLength(25).IsRequired();

        builder.HasIndex(f => f.Numero).IsUnique();
        builder.HasIndex(f => f.DateEmission);
    }
}
