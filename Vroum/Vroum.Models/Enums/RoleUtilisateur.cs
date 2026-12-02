namespace Vroum.Models.Enums;

/// <summary>Rôles applicatifs autorisés à se connecter.</summary>
public enum RoleUtilisateur
{
    /// <summary>Client de l'agence : réserve et paie ses voyages.</summary>
    Client = 1,

    /// <summary>Agent d'agence : gère les réservations, les paiements et les factures.</summary>
    AgentAgence = 2,

    /// <summary>Administrateur : gère les comptes, les rôles et consulte les statistiques.</summary>
    Administrateur = 3
}
