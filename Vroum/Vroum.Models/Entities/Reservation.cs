using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Réservation d'un ou plusieurs places sur un programme.</summary>
public class Reservation
{
    public int Id { get; set; }

    /// <summary>Référence unique communiquée au client (par exemple RES-2026-0001).</summary>
    public string Reference { get; set; } = string.Empty;

    public int ClientId { get; set; }

    public Client Client { get; set; } = null!;

    public int ProgrammeId { get; set; }

    public Programme Programme { get; set; } = null!;

    public DateTime DateReservation { get; set; } = DateTime.UtcNow;

    public int NombrePlaces { get; set; }

    public decimal MontantTotal { get; set; }

    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;

    public ICollection<Place> Places { get; set; } = new List<Place>();

    public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

    public ICollection<Facture> Factures { get; set; } = new List<Facture>();

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
