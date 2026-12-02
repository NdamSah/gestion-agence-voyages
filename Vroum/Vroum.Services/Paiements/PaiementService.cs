using Microsoft.EntityFrameworkCore;
using Vroum.Data;
using Vroum.Models.Entities;
using Vroum.Models.Enums;
using Vroum.Services.Securite;

namespace Vroum.Services.Paiements;

/// <summary>Réservation vue depuis l'écran de paiement, avec son solde.</summary>
public record ReservationPayable(
    int Id,
    string Reference,
    string Programme,
    DateTime DateDepart,
    decimal MontantTotal,
    decimal MontantPaye)
{
    public decimal ResteAPayer => Math.Max(0m, MontantTotal - MontantPaye);
}

/// <summary>
/// Encaissement des paiements, émission des factures et suivi du solde restant.
/// </summary>
public class PaiementService
{
    public const decimal TauxTvaParDefaut = 19.25m;

    private readonly IDbContextFactory<VroumDbContext> _contextFactory;
    private readonly SessionUtilisateur _session;

    public PaiementService(IDbContextFactory<VroumDbContext> contextFactory, SessionUtilisateur session)
    {
        _contextFactory = contextFactory;
        _session = session;
    }

    /// <summary>Enregistre un paiement sur une réservation et met à jour la facture associée.</summary>
    public async Task<Paiement> EnregistrerPaiementAsync(
        int reservationId,
        decimal montant,
        ModePaiement mode,
        string referenceTransaction = "",
        string commentaire = "",
        CancellationToken cancellationToken = default)
    {
        if (!_session.EstConnecte)
        {
            throw new InvalidOperationException("Vous devez être connecté pour effectuer un paiement.");
        }

        if (montant <= 0)
        {
            throw new InvalidOperationException("Le montant du paiement doit être supérieur à zéro.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var reservation = await context.Reservations
            .Include(r => r.Client)
            .FirstOrDefaultAsync(r => r.Id == reservationId, cancellationToken)
            ?? throw new InvalidOperationException("Réservation introuvable.");

        if (_session.EstClient && reservation.Client.UtilisateurId != _session.UtilisateurCourant?.Id)
        {
            throw new InvalidOperationException("Cette réservation n'appartient pas à votre compte.");
        }

        if (reservation.Statut is StatutReservation.Annulee)
        {
            throw new InvalidOperationException("Impossible de payer une réservation annulée.");
        }

        var montantPaye = await context.Paiements
            .Where(p => p.ReservationId == reservationId && p.Statut == StatutPaiement.Valide)
            .SumAsync(p => (decimal?)p.Montant, cancellationToken) ?? 0m;

        var resteAPayer = reservation.MontantTotal - montantPaye;
        if (resteAPayer <= 0)
        {
            throw new InvalidOperationException("Cette réservation est déjà entièrement payée.");
        }

        if (montant > resteAPayer)
        {
            throw new InvalidOperationException(
                $"Le montant saisi dépasse le reste à payer ({resteAPayer:N0} FCFA).");
        }

        var facture = await context.Factures
            .Include(f => f.Paiements)
            .FirstOrDefaultAsync(f => f.ReservationId == reservationId, cancellationToken);

        facture ??= CreerFacture(reservation);

        if (facture.Id == 0)
        {
            facture.Numero = await GenererNumeroFactureAsync(context, cancellationToken);
        }

        var paiement = new Paiement
        {
            Reference = await GenererReferencePaiementAsync(context, cancellationToken),
            ReservationId = reservation.Id,
            Facture = facture,
            Montant = montant,
            Mode = mode,
            Statut = mode == ModePaiement.Virement ? StatutPaiement.EnAttente : StatutPaiement.Valide,
            DatePaiement = DateTime.UtcNow,
            DateValidation = mode == ModePaiement.Virement ? null : DateTime.UtcNow,
            ReferenceTransaction = referenceTransaction?.Trim() ?? string.Empty,
            UtilisateurId = _session.UtilisateurCourant?.Id,
            Commentaire = commentaire?.Trim() ?? string.Empty
        };

        context.Paiements.Add(paiement);

        if (paiement.Statut == StatutPaiement.Valide)
        {
            montantPaye += montant;
            facture.Statut = CalculerStatutFacture(facture.MontantTotal, montantPaye);
            reservation.Statut = StatutReservation.Confirmee;
        }

        await context.SaveChangesAsync(cancellationToken);

        return paiement;
    }

    /// <summary>Valide un paiement en attente (virement reçu).</summary>
    public async Task ValiderPaiementAsync(int paiementId, CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var paiement = await context.Paiements
            .Include(p => p.Reservation)
            .Include(p => p.Facture)
            .FirstOrDefaultAsync(p => p.Id == paiementId, cancellationToken)
            ?? throw new InvalidOperationException("Paiement introuvable.");

        if (paiement.Statut != StatutPaiement.EnAttente)
        {
            throw new InvalidOperationException("Seul un paiement en attente peut être validé.");
        }

        paiement.Statut = StatutPaiement.Valide;
        paiement.DateValidation = DateTime.UtcNow;

        if (paiement.Facture is not null)
        {
            var montantPaye = await context.Paiements
                .Where(p => p.FactureId == paiement.FactureId && p.Statut == StatutPaiement.Valide)
                .SumAsync(p => (decimal?)p.Montant, cancellationToken) ?? 0m;

            paiement.Facture.Statut = CalculerStatutFacture(paiement.Facture.MontantTotal, montantPaye + paiement.Montant);
        }

        paiement.Reservation.Statut = StatutReservation.Confirmee;

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Annule un paiement (erreur de saisie, remboursement) et recalcule la facture.</summary>
    public async Task AnnulerPaiementAsync(int paiementId, string motif, CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var paiement = await context.Paiements
            .Include(p => p.Facture)
            .FirstOrDefaultAsync(p => p.Id == paiementId, cancellationToken)
            ?? throw new InvalidOperationException("Paiement introuvable.");

        if (paiement.Statut is StatutPaiement.Annule or StatutPaiement.Rembourse)
        {
            throw new InvalidOperationException("Ce paiement est déjà annulé ou remboursé.");
        }

        paiement.Statut = StatutPaiement.Annule;
        paiement.Commentaire = string.IsNullOrWhiteSpace(motif)
            ? paiement.Commentaire
            : $"Annulé : {motif.Trim()}";

        if (paiement.FactureId is not null)
        {
            var montantPaye = await context.Paiements
                .Where(p => p.FactureId == paiement.FactureId
                    && p.Statut == StatutPaiement.Valide
                    && p.Id != paiement.Id)
                .SumAsync(p => (decimal?)p.Montant, cancellationToken) ?? 0m;

            if (paiement.Facture is not null)
            {
                paiement.Facture.Statut = CalculerStatutFacture(paiement.Facture.MontantTotal, montantPaye);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> ObtenirMontantPayeAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Paiements
            .Where(p => p.ReservationId == reservationId && p.Statut == StatutPaiement.Valide)
            .SumAsync(p => (decimal?)p.Montant, cancellationToken) ?? 0m;
    }

    public async Task<decimal> ObtenirResteAPayerAsync(int reservationId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var montantTotal = await context.Reservations
            .Where(r => r.Id == reservationId)
            .Select(r => (decimal?)r.MontantTotal)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Réservation introuvable.");

        var montantPaye = await context.Paiements
            .Where(p => p.ReservationId == reservationId && p.Statut == StatutPaiement.Valide)
            .SumAsync(p => (decimal?)p.Montant, cancellationToken) ?? 0m;

        return Math.Max(0m, montantTotal - montantPaye);
    }

    public async Task<IReadOnlyList<Paiement>> ObtenirPaiementsAsync(
        DateTime? debut = null,
        DateTime? fin = null,
        StatutPaiement? statut = null,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var requete = context.Paiements
            .AsNoTracking()
            .Include(p => p.Reservation).ThenInclude(r => r.Client).ThenInclude(c => c.Utilisateur)
            .Include(p => p.Reservation).ThenInclude(r => r.Programme)
            .Include(p => p.Facture)
            .AsQueryable();

        if (debut.HasValue)
        {
            requete = requete.Where(p => p.DatePaiement >= debut.Value.Date);
        }

        if (fin.HasValue)
        {
            requete = requete.Where(p => p.DatePaiement < fin.Value.Date.AddDays(1));
        }

        if (statut.HasValue)
        {
            requete = requete.Where(p => p.Statut == statut.Value);
        }

        return await requete
            .OrderByDescending(p => p.DatePaiement)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Facture>> ObtenirFacturesAsync(
        StatutFacture? statut = null,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var requete = context.Factures
            .AsNoTracking()
            .Include(f => f.Paiements)
            .Include(f => f.Reservation).ThenInclude(r => r.Client).ThenInclude(c => c.Utilisateur)
            .AsQueryable();

        if (statut.HasValue)
        {
            requete = requete.Where(f => f.Statut == statut.Value);
        }

        return await requete
            .OrderByDescending(f => f.DateEmission)
            .ToListAsync(cancellationToken);
    }

    /// <summary>Génère la facture d'une réservation si elle n'existe pas encore.</summary>
    public async Task<Facture> GenererFactureAsync(
        int reservationId,
        decimal tauxTva = TauxTvaParDefaut,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var existante = await context.Factures
            .Include(f => f.Paiements)
            .FirstOrDefaultAsync(f => f.ReservationId == reservationId, cancellationToken);

        if (existante is not null)
        {
            return existante;
        }

        var reservation = await context.Reservations
            .FirstOrDefaultAsync(r => r.Id == reservationId, cancellationToken)
            ?? throw new InvalidOperationException("Réservation introuvable.");

        var facture = CreerFacture(reservation, tauxTva);
        facture.Numero = await GenererNumeroFactureAsync(context, cancellationToken);

        context.Factures.Add(facture);
        await context.SaveChangesAsync(cancellationToken);

        return facture;
    }

    /// <summary>
    /// Réservations pouvant encore être payées : celles du client connecté,
    /// ou toutes les réservations non annulées pour un agent / administrateur.
    /// </summary>
    public async Task<IReadOnlyList<ReservationPayable>> ObtenirReservationsPayablesAsync(
        CancellationToken cancellationToken = default)
    {
        if (!_session.EstConnecte)
        {
            throw new InvalidOperationException("Vous devez être connecté pour consulter vos réservations.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var requete = context.Reservations
            .AsNoTracking()
            .Include(r => r.Programme)
            .Include(r => r.Paiements)
            .Where(r => r.Statut != StatutReservation.Annulee);

        if (_session.EstClient)
        {
            var clientId = _session.ClientId
                ?? throw new InvalidOperationException("Aucune fiche client n'est rattachée à ce compte.");

            requete = requete.Where(r => r.ClientId == clientId);
        }

        var reservations = await requete
            .OrderByDescending(r => r.DateReservation)
            .ToListAsync(cancellationToken);

        return reservations
            .Select(r => new ReservationPayable(
                r.Id,
                r.Reference,
                r.Programme.Titre,
                r.Programme.DateDepart,
                r.MontantTotal,
                r.Paiements.Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant)))
            .ToList();
    }

    private static Facture CreerFacture(Reservation reservation, decimal tauxTva = TauxTvaParDefaut)
    {
        var montantTotal = reservation.MontantTotal;
        var montantHt = tauxTva > 0
            ? Math.Round(montantTotal / (1 + (tauxTva / 100m)), 2)
            : montantTotal;

        return new Facture
        {
            Numero = $"FAC-PROV-{reservation.Id:D5}",
            ReservationId = reservation.Id,
            MontantHt = montantHt,
            TauxTva = tauxTva,
            MontantTotal = montantTotal,
            Statut = StatutFacture.Emise,
            DateEmission = DateTime.UtcNow,
            DateEcheance = DateTime.UtcNow.AddDays(14)
        };
    }

    private static StatutFacture CalculerStatutFacture(decimal montantTotal, decimal montantPaye)
    {
        if (montantPaye <= 0)
        {
            return StatutFacture.Emise;
        }

        return montantPaye >= montantTotal ? StatutFacture.Payee : StatutFacture.PartiellementPayee;
    }

    private static async Task<string> GenererReferencePaiementAsync(
        VroumDbContext context,
        CancellationToken cancellationToken)
    {
        var annee = DateTime.UtcNow.Year;
        var compteur = await context.Paiements.CountAsync(cancellationToken) + 1;

        string reference;
        do
        {
            reference = $"PAY-{annee}-{compteur:D4}";
            compteur++;
        }
        while (await context.Paiements.AnyAsync(p => p.Reference == reference, cancellationToken));

        return reference;
    }

    private static async Task<string> GenererNumeroFactureAsync(
        VroumDbContext context,
        CancellationToken cancellationToken)
    {
        var annee = DateTime.UtcNow.Year;
        var compteur = await context.Factures.CountAsync(cancellationToken) + 1;

        string numero;
        do
        {
            numero = $"FAC-{annee}-{compteur:D4}";
            compteur++;
        }
        while (await context.Factures.AnyAsync(f => f.Numero == numero, cancellationToken));

        return numero;
    }
}
