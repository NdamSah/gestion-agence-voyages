# Vroum — Gestion d'agence de voyages

Application de bureau **WPF / .NET 8** pour la gestion d'une agence de voyages :
programmes, réservations, paiements, factures, rôles et statistiques.

Branche de travail : `feat/noukam-bd-roles-stats-paiement`
Périmètre : base de données, rôles, paiements / factures, statistiques, coquille applicative.

## Prérequis

| Outil | Version |
| --- | --- |
| .NET SDK | 8.0 |
| Visual Studio | 2022 (charge de travail « Développement .NET Desktop ») |
| SQL Server | LocalDB (`MSSQLLocalDB`), Express ou Developer |

## Démarrage

```bash
# 1. Restauration et compilation
dotnet restore Vroum.sln
dotnet build Vroum.sln

# 2. Base de données (la migration existe déjà dans Vroum.Data/Migrations)
dotnet ef database update --project Vroum/Vroum.Data --startup-project Vroum/Vroum.Data

# 3. Lancement
dotnet run --project Vroum/Vroum.App
```

La chaîne de connexion se trouve dans `Vroum/Vroum.App/appsettings.json`
(clé `ConnectionStrings:DefaultConnection`). L'application applique automatiquement
les migrations puis le jeu de données initial au démarrage.

### Comptes de démonstration

| Rôle | Email | Mot de passe |
| --- | --- | --- |
| Administrateur | `admin@vroum.cm` | `Admin@123` |
| Agent d'agence | `agent@vroum.cm` | `Agent@123` |
| Client | `client@vroum.cm` | `Client@123` |

## Arborescence

```
Vroum.sln
Vroum/
├── Vroum.Models/       Entités et énumérations métier (référence commune)
├── Vroum.Data/         DbContext, configurations EF, migrations, seed
├── Vroum.Services/     Sécurité, paiements, statistiques
├── Vroum.App/          Application WPF (vues, ViewModels, navigation)
└── docs/               README, diagrammes, rapport
```

## Couches

| Projet | Rôle | Dépend de |
| --- | --- | --- |
| `Vroum.Models` | Entités, énumérations, aucune dépendance technique | — |
| `Vroum.Data` | `VroumDbContext`, configurations Fluent API, migrations, seed | Models |
| `Vroum.Services` | Règles métier : session, authentification, paiements, statistiques | Data, Models |
| `Vroum.App` | Interface WPF MVVM, injection de dépendances, navigation | Services, Data, Models |

Résumé des dépendances : `App → Services → Data → Models`.

## Rôles et autorisations

| Rôle | Accès |
| --- | --- |
| `Client` | Payer ses réservations, consulter ses soldes |
| `AgentAgence` | Tableau de bord, paiements et factures, validation des virements |
| `Administrateur` | Tout, plus la gestion des comptes et des rôles |

Les droits sont vérifiés à deux niveaux :

1. **Navigation** — l'attribut `[ExigeRole]` sur un ViewModel est contrôlé par `NavigationService`.
2. **Services** — `SessionUtilisateur.ExigerRole(...)` protège chaque opération sensible,
   indépendamment de l'interface.

## Fonctionnalités de cette branche

- Base de données complète : 13 entités, contraintes, index et précision des montants.
- Migration `InitialCreate` + jeu de données de démonstration.
- Authentification PBKDF2 (sel + 100 000 itérations, SHA-256), session partagée.
- Gestion des comptes et des rôles (création, changement de rôle, activation).
- Paiements : encaissement partiel ou total, contrôle du reste à payer, validation
  d'un virement en attente, annulation avec recalcul de la facture.
- Factures : génération automatique au premier paiement, TVA 19,25 %, suivi du solde.
- Statistiques : chiffre d'affaires, panier moyen, taux d'occupation, revenus mensuels,
  répartition par moyen de paiement, programmes les plus rentables.

Voir [diagrammes](diagrammes/mcd.md) et [rapport](rapport/rapport.md).
