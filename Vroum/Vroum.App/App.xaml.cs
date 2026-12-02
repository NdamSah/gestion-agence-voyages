using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vroum.App.Navigation;
using Vroum.App.ViewModels.Agence;
using Vroum.App.ViewModels.Auth;
using Vroum.App.ViewModels.Client;
using Vroum.App.Views;
using Vroum.App.Views.Auth;
using Vroum.Data;
using Vroum.Data.Seed;
using Vroum.Services.Paiements;
using Vroum.Services.Securite;
using Vroum.Services.Statistiques;

namespace Vroum.App;

/// <summary>
/// Point d'entrée : configure l'injection de dépendances, prépare la base
/// (migrations + jeu de données initial) puis ouvre la fenêtre de connexion.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _conteneur;

    /// <summary>Conteneur de services de l'application.</summary>
    public IServiceProvider Services
        => _conteneur ?? throw new InvalidOperationException("Le conteneur de services n'est pas initialisé.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        _conteneur = ConstruireConteneur(configuration);

        try
        {
            await PreparerBaseDeDonneesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Impossible de préparer la base de données." + Environment.NewLine + Environment.NewLine + ex.Message,
                "Vroum - Erreur de démarrage",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(1);
            return;
        }

        AfficherConnexion();
    }

    private static ServiceProvider ConstruireConteneur(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        services.AddSingleton(configuration);
        services.AddDbContextFactory<VroumDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Services métier (partagés par toutes les vues).
        services.AddSingleton<SessionUtilisateur>();
        services.AddSingleton<AuthentificationService>();
        services.AddSingleton<UtilisateurService>();
        services.AddSingleton<PaiementService>();
        services.AddSingleton<StatistiqueService>();
        services.AddSingleton<NavigationService>();

        // ViewModels.
        services.AddTransient<LoginViewModel>();
        services.AddTransient<PaiementViewModel>();
        services.AddTransient<GestionUtilisateursViewModel>();
        services.AddTransient<PaiementsFacturesViewModel>();
        services.AddTransient<TableauDeBordViewModel>();

        // Fenêtres.
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        return services.BuildServiceProvider();
    }

    private async Task PreparerBaseDeDonneesAsync()
    {
        var factory = Services.GetRequiredService<IDbContextFactory<VroumDbContext>>();

        await using var context = await factory.CreateDbContextAsync();
        await context.Database.MigrateAsync();
        await DonneesInitiales.SeedAsync(context);
    }

    private void AfficherConnexion()
    {
        var viewModel = Services.GetRequiredService<LoginViewModel>();
        var fenetre = new LoginWindow(viewModel);

        viewModel.ConnexionReussie += (_, _) => OuvrirFenetrePrincipale(fenetre);

        MainWindow = fenetre;
        fenetre.Show();
    }

    private void OuvrirFenetrePrincipale(Window fenetreConnexion)
    {
        var fenetrePrincipale = Services.GetRequiredService<MainWindow>();

        MainWindow = fenetrePrincipale;
        fenetrePrincipale.Show();
        fenetreConnexion.Close();
    }
}
