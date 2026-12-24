# TAZKARA — Event Management & Ticketing Platform

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
![Status](https://img.shields.io/badge/Status-In%20Development-orange?style=for-the-badge)

## 1. Présentation du projet

**TAZKARA** est une plateforme web de gestion événementielle et de billetterie électronique développée avec ASP.NET Core MVC, C# et PostgreSQL.

Elle vise à centraliser la création, la publication et la gestion des événements, tout en permettant aux utilisateurs de réserver leurs billets en ligne et aux organisateurs de contrôler les accès aux événements.

Ce projet est réalisé dans le cadre d'une formation en ingénierie informatique.

## 2. Problématique

La gestion traditionnelle des événements présente plusieurs difficultés :

- Gestion manuelle des réservations.
- Risques de fraude et de duplication des billets.
- Difficultés de contrôle des accès.
- Manque de visibilité sur les ventes.
- Absence de centralisation des données.
- Gestion complexe des différents intervenants.

TAZKARA propose une solution numérique centralisée, sécurisée et évolutive pour répondre à ces problématiques.

## 3. Objectifs

- Digitaliser la gestion des événements.
- Simplifier le processus de réservation.
- Automatiser la génération des billets électroniques.
- Sécuriser l'authentification et les autorisations.
- Faciliter le contrôle des billets.
- Fournir des tableaux de bord adaptés aux différents utilisateurs.
- Garantir l'intégrité des données.

## 4. Fonctionnalités

### Administrateur

- Gestion des utilisateurs.
- Gestion des rôles et des permissions.
- Gestion des catégories.
- Supervision des événements.
- Consultation des statistiques globales.
- Administration de la plateforme.

### Organisateur

- Création et modification des événements.
- Gestion des types de billets.
- Configuration des tarifs et des capacités.
- Suivi des réservations et des ventes.
- Affectation des agents.
- Consultation des statistiques événementielles.

### Agent

- Consultation des événements assignés.
- Vérification des billets électroniques.
- Validation des QR codes.
- Contrôle des accès.
- Détection des billets déjà utilisés.

### Client

- Création d'un compte.
- Authentification sécurisée.
- Consultation des événements.
- Recherche et filtrage.
- Réservation de billets.
- Consultation de l'historique des réservations.
- Accès aux billets électroniques.
- Réception des notifications.

> Les fonctionnalités présentées constituent le périmètre fonctionnel cible du projet. Certaines sont encore en cours de développement.

## 5. Technologies utilisées

| Technologie | Utilisation |
|---|---|
| C# | Langage de programmation principal |
| .NET 10 | Environnement d'exécution |
| ASP.NET Core MVC | Framework web |
| Entity Framework Core | Mapping objet-relationnel |
| PostgreSQL | Base de données relationnelle |
| Npgsql | Connexion à PostgreSQL |
| ASP.NET Core Identity | Authentification et autorisation |
| Razor | Génération des vues |
| HTML5 | Structure des interfaces |
| CSS3 | Design et personnalisation |
| JavaScript | Interactivité |
| Git | Gestion des versions |
| GitHub | Collaboration et hébergement du code |
| Visual Studio Code | Environnement de développement |
| UML | Modélisation du système |

## 6. Architecture du projet

TAZKARA repose sur le modèle architectural **MVC — Model, View, Controller**, avec une séparation des responsabilités.

```text
Utilisateur
     |
     v
Views / Razor
     |
     v
Controllers
     |
     v
Services / Business Logic
     |
     v
Entity Framework Core
     |
     v
PostgreSQL
```

### Model

Représente les entités métier, les données et leurs relations.

### View

Assure la présentation des données et l'interaction avec les utilisateurs.

### Controller

Traite les requêtes HTTP et coordonne les opérations entre les différentes couches.

### Services

Regroupe progressivement la logique métier afin de faciliter la maintenance et la réutilisation du code.

### Data

Assure la communication avec PostgreSQL, la configuration des entités et la gestion des migrations.

## 7. Structure du projet

```text
Tazkara/
├── Areas/
├── Controllers/
├── Data/
│   ├── Migrations/
│   ├── ApplicationDbContext.cs
│   └── IdentitySeeder.cs
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── wwwroot/
├── Properties/
├── .gitignore
├── appsettings.json
├── Program.cs
├── Tazkara.csproj
└── README.md
```

## 8. Base de données

TAZKARA utilise PostgreSQL comme système de gestion de base de données relationnelle.

Le modèle de données cible comprend notamment :

- Utilisateurs
- Rôles
- Catégories
- Événements
- Types de billets
- Réservations
- Lignes de réservation
- Paiements
- Billets
- Validations des billets
- Affectations des agents
- Notifications

Entity Framework Core permet de gérer les relations, les contraintes et les migrations de la base de données.

## 9. Sécurité

La sécurité constitue un élément central du projet.

### Authentification

- ASP.NET Core Identity.
- Hachage sécurisé des mots de passe.
- Adresse email unique.
- Gestion des sessions d'authentification.

### Politique des mots de passe

Les mots de passe doivent contenir :

- Au minimum 12 caractères.
- Une lettre majuscule.
- Une lettre minuscule.
- Un chiffre.
- Un caractère spécial.

### Protection des comptes

- Verrouillage après cinq tentatives de connexion échouées.
- Durée de verrouillage de 15 minutes.
- Cookies HttpOnly.
- Cookies sécurisés via HTTPS.
- Politique SameSite.
- Expiration des cookies d'authentification après 60 minutes d'inactivité selon leur renouvellement.

### Contrôle des accès

Le système utilise le **RBAC — Role-Based Access Control**.

| Rôle | Responsabilité |
|---|---|
| Admin | Administration de la plateforme |
| Organizer | Gestion des événements |
| Agent | Contrôle des billets |
| Client | Consultation et réservation |

### Protection des informations sensibles

- Aucun mot de passe administrateur codé en dur dans les fichiers de configuration partagés.
- Identifiants de connexion chargés depuis la configuration locale.
- Exclusion des fichiers sensibles via `.gitignore`.
- Création de l'administrateur initial limitée à l'environnement de développement.

## 10. Installation et configuration

### Prérequis

- .NET SDK 10.0 ou compatible.
- PostgreSQL.
- Git.
- Visual Studio Code.
- Outils Entity Framework Core.

### Cloner le dépôt

```bash
git clone <URL_DU_DEPOT_GITHUB>
cd Tazkara
```

### Restaurer les dépendances

```bash
dotnet restore
```

### Configurer les secrets locaux

Initialiser les User Secrets si nécessaire :

```bash
dotnet user-secrets init
```

Configurer la connexion PostgreSQL :

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=tazkara_db;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
```

Configurer le compte administrateur de développement :

```bash
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com"
```

```bash
dotnet user-secrets set "BootstrapAdmin:Password" "YOUR_STRONG_PASSWORD"
```

Remplacer les valeurs d'exemple par les identifiants locaux appropriés.

Ne jamais publier les véritables identifiants sur GitHub.

### Configurer Entity Framework Core

Si l'outil EF Core n'est pas installé :

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

### Appliquer les migrations

```bash
dotnet ef database update
```

### Compiler le projet

```bash
dotnet build
```

### Lancer l'application

```bash
dotnet run
```

Ouvrir l'adresse localhost affichée dans le terminal.

## 11. Collaboration avec GitHub

Afin de faciliter le travail en équipe, chaque membre doit travailler sur une branche dédiée.

### Créer une branche

```bash
git switch -c feature/nom-fonctionnalite
```

### Enregistrer les modifications

```bash
git add .
git commit -m "feat: description de la fonctionnalite"
```

### Publier la branche

```bash
git push -u origin feature/nom-fonctionnalite
```

Une Pull Request doit ensuite être créée afin de vérifier les modifications avant leur intégration dans la branche principale.

### Convention des commits

| Préfixe | Signification |
|---|---|
| feat | Nouvelle fonctionnalité |
| fix | Correction d'un bug |
| docs | Documentation |
| style | Modification visuelle |
| refactor | Restructuration du code |
| test | Ajout ou modification de tests |
| chore | Maintenance du projet |
| security | Amélioration de la sécurité |

## 12. Roadmap

- [x] Analyse des besoins
- [x] Initialisation du projet ASP.NET Core MVC
- [x] Configuration de PostgreSQL
- [x] Configuration d'Entity Framework Core
- [x] Création des migrations initiales
- [x] Configuration d'ASP.NET Core Identity
- [x] Définition des rôles
- [x] Configuration des politiques de sécurité
- [x] Compilation initiale
- [ ] Finalisation des interfaces utilisateur
- [ ] Gestion complète des événements
- [ ] Gestion des catégories
- [ ] Système de réservation
- [ ] Gestion des paiements
- [ ] Génération des billets électroniques
- [ ] Génération des QR codes
- [ ] Validation des billets
- [ ] Système de notifications
- [ ] Tableaux de bord
- [ ] Tests fonctionnels
- [ ] Tests de sécurité
- [ ] Documentation finale
- [ ] Déploiement

## 13. Perspectives d'amélioration

- Authentification multifacteur (MFA).
- Intégration d'une passerelle de paiement.
- Notifications par email.
- Export des rapports en PDF.
- API REST.
- Application mobile.
- Journalisation des opérations sensibles.
- Intégration continue avec GitHub Actions.
- Conteneurisation avec Docker.

## 14. Équipe de développement

Projet réalisé par une équipe d'étudiants en ingénierie informatique.

Les contributions sont organisées autour du développement backend, du frontend, de la base de données, de la sécurité et des tests.

## 15. Statut du projet

**En cours de développement — In Development**

Projet académique réalisé durant l'année universitaire 2026–2027.

---

**TAZKARA — Simplifying events. Securing experiences.**