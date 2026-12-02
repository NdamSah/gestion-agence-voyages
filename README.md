# gestion-agence-voyages
GESTION D'AGENCE DE VOYAGES ET LOCATION DE VEHICULES (C# / .NET)
================================================================

Application desktop de gestion d'agence de voyages et de location automobile developpee en C# (.NET WinForms) comprenant un Espace Client et un Espace Agence.

----------------------------------------------------------------
FONCTIONNALITES PRINCIPALES
----------------------------------------------------------------

1. ESPACE CLIENT
- Authentification et Profil : Inscription, connexion securisee et mise a jour des informations personnelles.
- Catalogue et Recherche : Consultation des voyages et forfaits avec filtres (destination, date, prix, duree).
- Reservation : Choix du voyage, selection du nombre de voyageurs et saisie de leurs informations.
- Paiement et Facturation : Paiement simule avec generation automatique de recu / facture.
- Suivi des reservations : Historique complet, modification et annulation.
- Itineraire et Documents : Consultation et telechargement des billets, confirmations et programmes detailles.
- Location de voiture : Reservation de vehicules disponibles pour le sejour.
- Notifications : Alertes de confirmation, changements de programme et rappels de depart.

2. ESPACE AGENCE
- Gestion des voyages : Creation, modification et suppression des offres (programme jour par jour, tarifs, places disponibles, dates de depart).
- Composantes du voyage : Parametrage des moyens de transport (vol, bus, train).
- Gestion des reservations : Validation, annulation et generation de la liste des voyageurs par depart.
- Gestion des clients : Base clients et historique des dossiers.
- Gestion de la location de vehicules : Gestion du parc automobile, disponibilites et locations.
- Paiements et Facturation : Suivi financier des encaissements et factures.
- Tableau de bord : Statistiques en temps reel (reservations, chiffre d'affaires, voyages les plus demandes).
- Utilisateurs et Roles : Gestion des acces securises (Administrateur, Agent, Comptable).

----------------------------------------------------------------
EQUIPE, REPARTITION DES TACHES ET BRANCHES GIT
----------------------------------------------------------------

Chaque membre travaille exclusivement sur sa branche dediee avant toute fusion (Pull Request) vers main :

1. NOUKAM
- Branche Git : feat/noukam-bd-roles-stats-paiement
- Diagramme UML : Diagramme de classes
- Modules : Base de donnees (agence_voyage_db), gestion des utilisateurs et roles, tableau de bord, paiement simule et facturation.

2. ETOUNDI
- Branche Git : feat/etoundi-reservations-places-suivi
- Diagramme UML : Diagramme de cas d'utilisation
- Modules : Reservation de voyage, gestion des places disponibles, suivi client et validation/annulation agence.

3. NDAM
- Branche Git : feat/ndam-catalogue-programmes-transport
- Diagramme UML : Diagramme d'objets
- Modules : Consultation et filtres avances, gestion des voyages (programme jour par jour) et moyens de transport.

4. MOUSTAPHA
- Branche Git : feat/moustapha-location-voiture-documents
- Diagramme UML : Diagramme de communication
- Modules : Location de voiture (client et parc agence), itineraire et documents de voyage.

5. BEVOLO
- Branche Git : feat/bevolo-comptes-clients-notifications
- Diagramme UML : Diagramme de cas d'utilisation
- Modules : Inscription/connexion/profil client, gestion de la base clients et systeme de notifications.

----------------------------------------------------------------
TECHNOLOGIES ET BASE DE DONNEES
----------------------------------------------------------------

- Langage et Framework : C# (.NET WinForms)
- IDE recommande : Visual Studio Community
- Nom de la base de donnees : agence_voyage_db
