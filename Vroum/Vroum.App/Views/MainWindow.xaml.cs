using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Vroum.App.Navigation;
using Vroum.App.ViewModels.Agence;
using Vroum.App.ViewModels.Auth;
using Vroum.App.ViewModels.Client;
using Vroum.App.Views.Auth;
using Vroum.Models.Enums;
using Vroum.Services.Securite;

namespace Vroum.App.Views;

/// <summary>Fenêtre principale : menu adapté au rôle et zone de navigation.</summary>
public partial class MainWindow : Window
{
    private readonly NavigationService _navigation;
    private readonly SessionUtilisateur _session;
    private readonly AuthentificationService _authentification;

    public MainWindow(NavigationService navigation, SessionUtilisateur session, AuthentificationService authentification)
    {
        InitializeComponent();

        _navigation = navigation;
        _session = session;
        _authentification = authentification;

        _navigation.DefinirHote(ZoneNavigation);

        TexteNomUtilisateur.Text = session.NomComplet;
        TexteRole.Text = session.Role switch
        {
            RoleUtilisateur.Administrateur => "Administrateur",
            RoleUtilisateur.AgentAgence => "Agent d'agence",
            RoleUtilisateur.Client => "Client",
            _ => string.Empty
        };

        BoutonTableauDeBord.Visibility = session.EstAgentAgence ? Visibility.Visible : Visibility.Collapsed;
        BoutonPaiementsFactures.Visibility = session.EstAgentAgence ? Visibility.Visible : Visibility.Collapsed;
        BoutonUtilisateurs.Visibility = session.EstAdministrateur ? Visibility.Visible : Visibility.Collapsed;
        BoutonPaiementClient.Visibility = session.EstClient ? Visibility.Visible : Visibility.Collapsed;

        if (session.EstClient)
        {
            _navigation.NaviguerVers<PaiementViewModel>();
        }
        else
        {
            _navigation.NaviguerVers<TableauDeBordViewModel>();
        }
    }

    private void OuvrirTableauDeBord(object sender, RoutedEventArgs e)
        => _navigation.NaviguerVers<TableauDeBordViewModel>();

    private void OuvrirPaiementsFactures(object sender, RoutedEventArgs e)
        => _navigation.NaviguerVers<PaiementsFacturesViewModel>();

    private void OuvrirGestionUtilisateurs(object sender, RoutedEventArgs e)
        => _navigation.NaviguerVers<GestionUtilisateursViewModel>();

    private void OuvrirPaiementClient(object sender, RoutedEventArgs e)
        => _navigation.NaviguerVers<PaiementViewModel>();

    private void SeDeconnecter(object sender, RoutedEventArgs e)
    {
        _authentification.Deconnecter();
        _navigation.Reinitialiser();

        var application = (App)Application.Current;
        var viewModel = application.Services.GetRequiredService<LoginViewModel>();
        var fenetreConnexion = new LoginWindow(viewModel);

        viewModel.ConnexionReussie += (_, _) =>
        {
            var fenetrePrincipale = application.Services.GetRequiredService<MainWindow>();
            Application.Current.MainWindow = fenetrePrincipale;
            fenetrePrincipale.Show();
            fenetreConnexion.Close();
        };

        Application.Current.MainWindow = fenetreConnexion;
        fenetreConnexion.Show();
        Close();
    }
}
