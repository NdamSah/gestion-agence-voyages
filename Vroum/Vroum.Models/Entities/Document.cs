using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Document justificatif (pièce d'identité, visa, permis...) joint à un dossier.</summary>
public class Document
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    /// <summary>Chemin relatif du fichier stocké sur le serveur ou sur le poste.</summary>
    public string CheminFichier { get; set; } = string.Empty;

    public TypeDocument Type { get; set; } = TypeDocument.Autre;

    public DateTime DateAjout { get; set; } = DateTime.UtcNow;

    public bool EstValide { get; set; } = false;

    public int? ClientId { get; set; }

    public Client? Client { get; set; }

    public int? ReservationId { get; set; }

    public Reservation? Reservation { get; set; }
}
