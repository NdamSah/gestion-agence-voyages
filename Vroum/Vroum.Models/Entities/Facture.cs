using System.ComponentModel.DataAnnotations.Schema;
using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Facture émise pour une réservation.</summary>
public class Facture
{
    public int Id { get; set; }

    /// <summary>Numéro unique de la facture (par exemple FAC-2026-0001).</summary>
    public string Numero { get; set; } = string.Empty;

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public decimal MontantHt { get; set; }

    /// <summary>Taux de TVA appliqué, exprimé en pourcentage (19.25 par exemple).</summary>
    public decimal TauxTva { get; set; }

    public decimal MontantTotal { get; set; }

    public StatutFacture Statut { get; set; } = StatutFacture.Emise;

    public DateTime DateEmission { get; set; } = DateTime.UtcNow;

    public DateTime? DateEcheance { get; set; }

    public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

    /// <summary>Somme des paiements validés.</summary>
    [NotMapped]
    public decimal MontantPaye => Paiements.Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant);

    [NotMapped]
    public decimal SoldeRestant => Math.Max(0, MontantTotal - MontantPaye);
}
