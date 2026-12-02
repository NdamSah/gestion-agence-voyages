using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Transport (vol, bus, train...) affrété pour un programme.</summary>
public class Transport
{
    public int Id { get; set; }

    public int ProgrammeId { get; set; }

    public Programme Programme { get; set; } = null!;

    public TypeTransport Type { get; set; } = TypeTransport.Bus;

    public string Compagnie { get; set; } = string.Empty;

    /// <summary>Numéro de vol ou immatriculation du véhicule.</summary>
    public string Reference { get; set; } = string.Empty;

    public int Capacite { get; set; }

    public DateTime HeureDepart { get; set; }

    public DateTime HeureArrivee { get; set; }
}
