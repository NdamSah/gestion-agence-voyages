using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class AgenceConfiguration : IEntityTypeConfiguration<Agence>
{
    public void Configure(EntityTypeBuilder<Agence> builder)
    {
        builder.ToTable("Agences");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Nom).IsRequired().HasMaxLength(120);
        builder.Property(a => a.Ville).HasMaxLength(100);
        builder.Property(a => a.Adresse).HasMaxLength(200);
        builder.Property(a => a.Telephone).HasMaxLength(30);
        builder.Property(a => a.Email).HasMaxLength(160);

        builder.HasMany(a => a.Programmes)
            .WithOne(p => p.Agence)
            .HasForeignKey(p => p.AgenceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Vehicules)
            .WithOne(v => v.Agence)
            .HasForeignKey(v => v.AgenceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
