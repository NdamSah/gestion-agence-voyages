namespace Vroum.Models.Entities;

/// <summary>Notification affichée à un utilisateur (confirmation, rappel, alerte).</summary>
public class Notification
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public Utilisateur Utilisateur { get; set; } = null!;

    public string Titre { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool EstLue { get; set; } = false;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
