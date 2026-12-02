using Microsoft.EntityFrameworkCore;
using Vroum.Data;
using Vroum.Models.Enums;
using Vroum.Services.Securite;

namespace Vroum.Services.Statistiques;

/// <summary>Point d'une série de revenus (mois ou mode de paiement).</summary>
public record PointRevenu(string Libelle, decimal Montant);

/// <summary>Répartition des encaissements par moyen de paiement.</summary>
public record RepartitionPaiement(ModePaiement Mode, decimal Montant, int NombrePaiements);

/// <summary>Classement des programmes les plus rentables.</summary>
public record ProgrammeRentable(string Titre, int NombreReservations, decimal ChiffreAffaires);

/// <summary>Indicateurs affichés sur le tableau de bord de l'agence.</summary>
public record TableauDeBordStatistiques(
    DateTime DateDebut,
    DateTime DateFin,
    decimal ChiffreAffaires,
    int NombrePaiements,
    decimal PanierMoyen,
    int NombreReservations,
    double TauxOccupation,
    IReadOnlyList<PointRevenu> RevenusParMois,
    IReadOnlyList<RepartitionPaiement> RepartitionParMode,
    IReadOnlyList<ProgrammeRentable> ProgrammesRentables);

/// <summary>Calcul des indicateurs de gestion (chiffre d'affaires, occupation, classement).</summary>
public class StatistiqueService
{
    private static readonly string[] NomsMois =
    {
        "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
        "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"
    };

    private readonly IDbContextFactory<VroumDbContext> _contextFactory;
    private readonly SessionUtilisateur _session;

    public StatistiqueService(IDbContextFactory<VroumDbContext> contextFactory, SessionUtilisateur session)
    {
        _contextFactory = contextFactory;
        _session = session;
    }

    /// <summary>Construit le tableau de bord complet pour une période donnée.</summary>
    public async Task<TableauDeBordStatistiques> ObtenirTableauDeBordAsync(
        DateTime dateDebut,
        DateTime dateFin,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        if (dateFin < dateDebut)
        {
            throw new InvalidOperationException("La date de fin doit être postérieure à la date de début.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var debut = dateDebut.Date;
        var finExclue = dateFin.Date.AddDays(1);

        var paiements = await context.Paiements
            .AsNoTracking()
            .Include(p => p.Reservation).ThenInclude(r => r.Programme)
            .Where(p => p.Statut == StatutPaiement.Valide
                && p.DatePaiement >= debut
                && p.DatePaiement < finExclue)
            .ToListAsync(cancellationToken);

        var chiffreAffaires = paiements.Sum(p => p.Montant);
        var nombrePaiements = paiements.Count;
        var panierMoyen = nombrePaiements == 0 ? 0m : Math.Round(chiffreAffaires / nombrePaiements, 2);

        var nombreReservations = await context.Reservations
            .AsNoTracking()
            .CountAsync(r => r.DateReservation >= debut && r.DateReservation < finExclue, cancellationToken);

        var totalPlaces = await context.Places.CountAsync(cancellationToken);
        var placesOccupees = await context.Places.CountAsync(p => !p.EstDisponible, cancellationToken);
        var tauxOccupation = totalPlaces == 0 ? 0d : Math.Round(placesOccupees * 100d / totalPlaces, 1);

        var revenusParMois = paiements
            .GroupBy(p => new { p.DatePaiement.Year, p.DatePaiement.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new PointRevenu(
                $"{NomsMois[g.Key.Month - 1]} {g.Key.Year}",
                g.Sum(p => p.Montant)))
            .ToList();

        var repartitionParMode = paiements
            .GroupBy(p => p.Mode)
            .OrderByDescending(g => g.Sum(p => p.Montant))
            .Select(g => new RepartitionPaiement(g.Key, g.Sum(p => p.Montant), g.Count()))
            .ToList();

        var programmesRentables = paiements
            .GroupBy(p => p.Reservation.Programme.Titre)
            .OrderByDescending(g => g.Sum(p => p.Montant))
            .Take(5)
            .Select(g => new ProgrammeRentable(
                g.Key,
                g.Select(p => p.ReservationId).Distinct().Count(),
                g.Sum(p => p.Montant)))
            .ToList();

        return new TableauDeBordStatistiques(
            debut,
            dateFin.Date,
            chiffreAffaires,
            nombrePaiements,
            panierMoyen,
            nombreReservations,
            tauxOccupation,
            revenusParMois,
            repartitionParMode,
            programmesRentables);
    }

    /// <summary>Revenus validés sur les douze derniers mois, mois par mois.</summary>
    public async Task<IReadOnlyList<PointRevenu>> ObtenirRevenusAnnuelsAsync(CancellationToken cancellationToken = default)
    {
        var fin = DateTime.Today;
        var debut = new DateTime(fin.Year, fin.Month, 1).AddMonths(-11);

        var tableauDeBord = await ObtenirTableauDeBordAsync(debut, fin, cancellationToken);
        return tableauDeBord.RevenusParMois;
    }

    /// <summary>Nombre de réservations par statut sur une période.</summary>
    public async Task<IReadOnlyList<PointRevenu>> ObtenirReservationsParStatutAsync(
        DateTime dateDebut,
        DateTime dateFin,
        CancellationToken cancellationToken = default)
    {
        _session.ExigerRole(RoleUtilisateur.AgentAgence, RoleUtilisateur.Administrateur);

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var debut = dateDebut.Date;
        var finExclue = dateFin.Date.AddDays(1);

        var groupes = await context.Reservations
            .AsNoTracking()
            .Where(r => r.DateReservation >= debut && r.DateReservation < finExclue)
            .GroupBy(r => r.Statut)
            .Select(g => new { Statut = g.Key, Nombre = g.Count() })
            .ToListAsync(cancellationToken);

        return groupes
            .Select(g => new PointRevenu(g.Statut.ToString(), g.Nombre))
            .ToList();
    }
}
