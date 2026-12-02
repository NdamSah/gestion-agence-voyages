using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> builder)
    {
        builder.ToTable("Utilisateurs");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nom).IsRequired().HasMaxLength(80);
        builder.Property(u => u.Prenom).IsRequired().HasMaxLength(80);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(160);
        builder.Property(u => u.Telephone).HasMaxLength(30);
        builder.Property(u => u.MotDePasseHash).IsRequired().HasMaxLength(200);
        builder.Property(u => u.Sel).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(u => u.EstActif).HasDefaultValue(true);
        builder.Property(u => u.DateCreation).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasOne(u => u.Client)
            .WithOne(c => c.Utilisateur)
            .HasForeignKey<Client>(c => c.UtilisateurId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.PaiementsEnregistres)
            .WithOne(p => p.Utilisateur)
            .HasForeignKey(p => p.UtilisateurId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
