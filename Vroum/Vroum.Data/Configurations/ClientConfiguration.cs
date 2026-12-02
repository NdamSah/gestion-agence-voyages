using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Reference).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Adresse).HasMaxLength(200);
        builder.Property(c => c.Ville).HasMaxLength(100);
        builder.Property(c => c.Pays).HasMaxLength(100);
        builder.Property(c => c.NumeroPiece).HasMaxLength(50);

        builder.HasIndex(c => c.Reference).IsUnique();
        builder.HasIndex(c => c.UtilisateurId).IsUnique();

        builder.HasMany(c => c.Reservations)
            .WithOne(r => r.Client)
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
