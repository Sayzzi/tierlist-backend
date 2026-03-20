# tierlist-backend

API REST de l'application **Tier List** — gère les utilisateurs, les éléments (films, séries, jeux vidéo) et les tier lists avec authentification JWT.

Repo frontend associé : [tierlist-frontend](https://github.com/Sayzzi/tierlist-frontend)

---

## Stack

| Outil                      | Version |
|----------------------------|---------|
| .NET                       | 9.0     |
| ASP.NET Core               | 9.0     |
| Entity Framework Core      | 9.0     |
| SQL Server                 | 2022    |
| Swagger / OpenAPI          | 7.2     |
| JWT Bearer Authentication  | 9.0     |

---

## Structure du projet

```
backend/
├── backend.sln
├── API/                          # Couche présentation
│   ├── Program.cs                # Configuration des services et middlewares
│   ├── appsettings.json          # Connexion DB, clé JWT, CORS
│   ├── Controllers/
│   │   ├── UsersController.cs        # Login / logout / liste utilisateurs
│   │   ├── ElementsController.cs     # CRUD éléments
│   │   ├── TierListController.cs     # CRUD tier lists
│   │   └── ManageTierListController.cs # Gestion des éléments d'une tier list
│   ├── DTOs/
│   │   ├── Auth/
│   │   ├── User/
│   │   ├── Element/
│   │   ├── TierList/
│   │   └── TierListElement/
│   └── Service/
│       └── JwtService.cs         # Génération des tokens JWT
├── Domain/                       # Couche domaine
│   └── Entities/
│       ├── User.cs
│       ├── Element.cs
│       ├── TierList.cs
│       └── TierListElement.cs
└── Infrastructure/               # Couche accès aux données
    ├── Data/
    │   └── AppDbContext.cs       # DbContext EF Core
    ├── Users/
    ├── Elements/
    ├── TierLists/
    └── TierListElements/
```

---

## Endpoints API

### Utilisateurs

| Méthode | Route               | Auth | Description                        |
|---------|---------------------|:----:|------------------------------------|
| GET     | `/api/users`        |      | Liste de tous les utilisateurs     |
| POST    | `/api/users/login`  |      | Connexion — génère un JWT en cookie|
| POST    | `/api/users/logout` |      | Déconnexion — supprime le cookie   |

### Éléments

| Méthode | Route           | Auth | Description               |
|---------|-----------------|:----:|---------------------------|
| GET     | `/api/elements` |      | Liste de tous les éléments|
| POST    | `/api/elements` | JWT  | Créer un élément          |

### Tier Lists

| Méthode | Route                | Auth | Description                              |
|---------|----------------------|:----:|------------------------------------------|
| GET     | `/api/tierlist`      |      | Toutes les tier lists                    |
| GET     | `/api/tierlist/{id}` |      | Une tier list spécifique                 |
| POST    | `/api/tierlist`      | JWT  | Créer une tier list                      |
| DELETE  | `/api/tierlist/{id}` | JWT  | Supprimer (propriétaire uniquement)      |

### Gestion des éléments d'une tier list

| Méthode | Route                                              | Auth | Description                        |
|---------|----------------------------------------------------|:----:|------------------------------------|
| GET     | `/api/managetierlist/{tierListId}`                 | JWT  | Éléments d'une tier list           |
| POST    | `/api/managetierlist/{tierListId}`                 | JWT  | Ajouter un élément                 |
| PUT     | `/api/managetierlist/{tierListId}/{elementId}`     | JWT  | Changer le tier d'un élément       |
| DELETE  | `/api/managetierlist/{tierListId}/{elementId}`     | JWT  | Retirer un élément de la tier list |

---

## Architecture

Le projet suit une architecture **3 couches** :

- **Domain** : entités métier pures, sans dépendances externes
- **Infrastructure** : implémentation du pattern Repository avec EF Core et SQL Server
- **API** : controllers REST, DTOs, authentification JWT, configuration CORS

L'injection de dépendances est configurée dans `Program.cs`. Les repositories sont enregistrés en `Scoped`.

---

## Authentification

- L'utilisateur sélectionne son nom dans un dropdown (sans mot de passe)
- Le backend génère un **JWT** (durée : 60 min) et le place dans un **cookie HttpOnly** nommé `jwt`
- Les requêtes protégées lisent automatiquement le token depuis le cookie
- CORS configuré pour accepter `http://localhost:4200` avec `AllowCredentials`

---

## Base de données

### Schéma

```
Users          → Id, Nom, Prenom
Element        → Id, Nom_Element, Categorie (Film | Série | Jeu vidéo)
TierList       → Id, Nom_TierList, IdUtilisateur (FK → Users)
TierListElement → Id, TierListId (FK), ElementId (FK), Tier
```

### Données de départ

Le script `../db/init.sql` insère :
- 3 utilisateurs : Alice Durand, Benoît Martin, Chloé Lefèvre
- 6 éléments : Inception, Dune, The Witcher, Arcane, Zelda BOTW, Elden Ring
- 2 tier lists d'exemple avec des éléments classés

---

## Installation et lancement

### Prérequis

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local ou Docker)

### Lancer SQL Server via Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=yourStrong(!)Password" \
  -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### Appliquer le schéma

```bash
sqlcmd -S localhost,1433 -U SA -P "yourStrong(!)Password" -i ../db/init.sql
```

### Lancer l'API

```bash
dotnet restore
dotnet run --project API
# API disponible sur http://localhost:5129
# Swagger   : http://localhost:5129/swagger
```

---

## Configuration

Fichier : `API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=TierlistDB;User Id=SA;Password=yourStrong(!)Password;TrustServerCertificate=true"
  },
  "Jwt": {
    "Key": "<clé secrète 64 caractères>",
    "Issuer": "backend",
    "Audience": "frontend",
    "ExpireMinutes": 60
  }
}
```

> Ne jamais commiter `appsettings.json` avec de vraies credentials. Utiliser `appsettings.Development.json` ou des variables d'environnement en production.
