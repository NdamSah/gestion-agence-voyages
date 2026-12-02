# Architecture applicative

```mermaid
flowchart TB
    subgraph Presentation["Vroum.App (WPF, MVVM)"]
        Vues["Views\nLoginWindow, PaiementView,\nGestionUtilisateursView,\nPaiementsFacturesView,\nTableauDeBordView"]
        VMs["ViewModels\n(état + commandes)"]
        Nav["NavigationService\n+ [ExigeRole]"]
        DI["App.xaml.cs\ninjection de dépendances"]
    end

    subgraph Metier["Vroum.Services"]
        Session["SessionUtilisateur"]
        Auth["AuthentificationService"]
        Users["UtilisateurService"]
        Paiement["PaiementService"]
        Stats["StatistiqueService"]
    end

    subgraph Donnees["Vroum.Data"]
        Ctx["VroumDbContext"]
        Config["Configurations EF"]
        Mig["Migrations"]
        Seed["Seed / HachageMotDePasse"]
    end

    subgraph Domaine["Vroum.Models"]
        Ent["Entities"]
        Enums["Enums"]
    end

    SQL[("SQL Server\nVroumDb")]

    Vues --> VMs
    VMs --> Nav
    VMs --> Session
    VMs --> Auth
    VMs --> Users
    VMs --> Paiement
    VMs --> Stats
    DI --> VMs

    Auth --> Ctx
    Users --> Ctx
    Paiement --> Ctx
    Stats --> Ctx

    Ctx --> Config
    Mig --> Ctx
    Seed --> Ctx
    Ctx --> Ent
    Ctx --> Enums
    Ctx --> SQL
```

## Cycle d'une opération

1. La vue déclenche une `ICommand` du ViewModel.
2. Le ViewModel appelle un service (`Vroum.Services`) ; il ne parle jamais directement à SQL Server.
3. Le service contrôle les droits via `SessionUtilisateur`, applique les règles métier
   (montant ≤ reste à payer, réservation non annulée, etc.) puis utilise
   `IDbContextFactory<VroumDbContext>` — un contexte court par opération.
4. Le ViewModel expose le résultat à la vue par notification de propriété.

## Démarrage

```mermaid
sequenceDiagram
    participant App
    participant DI as Conteneur DI
    participant DB as VroumDbContext
    participant Login as LoginWindow

    App->>DI: ConstruireConteneur(configuration)
    App->>DB: MigrateAsync() puis SeedAsync()
    App->>Login: AfficherConnexion()
    Login->>Auth: ConnecterAsync(email, mot de passe)
    Auth->>DB: vérifier l'empreinte PBKDF2
    Auth-->>Login: SessionUtilisateur.OuvrirSession()
    Login->>App: ConnexionReussie
    App->>MainWindow: menu filtré selon le rôle
```
