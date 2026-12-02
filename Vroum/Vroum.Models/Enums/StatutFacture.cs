namespace Vroum.Models.Enums;

/// <summary>État d'une facture émise pour une réservation.</summary>
public enum StatutFacture
{
    Brouillon = 1,
    Emise = 2,
    PartiellementPayee = 3,
    Payee = 4,
    Annulee = 5
}
