using Microsoft.EntityFrameworkCore;
using Vroum.Models.Entities;
using Vroum.Models.Enums;

namespace Vroum.Data.Seed;

/// <summary>Jeu de données de démonstration créé au premier démarrage.</summary>
public static class DonneesInitiales
{
    public const string MotDePasseAdministrateur = "Admin@123";
    public const string MotDePasseAgent = "Agent@123";
    public const string MotDePasseClient = "Client@123";

    public static async Task SeedAsync(VroumDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Utilisateurs.AnyAsync(cancellationToken))
        {
            return;
        }

        var agence = new Agence
        {
            Nom = "Vroum Voyages Yaoundé",
            Ville = "Yaoundé",
            Adresse = "Rue 1.234, Bastos",
            Telephone = "+237 6 55 00 00 01",
            Email = "contact@vroum-voyages.cm"
        };

        var administrateur = CreerUtilisateur(
            "Noukam", "Sah", "admin@vroum.cm", "+237 6 55 00 00 02",
            RoleUtilisateur.Administrateur, MotDePasseAdministrateur);

        var agent = CreerUtilisateur(
            "Etoundi", "Paul", "agent@vroum.cm", "+237 6 55 00 00 03",
            RoleUtilisateur.AgentAgence, MotDePasseAgent);

        var compteClient = CreerUtilisateur(
            "Bevolo", "Aline", "client@vroum.cm", "+237 6 55 00 00 04",
            RoleUtilisateur.Client, MotDePasseClient);

        var client = new Client
        {
            Reference = "CLI-0001",
            Utilisateur = compteClient,
            Adresse = "Quartier Mvan",
            Ville = "Yaoundé",
            Pays = "Cameroun",
            NumeroPiece = "CM-123456789"
        };

        var programmeDouala = new Programme
        {
            Code = "PRG-2026-001",
            Titre = "Week-end à Douala",
            Description = "Séjour de deux nuits à Douala avec visite guidée de la ville.",
            DestinationDepart = "Yaoundé",
            DestinationArrivee = "Douala",
            DateDepart = DateTime.UtcNow.Date.AddDays(30),
            DateRetour = DateTime.UtcNow.Date.AddDays(32),
            PrixParPersonne = 75_000m,
            NombrePlaces = 20,
            Statut = StatutProgramme.Ouvert,
            Agence = agence,
            Transports =
            {
                new Transport
                {
                    Type = TypeTransport.Bus,
                    Compagnie = "Transport Express",
                    Reference = "CE-2026-114",
                    Capacite = 20,
                    HeureDepart = DateTime.UtcNow.Date.AddDays(30).AddHours(6),
                    HeureArrivee = DateTime.UtcNow.Date.AddDays(30).AddHours(10)
                }
            }
        };

        var programmeKribi = new Programme
        {
            Code = "PRG-2026-002",
            Titre = "Découverte de Kribi",
            Description = "Trois jours à Kribi : plage, chutes de la Lobé et gastronomie.",
            DestinationDepart = "Yaoundé",
            DestinationArrivee = "Kribi",
            DateDepart = DateTime.UtcNow.Date.AddDays(45),
            DateRetour = DateTime.UtcNow.Date.AddDays(48),
            PrixParPersonne = 120_000m,
            NombrePlaces = 15,
            Statut = StatutProgramme.Ouvert,
            Agence = agence,
            Transports =
            {
                new Transport
                {
                    Type = TypeTransport.Minibus,
                    Compagnie = "Vroum Transports",
                    Reference = "VT-2026-008",
                    Capacite = 15,
                    HeureDepart = DateTime.UtcNow.Date.AddDays(45).AddHours(7),
                    HeureArrivee = DateTime.UtcNow.Date.AddDays(45).AddHours(11)
                }
            }
        };

        AjouterPlaces(programmeDouala);
        AjouterPlaces(programmeKribi);

        var reservation = new Reservation
        {
            Reference = "RES-2026-0001",
            Client = client,
            Programme = programmeKribi,
            DateReservation = DateTime.UtcNow.AddDays(-2),
            NombrePlaces = 2,
            MontantTotal = programmeKribi.PrixParPersonne * 2,
            Statut = StatutReservation.Confirmee
        };

        foreach (var place in programmeKribi.Places.Take(reservation.NombrePlaces))
        {
            place.EstDisponible = false;
            place.Reservation = reservation;
        }

        var facture = new Facture
        {
            Numero = "FAC-2026-0001",
            Reservation = reservation,
            MontantHt = reservation.MontantTotal,
            TauxTva = 19.25m,
            MontantTotal = reservation.MontantTotal,
            Statut = StatutFacture.PartiellementPayee,
            DateEmission = DateTime.UtcNow.AddDays(-1),
            DateEcheance = DateTime.UtcNow.AddDays(14)
        };

        var paiement = new Paiement
        {
            Reference = "PAY-2026-0001",
            Reservation = reservation,
            Facture = facture,
            Montant = 100_000m,
            Mode = ModePaiement.MobileMoney,
            Statut = StatutPaiement.Valide,
            DatePaiement = DateTime.UtcNow.AddDays(-1),
            DateValidation = DateTime.UtcNow.AddDays(-1),
            ReferenceTransaction = "MOMO-778812",
            Utilisateur = agent,
            Commentaire = "Acompte de 100 000 FCFA"
        };

        var vehicules = new[]
        {
            new Vehicule
            {
                Immatriculation = "LT-2026-AB",
                Marque = "Toyota",
                Modele = "Corolla",
                Type = TypeVehicule.Berline,
                Capacite = 5,
                TarifJour = 25_000m,
                EstDisponible = true,
                Agence = agence
            },
            new Vehicule
            {
                Immatriculation = "LT-2026-CD",
                Marque = "Hyundai",
                Modele = "H1",
                Type = TypeVehicule.Minibus,
                Capacite = 9,
                TarifJour = 45_000m,
                EstDisponible = true,
                Agence = agence
            }
        };

        context.Agences.Add(agence);
        context.Utilisateurs.AddRange(administrateur, agent, compteClient);
        context.Clients.Add(client);
        context.Programmes.AddRange(programmeDouala, programmeKribi);
        context.Reservations.Add(reservation);
        context.Factures.Add(facture);
        context.Paiements.Add(paiement);
        context.Vehicules.AddRange(vehicules);

        await context.SaveChangesAsync(cancellationToken);
    }

    private static void AjouterPlaces(Programme programme)
    {
        for (var numero = 1; numero <= programme.NombrePlaces; numero++)
        {
            programme.Places.Add(new Place
            {
                Numero = numero.ToString("D2"),
                EstDisponible = true
            });
        }
    }

    private static Utilisateur CreerUtilisateur(
        string nom,
        string prenom,
        string email,
        string telephone,
        RoleUtilisateur role,
        string motDePasse)
    {
        var sel = HachageMotDePasse.GenererSel();

        return new Utilisateur
        {
            Nom = nom,
            Prenom = prenom,
            Email = email.ToLowerInvariant(),
            Telephone = telephone,
            Role = role,
            Sel = sel,
            MotDePasseHash = HachageMotDePasse.Hacher(motDePasse, sel),
            EstActif = true,
            DateCreation = DateTime.UtcNow
        };
    }
}
