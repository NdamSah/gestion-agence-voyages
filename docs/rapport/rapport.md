# Rapport — Base de données, rôles, paiements et statistiques

Branche : `feat/noukam-bd-roles-stats-paiement`

## 1. Objectif

Mettre en place le socle technique de l'application Vroum : le modèle de données
partagé par tous les membres du groupe, la gestion des rôles, le module de paiement /
facturation et les statistiques de gestion.

## 2. Modèle de données

Le modèle couvre l'ensemble du domaine de l'agence de voyages afin que les autres
branches s'appuient sur des entités déjà définies :

- **Agence** et **Programme** (catalogue), **Transport** et **Place** ;
- **Utilisateur**, **Client** et **Notification** ;
- **Reservation**, **Paiement** et **Facture** ;
- **Vehicule**, **LocationVehicule** et **Document**.

Points techniques :

- clés primaires entières, clés étrangères explicites, index uniques sur les
  références lisibles (`Email`, `Reference`, `Code`, `Numero`, `Immatriculation`) ;
- montants en `decimal(12,2)` (taux de TVA en `decimal(5,2)`) ;
- énumérations persistées en chaînes pour la lisibilité ;
- suppressions contrôlées : `Cascade` pour les dépendances fortes (programme → places),
  `Restrict` pour les documents comptables (paiements, factures), `SetNull` pour les
  rattachements facultatifs ;
- 13 configurations `IEntityTypeConfiguration` séparées, chargées par
  `ApplyConfigurationsFromAssembly` ;
- migration `InitialCreate` versionnée dans `Vroum.Data/Migrations` ;
- jeu de données initial : 1 agence, 3 comptes (un par rôle), 2 programmes, 35 places,
  2 véhicules, 1 réservation facturée avec acompte.

## 3. Sécurité et rôles

- Mots de passe hachés en PBKDF2 / SHA-256, 100 000 itérations, sel aléatoire de 16 octets,
  comparaison à temps constant (`CryptographicOperations.FixedTimeEquals`).
- Aucun mot de passe en clair n'est stocké ni journalisé.
- Trois rôles : `Client`, `AgentAgence`, `Administrateur`.
- Double contrôle des droits : attribut `[ExigeRole]` vérifié par le `NavigationService`
  (interface) et `SessionUtilisateur.ExigerRole` (services), afin qu'un appel direct
  au service reste protégé.
- Un compte désactivé ne peut plus se connecter ; un administrateur ne peut pas
  désactiver son propre compte ni changer son propre rôle.

## 4. Paiements et factures

Règles implémentées dans `PaiementService` :

| Règle | Comportement |
| --- | --- |
| Montant positif | rejet si ≤ 0 |
| Réservation payée | rejet si le reste à payer est nul |
| Dépassement | rejet si le montant dépasse le reste à payer |
| Réservation annulée | paiement refusé |
| Propriété | un client ne peut payer que ses propres réservations |
| Virement | enregistré `EnAttente` puis validé par un agent |
| Facture | générée automatiquement au premier paiement, TVA 19,25 % |
| Solde | facture `Payee` si soldée, sinon `PartiellementPayee` |
| Annulation | statut `Annule`, motif conservé, facture recalculée |

## 5. Statistiques

`StatistiqueService` produit, pour une période choisie :

- chiffre d'affaires encaissé (paiements validés uniquement) et panier moyen ;
- nombre de réservations créées ;
- taux d'occupation global des places ;
- revenus mois par mois ;
- répartition par moyen de paiement (montant et nombre) ;
- classement des cinq programmes les plus rentables.

## 6. Interface

Application WPF en MVVM, injection de dépendances via `Microsoft.Extensions.DependencyInjection` :

- `LoginWindow` — fenêtre de connexion commune aux trois rôles ;
- `MainWindow` — coquille avec menu adapté au rôle ;
- `PaiementView` — paiement d'une réservation (client) ;
- `PaiementsFacturesView` — suivi, validation et annulation (agent / administrateur) ;
- `TableauDeBordView` — indicateurs et classements ;
- `GestionUtilisateursView` — comptes et rôles (administrateur).

La navigation associe un ViewModel à sa vue par convention de nommage
(`ViewModels.Agence.TableauDeBordViewModel` → `Views.Agence.TableauDeBordView`).

## 7. Limites connues et suites

- Pas de tests automatisés dans cette branche.
- L'export PDF des factures et l'envoi d'emails ne sont pas traités ici.
- Les modules réservations / places, catalogue et location de véhicules sont
  implémentés dans leurs branches respectives, sur les entités fournies ici.
