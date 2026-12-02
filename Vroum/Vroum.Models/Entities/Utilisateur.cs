using System.ComponentModel.DataAnnotations.Schema;
using Vroum.Models.Enums;

namespace Vroum.Models.Entities;

/// <summary>Compte utilisateur de l'application (client, agent d'agence ou administrateur).</summary>
public class Utilisateur
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

    /// <summary>Empreinte PBKDF2 du mot de passe (jamais le mot de passe en clair).</summary>
    public string MotDePasseHash { get; set; } = string.Empty;

    /// <summary>Sel aléatoire utilisé pour calculer l'empreinte du mot de passe.</summary>
    public string Sel { get; set; } = string.Empty;

    public RoleUtilisateur Role { get; set; } = RoleUtilisateur.Client;

    public bool EstActif { get; set; } = true;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime? DerniereConnexion { get; set; }

    /// <summary>Fiche client associée lorsque le compte a le rôle <see cref="RoleUtilisateur.Client"/>.</summary>
    public Client? Client { get; set; }

    /// <summary>Paiements encaissés par cet utilisateur (agents et administrateurs).</summary>
    public ICollection<Paiement> PaiementsEnregistres { get; set; } = new List<Paiement>();

    [NotMapped]
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
