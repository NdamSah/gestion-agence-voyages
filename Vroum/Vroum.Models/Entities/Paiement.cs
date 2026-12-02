using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Paiement rattaché à une réservation et, le cas échéant, à une facture.</summary>
public class Paiement
{
    public int Id { get; set; }

    /// <summary>Référence unique du paiement (par exemple PAY-2026-0001).</summary>
    public string Reference { get; set; } = string.Empty;

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public int? FactureId { get; set; }

    public Facture? Facture { get; set; }

    public decimal Montant { get; set; }

    public ModePaiement Mode { get; set; } = ModePaiement.Espece;

    public StatutPaiement Statut { get; set; } = StatutPaiement.EnAttente;

    public DateTime DatePaiement { get; set; } = DateTime.UtcNow;

    public DateTime? DateValidation { get; set; }

    /// <summary>Identifiant de la transaction chez l'opérateur (Mobile Money, banque...).</summary>
    public string ReferenceTransaction { get; set; } = string.Empty;

    /// <summary>Agent qui a encaissé le paiement.</summary>
    public int? UtilisateurId { get; set; }

    public Utilisateur? Utilisateur { get; set; }

    public string Commentaire { get; set; } = string.Empty;
}
