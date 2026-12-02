using System.ComponentModel.DataAnnotations.Schema;
using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Programme de voyage proposé par une agence (séjour, excursion, circuit...).</summary>
public class Programme
{
    public int Id { get; set; }

    /// <summary>Code commercial du programme (par exemple PRG-2026-001).</summary>
    public string Code { get; set; } = string.Empty;

    public string Titre { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string DestinationDepart { get; set; } = string.Empty;

    public string DestinationArrivee { get; set; } = string.Empty;

    public DateTime DateDepart { get; set; }

    public DateTime DateRetour { get; set; }

    public decimal PrixParPersonne { get; set; }

    /// <summary>Nombre total de places mises en vente.</summary>
    public int NombrePlaces { get; set; }

    public StatutProgramme Statut { get; set; } = StatutProgramme.Ouvert;

    public int AgenceId { get; set; }

    public Agence Agence { get; set; } = null!;

    public ICollection<Transport> Transports { get; set; } = new List<Transport>();

    public ICollection<Place> Places { get; set; } = new List<Place>();

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    [NotMapped]
    public int PlacesRestantes => NombrePlaces - Places.Count(p => p.ReservationId.HasValue);
}
