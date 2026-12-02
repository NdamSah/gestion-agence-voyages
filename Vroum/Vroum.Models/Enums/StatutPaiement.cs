namespace Vroum.Models.Enums;

/// <summary>État d'un paiement enregistré.</summary>
public enum StatutPaiement
{
    EnAttente = 1,
    Valide = 2,
    Echoue = 3,
    Rembourse = 4,
    Annule = 5
}
