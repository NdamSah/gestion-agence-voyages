# Diagramme de classes (MCD)

```mermaid
erDiagram
    AGENCE ||--o{ PROGRAMME : "commercialise"
    AGENCE ||--o{ VEHICULE : "possède"
    UTILISATEUR ||--o| CLIENT : "possède une fiche"
    UTILISATEUR ||--o{ PAIEMENT : "encaisse"
    UTILISATEUR ||--o{ NOTIFICATION : "reçoit"

    CLIENT ||--o{ RESERVATION : "effectue"
    CLIENT ||--o{ LOCATION_VEHICULE : "loue"
    CLIENT ||--o{ DOCUMENT : "fournit"

    PROGRAMME ||--o{ TRANSPORT : "utilise"
    PROGRAMME ||--o{ PLACE : "met en vente"
    PROGRAMME ||--o{ RESERVATION : "concerne"

    RESERVATION ||--o{ PLACE : "réserve"
    RESERVATION ||--o{ PAIEMENT : "est réglée par"
    RESERVATION ||--o{ FACTURE : "est facturée par"
    RESERVATION ||--o{ DOCUMENT : "regroupe"

    FACTURE ||--o{ PAIEMENT : "solde"

    VEHICULE ||--o{ LOCATION_VEHICULE : "est loué"

    UTILISATEUR {
        int Id PK
        string Nom
        string Prenom
        string Email UK
        string MotDePasseHash
        string Sel
        enum Role
        bool EstActif
    }

    CLIENT {
        int Id PK
        string Reference UK
        int UtilisateurId FK, UK
        string Ville
        string NumeroPiece
    }

    PROGRAMME {
        int Id PK
        string Code UK
        string Titre
        datetime DateDepart
        datetime DateRetour
        decimal PrixParPersonne
        int NombrePlaces
        enum Statut
        int AgenceId FK
    }

    TRANSPORT {
        int Id PK
        int ProgrammeId FK
        enum Type
        string Reference
        int Capacite
    }

    RESERVATION {
        int Id PK
        string Reference UK
        int ClientId FK
        int ProgrammeId FK
        int NombrePlaces
        decimal MontantTotal
        enum Statut
    }

    PLACE {
        int Id PK
        int ProgrammeId FK
        string Numero
        bool EstDisponible
        int ReservationId FK
    }

    PAIEMENT {
        int Id PK
        string Reference UK
        int ReservationId FK
        int FactureId FK
        decimal Montant
        enum Mode
        enum Statut
        datetime DatePaiement
        string ReferenceTransaction
        int UtilisateurId FK
    }

    FACTURE {
        int Id PK
        string Numero UK
        int ReservationId FK
        decimal MontantHt
        decimal TauxTva
        decimal MontantTotal
        enum Statut
        datetime DateEmission
    }

    VEHICULE {
        int Id PK
        string Immatriculation UK
        string Marque
        string Modele
        enum Type
        decimal TarifJour
        bool EstDisponible
        int AgenceId FK
    }

    LOCATION_VEHICULE {
        int Id PK
        int VehiculeId FK
        int ClientId FK
        datetime DateDebut
        datetime DateFin
        decimal MontantTotal
        enum Statut
    }

    DOCUMENT {
        int Id PK
        string Nom
        string CheminFichier
        enum Type
        bool EstValide
        int ClientId FK
        int ReservationId FK
    }

    NOTIFICATION {
        int Id PK
        int UtilisateurId FK
        string Titre
        string Message
        bool EstLue
    }
```

## Énumérations

| Énumération | Valeurs |
| --- | --- |
| `RoleUtilisateur` | `Client`, `AgentAgence`, `Administrateur` |
| `StatutReservation` | `EnAttente`, `Confirmee`, `Annulee`, `Terminee` |
| `StatutPaiement` | `EnAttente`, `Valide`, `Echoue`, `Rembourse`, `Annule` |
| `ModePaiement` | `Espece`, `MobileMoney`, `CarteBancaire`, `Virement` |
| `StatutFacture` | `Brouillon`, `Emise`, `PartiellementPayee`, `Payee`, `Annulee` |
| `StatutProgramme` | `Ouvert`, `Complet`, `Annule`, `Termine` |
| `TypeTransport` | `Bus`, `Minibus`, `Avion`, `Train`, `Voiture` |
| `TypeVehicule` | `Citadine`, `Berline`, `Suv`, `Utilitaire`, `Minibus` |
| `StatutLocation` | `EnCours`, `Terminee`, `Annulee` |
| `TypeDocument` | `Cni`, `Passeport`, `Visa`, `PermisConduire`, `Photo`, `Autre` |

Les énumérations sont stockées en base sous forme de chaînes (`HasConversion<string>()`)
pour rester lisibles dans SQL Server Management Studio.
