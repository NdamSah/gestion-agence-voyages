using Microsoft.EntityFrameworkCore;
using Vroum.Data;
using Vroum.Data.Seed;
using Vroum.Models.Entities;

namespace Vroum.Services.Securite;

/// <summary>Connexion, déconnexion et changement de mot de passe.</summary>
public class AuthentificationService
{
    private readonly IDbContextFactory<VroumDbContext> _contextFactory;
    private readonly SessionUtilisateur _session;

    public AuthentificationService(IDbContextFactory<VroumDbContext> contextFactory, SessionUtilisateur session)
    {
        _contextFactory = contextFactory;
        _session = session;
    }

    /// <summary>Connecte l'utilisateur et ouvre la session. Lève une exception si les identifiants sont invalides.</summary>
    public async Task<Utilisateur> ConnecterAsync(string email, string motDePasse, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
        {
            throw new InvalidOperationException("Veuillez saisir votre email et votre mot de passe.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var emailNormalise = email.Trim().ToLowerInvariant();
        var utilisateur = await context.Utilisateurs
            .Include(u => u.Client)
            .FirstOrDefaultAsync(u => u.Email == emailNormalise, cancellationToken);

        if (utilisateur is null
            || !HachageMotDePasse.Verifier(motDePasse, utilisateur.Sel, utilisateur.MotDePasseHash))
        {
            throw new InvalidOperationException("Email ou mot de passe incorrect.");
        }

        if (!utilisateur.EstActif)
        {
            throw new InvalidOperationException("Ce compte est désactivé. Contactez l'administrateur.");
        }

        utilisateur.DerniereConnexion = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        _session.OuvrirSession(utilisateur);
        return utilisateur;
    }

    public void Deconnecter() => _session.FermerSession();

    public async Task ChangerMotDePasseAsync(
        int utilisateurId,
        string ancienMotDePasse,
        string nouveauMotDePasse,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nouveauMotDePasse) || nouveauMotDePasse.Length < 8)
        {
            throw new InvalidOperationException("Le nouveau mot de passe doit contenir au moins 8 caractères.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var utilisateur = await context.Utilisateurs.FindAsync(new object?[] { utilisateurId }, cancellationToken)
            ?? throw new InvalidOperationException("Utilisateur introuvable.");

        if (!HachageMotDePasse.Verifier(ancienMotDePasse, utilisateur.Sel, utilisateur.MotDePasseHash))
        {
            throw new InvalidOperationException("L'ancien mot de passe est incorrect.");
        }

        utilisateur.Sel = HachageMotDePasse.GenererSel();
        utilisateur.MotDePasseHash = HachageMotDePasse.Hacher(nouveauMotDePasse, utilisateur.Sel);

        await context.SaveChangesAsync(cancellationToken);
    }
}
