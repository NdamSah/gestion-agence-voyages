using System.Windows;
using System.Windows.Input;
using Vroum.App.ViewModels.Auth;

namespace Vroum.App.Views.Auth;

/// <summary>Fenêtre de connexion commune aux trois rôles.</summary>
public partial class LoginWindow : Window
{
    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    public LoginViewModel ViewModel { get; }

    private void SurChangementMotDePasse(object sender, RoutedEventArgs e)
        => ViewModel.MotDePasse = ChampMotDePasse.Password;

    private void SurToucheMotDePasse(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && ViewModel.CommandeConnexion.CanExecute(null))
        {
            ViewModel.CommandeConnexion.Execute(null);
        }
    }
}
