using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Véhicule proposé à la location par l'agence.</summary>
public class Vehicule
{
    public int Id { get; set; }

    public string Immatriculation { get; set; } = string.Empty;

    public string Marque { get; set; } = string.Empty;

    public string Modele { get; set; } = string.Empty;

    public TypeVehicule Type { get; set; } = TypeVehicule.Citadine;

    public int Capacite { get; set; }

    public decimal TarifJour { get; set; }

    public bool EstDisponible { get; set; } = true;

    public int AgenceId { get; set; }

    public Agence Agence { get; set; } = null!;

    public ICollection<LocationVehicule> Locations { get; set; } = new List<LocationVehicule>();
}
