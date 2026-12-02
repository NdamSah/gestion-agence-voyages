using Microsoft.EntityFrameworkCore;
using Vroum.Models.Entities;

namespace Vroum.Data;

/// <summary>Contexte Entity Framework Core de l'application Vroum.</summary>
public class VroumDbContext : DbContext
{
    public VroumDbContext(DbContextOptions<VroumDbContext> options)
        : base(options)
    {
    }

    public DbSet<Agence> Agences => Set<Agence>();

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Programme> Programmes => Set<Programme>();

    public DbSet<Transport> Transports => Set<Transport>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<Place> Places => Set<Place>();

    public DbSet<Paiement> Paiements => Set<Paiement>();

    public DbSet<Facture> Factures => Set<Facture>();

    public DbSet<Vehicule> Vehicules => Set<Vehicule>();

    public DbSet<LocationVehicule> Locations => Set<LocationVehicule>();

    public DbSet<Document> Documents => Set<Document>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Toutes les configurations sont déclarées dans le dossier Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VroumDbContext).Assembly);
    }
}
