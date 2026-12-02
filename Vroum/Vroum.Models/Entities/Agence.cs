namespace Vroum.Models.Entities;

/// <summary>Agence de voyages qui commercialise les programmes.</summary>
public class Agence
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string Ville { get; set; } = string.Empty;

    public string Adresse { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<Programme> Programmes { get; set; } = new List<Programme>();

    public ICollection<Vehicule> Vehicules { get; set; } = new List<Vehicule>();
}
