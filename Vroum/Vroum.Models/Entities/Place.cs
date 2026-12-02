namespace Vroum.Models.Entities;

/// <summary>Place numérotée d'un programme, éventuellement affectée à une réservation.</summary>
public class Place
{
    public int Id { get; set; }

    public int ProgrammeId { get; set; }

    public Programme Programme { get; set; } = null!;

    /// <summary>Numéro de la place (par exemple 12A ou 07).</summary>
    public string Numero { get; set; } = string.Empty;

    public bool EstDisponible { get; set; } = true;

    public int? ReservationId { get; set; }

    public Reservation? Reservation { get; set; }
}
