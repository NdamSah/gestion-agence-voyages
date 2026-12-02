namespace Vroum.Models.Entities;

/// <summary>Fiche client rattachée à un compte utilisateur.</summary>
public class Client
{
    public int Id { get; set; }

    /// <summary>Référence lisible du client (par exemple CLI-0001).</summary>
    public string Reference { get; set; } = string.Empty;

    public int UtilisateurId { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;

    public string Adresse { get; set; } = string.Empty;

    public string Ville { get; set; } = string.Empty;

    public string Pays { get; set; } = string.Empty;

    public string NumeroPiece { get; set; } = string.Empty;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public ICollection<LocationVehicule> Locations { get; set; } = new List<LocationVehicule>();

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
