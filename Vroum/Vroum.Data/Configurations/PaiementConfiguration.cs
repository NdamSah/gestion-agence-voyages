using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class PaiementConfiguration : IEntityTypeConfiguration<Paiement>
{
    public void Configure(EntityTypeBuilder<Paiement> builder)
    {
        builder.ToTable("Paiements");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Reference).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Montant).HasPrecision(12, 2);
        builder.Property(p => p.Mode).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.Statut).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.ReferenceTransaction).HasMaxLength(100);
        builder.Property(p => p.Commentaire).HasMaxLength(500);

        builder.HasIndex(p => p.Reference).IsUnique();
        builder.HasIndex(p => p.DatePaiement);

        builder.HasOne(p => p.Facture)
            .WithMany(f => f.Paiements)
            .HasForeignKey(p => p.FactureId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
