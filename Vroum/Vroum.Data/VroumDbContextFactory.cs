using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Vroum.Data;

/// <summary>
/// Fabrique utilisée par les outils (dotnet ef migrations / database update)
/// pour créer le contexte sans démarrer l'application WPF.
/// </summary>
public class VroumDbContextFactory : IDesignTimeDbContextFactory<VroumDbContext>
{
    private const string ChaineConnexionParDefaut =
        "Server=(localdb)\\MSSQLLocalDB;Database=VroumDb;Trusted_Connection=True;TrustServerCertificate=True";

    public VroumDbContext CreateDbContext(string[] args)
    {
        var chaineConnexion = Environment.GetEnvironmentVariable("VROUM_CONNECTION_STRING")
            ?? ChaineConnexionParDefaut;

        var options = new DbContextOptionsBuilder<VroumDbContext>()
            .UseSqlServer(chaineConnexion)
            .Options;

        return new VroumDbContext(options);
    }
}
