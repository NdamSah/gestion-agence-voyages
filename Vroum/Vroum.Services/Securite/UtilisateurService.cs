using Microsoft.EntityFrameworkCore;
using Vroum.Data;
using Vroum.Data.Seed;
using Vroum.Models.Entities;
using Vroum.Models.Enums;

namespace Vroum.Services.Securite;

/// <summary>Gestion des comptes utilisateurs et de leurs rôles (réservée aux administrateurs).</summary>
public class UtilisateurService
{
    private readonly IDbContextFactory<VroumDbContext> _contextFactory;
    private readonly SessionUtilisateur _session;

    public UtilisateurService(IDbContextFactory<VroumDbContext> contextFactory, SessionUtilisateur session)
    {
        _contextFactory = contextFactory;
        _session = session;
    }

    public async Task<IReadOnlyList<Utilisateur>> ObtenirUtilisateursAsync(CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Utilisateurs
            .AsNoTracking()
            .OrderBy(u => u.Nom)
            .ThenBy(u => u.Prenom)
            .ToListAsync(cancellationToken);
    }

    /// <summary>Crée un compte. Une fiche client est créée automatiquement pour le rôle Client.</summary>
    public async Task<Utilisateur> CreerUtilisateurAsync(
        string nom,
        string prenom,
        string email,
        string telephone,
        RoleUtilisateur role,
        string motDePasse,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.Administrateur);

        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
        {
            throw new InvalidOperationException("Le nom et le prénom sont obligatoires.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new InvalidOperationException("L'adresse email est invalide.");
        }

        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < 8)
        {
            throw new InvalidOperationException("Le mot de passe doit contenir au moins 8 caractères.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var emailNormalise = email.Trim().ToLowerInvariant();
        if (await context.Utilisateurs.AnyAsync(u => u.Email == emailNormalise, cancellationToken))
        {
            throw new InvalidOperationException("Un compte utilise déjà cette adresse email.");
        }

        var sel = HachageMotDePasse.GenererSel();
        var utilisateur = new Utilisateur
        {
            Nom = nom.Trim(),
            Prenom = prenom.Trim(),
            Email = emailNormalise,
            Telephone = telephone?.Trim() ?? string.Empty,
            Role = role,
            Sel = sel,
            MotDePasseHash = HachageMotDePasse.Hacher(motDePasse, sel),
            EstActif = true,
            DateCreation = DateTime.UtcNow
        };

        if (role == RoleUtilisateur.Client)
        {
            var nombreClients = await context.Clients.CountAsync(cancellationToken);
            utilisateur.Client = new Client
            {
                Reference = $"CLI-{nombreClients + 1:D4}",
                Ville = string.Empty,
                Pays = "Cameroun",
                Adresse = string.Empty,
                NumeroPiece = string.Empty
            };
        }

        context.Utilisateurs.Add(utilisateur);
        await context.SaveChangesAsync(cancellationToken);

        return utilisateur;
    }

    public async Task ChangerRoleAsync(int utilisateurId, RoleUtilisateur nouveauRole, CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.Administrateur);

        if (_session.UtilisateurCourant?.Id == utilisateurId)
        {
            throw new InvalidOperationException("Vous ne pouvez pas modifier votre propre rôle.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var utilisateur = await context.Utilisateurs.FindAsync(new object?[] { utilisateurId }, cancellationToken)
            ?? throw new InvalidOperationException("Utilisateur introuvable.");

        utilisateur.Role = nouveauRole;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task BasculerActivationAsync(int utilisateurId, CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.Administrateur);

        if (_session.UtilisateurCourant?.Id == utilisateurId)
        {
            throw new InvalidOperationException("Vous ne pouvez pas désactiver votre propre compte.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var utilisateur = await context.Utilisateurs.FindAsync(new object?[] { utilisateurId }, cancellationToken)
            ?? throw new InvalidOperationException("Utilisateur introuvable.");

        utilisateur.EstActif = !utilisateur.EstActif;
        await context.SaveChangesAsync(cancellationToken);
    }
}
