using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vroum.Models.Entities;

namespace Vroum.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Nom).IsRequired().HasMaxLength(150);
        builder.Property(d => d.CheminFichier).IsRequired().HasMaxLength(500);
        builder.Property(d => d.Type).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasOne(d => d.Client)
            .WithMany(c => c.Documents)
            .HasForeignKey(d => d.ClientId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
