# amine_saoudi — Portail Bancaire ASP.NET Core MVC

## Prérequis
- Visual Studio 2022+
- .NET 8 SDK
- SQL Server / LocalDB (inclus avec Visual Studio)

## Démarrage rapide

### 1. Ouvrir le projet
Double-clique sur `amine_saoudi.sln` pour ouvrir dans Visual Studio.

### 2. Appliquer la migration (créer la base de données)
Dans la **Console du Gestionnaire de Package** (Outils → Gestionnaire de package NuGet → Console du Gestionnaire de package) :

```powershell
Add-Migration InitialCreate
Update-Database
```

### 3. Lancer l'application
Appuie sur **F5** ou clique sur ▶ Démarrer.

---

## Architecture N-Tiers

```
amine_saoudi/
├── Models/          → Entités : Client, Compte
├── Data/            → AppDbContext (Entity Framework)
├── DAL/             → ICompte (interface) + CompteDao (implémentation)
├── Controllers/     → ClientController, CompteController, HomeController
└── Views/           → Vues Razor (Client, Compte, Home)
```

## Fonctionnalités
| Route | Description |
|---|---|
| `/` | Page d'accueil |
| `/Client` | Lister tous les clients |
| `/Client/Create` | Ajouter un client |
| `/Compte/Create` | Ajouter un compte pour un client |
| `/Compte/Solde?id=X` | Consulter le solde d'un compte |
| `/Compte/ParClient?idClient=X` | Comptes d'un client |

## Chaîne de connexion
Dans `appsettings.json`, par défaut :
```
Server=(localdb)\mssqllocaldb;Database=amine_saoudi;Trusted_Connection=True
```
Modifie si tu utilises SQL Server Express ou une autre instance.
