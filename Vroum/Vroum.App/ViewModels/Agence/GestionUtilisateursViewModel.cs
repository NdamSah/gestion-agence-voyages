using System.Collections.ObjectModel;
using System.Windows.Input;
using Vroum.App.Common;
using Vroum.App.Navigation;
using Vroum.Models.Entities;
using Vroum.Models.Enums;
using Vroum.Services.Securite;

namespace Vroum.App.ViewModels.Agence;

/// <summary>Création des comptes, attribution des rôles et activation / désactivation.</summary>
[ExigeRole(RoleUtilisateur.Administrateur)]
public class GestionUtilisateursViewModel : ViewModelBase
{
    private readonly UtilisateurService _utilisateurService;

    private Utilisateur? _utilisateurSelectionne;
    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _email = string.Empty;
    private string _telephone = string.Empty;
    private string _motDePasse = string.Empty;
    private RoleUtilisateur _roleSelectionne = RoleUtilisateur.Client;

    public GestionUtilisateursViewModel(UtilisateurService utilisateurService)
    {
        _utilisateurService = utilisateurService;

        Utilisateurs = new ObservableCollection<Utilisateur>();
        Roles = Enum.GetValues<RoleUtilisateur>();

        CommandeActualiser = new AsyncRelayCommand(_ => ChargerAsync());
        CommandeCreer = new AsyncRelayCommand(_ => CreerAsync());
        CommandeBasculerActivation = new AsyncRelayCommand(
            _ => BasculerActivationAsync(),
            _ => UtilisateurSelectionne is not null);
        CommandeChangerRole = new AsyncRelayCommand(
            _ => ChangerRoleAsync(),
            _ => UtilisateurSelectionne is not null);
    }

    public ICommand CommandeActualiser { get; }

    public ICommand CommandeCreer { get; }

    public ICommand CommandeBasculerActivation { get; }

    public ICommand CommandeChangerRole { get; }

    public ObservableCollection<Utilisateur> Utilisateurs { get; }

    public IReadOnlyList<RoleUtilisateur> Roles { get; }

    public Utilisateur? UtilisateurSelectionne
    {
        get => _utilisateurSelectionne;
        set
        {
            if (SetProperty(ref _utilisateurSelectionne, value) && value is not null)
            {
                RoleSelectionne = value.Role;
            }
        }
    }

    public string Nom
    {
        get => _nom;
        set => SetProperty(ref _nom, value);
    }

    public string Prenom
    {
        get => _prenom;
        set => SetProperty(ref _prenom, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Telephone
    {
        get => _telephone;
        set => SetProperty(ref _telephone, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    public RoleUtilisateur RoleSelectionne
    {
        get => _roleSelectionne;
        set => SetProperty(ref _roleSelectionne, value);
    }

    public override async Task ChargerAsync(object? parametre = null)
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await RechargerListeAsync();
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private async Task RechargerListeAsync()
    {
        var utilisateurs = await _utilisateurService.ObtenirUtilisateursAsync();

        Utilisateurs.Clear();
        foreach (var utilisateur in utilisateurs)
        {
            Utilisateurs.Add(utilisateur);
        }
    }

    private async Task CreerAsync()
    {
        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _utilisateurService.CreerUtilisateurAsync(
                Nom, Prenom, Email, Telephone, RoleSelectionne, MotDePasse);

            Nom = string.Empty;
            Prenom = string.Empty;
            Email = string.Empty;
            Telephone = string.Empty;
            MotDePasse = string.Empty;
            RoleSelectionne = RoleUtilisateur.Client;

            await RechargerListeAsync();
            MessageInformation = "Le compte a été créé.";
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private async Task BasculerActivationAsync()
    {
        if (UtilisateurSelectionne is null)
        {
            return;
        }

        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _utilisateurService.BasculerActivationAsync(UtilisateurSelectionne.Id);
            await RechargerListeAsync();
            MessageInformation = "L'état du compte a été modifié.";
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private async Task ChangerRoleAsync()
    {
        if (UtilisateurSelectionne is null)
        {
            return;
        }

        ReinitialiserMessages();
        EstOccupe = true;

        try
        {
            await _utilisateurService.ChangerRoleAsync(UtilisateurSelectionne.Id, RoleSelectionne);
            await RechargerListeAsync();
            MessageInformation = "Le rôle a été mis à jour.";
        }
        catch (Exception ex)
        {
            MessageErreur = ex.Message;
        }
        finally
        {
            EstOccupe = false;
        }
    }
}
