using Vroum.Models.Entities;
using Vroum.Models.Enums;

namespace Vroum.Services.Securite;

/// <summary>
/// Session applicative : conserve l'utilisateur connecté et centralise
/// les vérifications de rôle. Enregistrée comme singleton dans l'injection
/// de dépendances, elle est partagée par toutes les vues.
/// </summary>
public class SessionUtilisateur
{
    public Utilisateur? UtilisateurCourant { get; private set; }

    public bool EstConnecte => UtilisateurCourant is not null;

    public RoleUtilisateur? Role => UtilisateurCourant?.Role;

    /// <summary>Identifiant de la fiche client, uniquement pour les comptes clients.</summary>
    public int? ClientId => UtilisateurCourant?.Client?.Id;

    public string NomComplet => UtilisateurCourant?.NomComplet ?? string.Empty;

    public bool EstAdministrateur => Role == RoleUtilisateur.Administrateur;

    /// <summary>Les administrateurs disposent aussi des droits d'un agent d'agence.</summary>
    public bool EstAgentAgence => Role is RoleUtilisateur.AgentAgence or RoleUtilisateur.Administrateur;

    public bool EstClient => Role == RoleUtilisateur.Client;

    /// <summary>Déclenché à l'ouverture et à la fermeture de la session.</summary>
    public event EventHandler? SessionModifiee;

    public void OuvrirSession(Utilisateur utilisateur)
    {
        ArgumentNullException.ThrowIfNull(utilisateur);

        UtilisateurCourant = utilisateur;
        SessionModifiee?.Invoke(this, EventArgs.Empty);
    }

    public void FermerSession()
    {
        UtilisateurCourant = null;
        SessionModifiee?.Invoke(this, EventArgs.Empty);
    }

    public bool ALeRole(params RoleUtilisateur[] roles)
        => Role is { } roleCourant && roles.Contains(roleCourant);

    /// <summary>Lève une exception si l'utilisateur connecté n'a pas le rôle attendu.</summary>
    public void ExigerRole(params RoleUtilisateur[] roles)
    {
        if (!EstConnecte)
        {
            throw new InvalidOperationException("Aucun utilisateur connecté.");
        }

        if (!ALeRole(roles))
        {
            throw new InvalidOperationException("Vous n'avez pas les droits nécessaires pour cette action.");
        }
    }
}
