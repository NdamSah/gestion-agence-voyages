using System.Windows.Input;
using Vroum.App.Common;
using Vroum.Services.Securite;

namespace Vroum.App.ViewModels.Auth;

/// <summary>ViewModel de la fenêtre de connexion (structure commune à tous les rôles).</summary>
public class LoginViewModel : ViewModelBase
{
    private readonly AuthentificationService _authentification;

    private string _email = string.Empty;
    private string _motDePasse = string.Empty;

    public LoginViewModel(AuthentificationService authentification)
    {
        _authentification = authentification;
        CommandeConnexion = new AsyncRelayCommand(_ => SeConnecterAsync(), _ => !EstOccupe);
        CommandeEffacerMessages = new RelayCommand(_ => ReinitialiserMessages());
    }

    /// <summary>Déclenché lorsque l'authentification réussit.</summary>
    public event EventHandler? ConnexionReussie;

    public ICommand CommandeConnexion { get; }

    public ICommand CommandeEffacerMessages { get; }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    /// <summary>Alimenté par la fenêtre (PasswordBox ne se lie pas directement).</summary>
    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    private async Task SeConnecterAsync()
        => await ExecuterAsync(async () =>
        {
            await _authentification.ConnecterAsync(Email, MotDePasse);
            ConnexionReussie?.Invoke(this, EventArgs.Empty);
        });
}
