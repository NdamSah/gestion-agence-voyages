using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Vroum.App.Common;
using Vroum.Services.Securite;

namespace Vroum.App.Navigation;

/// <summary>
/// Navigation MVVM : associe un ViewModel à sa vue par convention de nommage
/// (ViewModels.Client.PaiementViewModel → Views.Client.PaiementView) et l'affiche
/// dans le ContentControl hôte de la fenêtre principale.
/// </summary>
public class NavigationService
{
    private readonly IServiceProvider _services;
    private readonly SessionUtilisateur _session;
    private readonly Stack<Type> _historique = new();

    private ContentControl? _hote;

    public NavigationService(IServiceProvider services, SessionUtilisateur session)
    {
        _services = services;
        _session = session;
    }

    /// <summary>ViewModel actuellement affiché.</summary>
    public ViewModelBase? ViewModelCourant { get; private set; }

    public event EventHandler<ViewModelBase>? NavigationEffectuee;

    public void DefinirHote(ContentControl hote) => _hote = hote;

    public void NaviguerVers<TViewModel>(object? parametre = null)
        where TViewModel : ViewModelBase
        => NaviguerVers(typeof(TViewModel), parametre);

    public void NaviguerVers(Type typeViewModel, object? parametre = null)
    {
        if (_hote is null)
        {
            throw new InvalidOperationException("Aucune zone de navigation n'a été définie.");
        }

        VerifierAutorisation(typeViewModel);

        if (ViewModelCourant is not null)
        {
            _historique.Push(ViewModelCourant.GetType());
        }

        Afficher(typeViewModel, parametre);
    }

    /// <summary>Revient à la vue précédente.</summary>
    public void Retour()
    {
        if (_historique.Count == 0 || _hote is null)
        {
            return;
        }

        var precedente = _historique.Pop();
        Afficher(precedente, null, empiler: false);
    }

    public void Reinitialiser()
    {
        _historique.Clear();
        ViewModelCourant = null;
        if (_hote is not null)
        {
            _hote.Content = null;
        }
    }

    private void Afficher(Type typeViewModel, object? parametre, bool empiler = true)
    {
        if (_hote is null)
        {
            return;
        }

        VerifierAutorisation(typeViewModel);

        var viewModel = (ViewModelBase)_services.GetRequiredService(typeViewModel);
        var typeVue = TrouverTypeVue(typeViewModel);

        if (ActivatorUtilities.CreateInstance(_services, typeVue) is not UserControl vue)
        {
            throw new InvalidOperationException($"La vue {typeVue.Name} doit être un UserControl.");
        }

        vue.DataContext = viewModel;
        _hote.Content = vue;

        ViewModelCourant = viewModel;
        NavigationEffectuee?.Invoke(this, viewModel);

        _ = viewModel.ChargerAsync(parametre);
    }

    private static Type TrouverTypeVue(Type typeViewModel)
    {
        var nomVue = typeViewModel.FullName!
            .Replace(".ViewModels.", ".Views.", StringComparison.Ordinal)
            .Replace("ViewModel", "View", StringComparison.Ordinal);

        return typeViewModel.Assembly.GetType(nomVue)
            ?? throw new InvalidOperationException(
                $"Aucune vue correspondant à {typeViewModel.Name} n'a été trouvée (attendu : {nomVue}).");
    }

    private void VerifierAutorisation(Type typeViewModel)
    {
        var attribut = typeViewModel.GetCustomAttributes(typeof(ExigeRoleAttribute), true)
            .OfType<ExigeRoleAttribute>()
            .FirstOrDefault();

        if (attribut is null)
        {
            return;
        }

        if (!_session.EstConnecte)
        {
            throw new InvalidOperationException("Vous devez être connecté pour accéder à cette page.");
        }

        if (!_session.ALeRole(attribut.Roles.ToArray()))
        {
            throw new InvalidOperationException("Vous n'avez pas les droits nécessaires pour accéder à cette page.");
        }
    }
}
