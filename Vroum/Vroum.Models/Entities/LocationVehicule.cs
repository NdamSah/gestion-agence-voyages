using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Location d'un véhicule par un client sur une période donnée.</summary>
public class LocationVehicule
{
    public int Id { get; set; }

    public int VehiculeId { get; set; }

    public Vehicule Vehicule { get; set; } = null!;

    public int ClientId { get; set; }

    public Client Client { get; set; } = null!;

    public DateTime DateDebut { get; set; }

    public DateTime DateFin { get; set; }

    public decimal MontantTotal { get; set; }

    public StatutLocation Statut { get; set; } = StatutLocation.EnCours;
}
