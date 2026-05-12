# PokemonSolution — Tutorial Entity Framework Core + SQLite

## Prérequis

- **.NET SDK 10.0** (sur cet environnement les templates `dotnet new` ne proposent que `net10.0` ; le sujet BTS mentionnait `net8.0` si le SDK 10 n’est pas installé).
- **dotnet-ef CLI** : `dotnet tool install --global dotnet-ef`
- Package **Swashbuckle.AspNetCore** ajouté au projet API (avec .NET 10, le template Web API n’expose plus `AddSwaggerGen` sans ce package).

## Lancer l’API

```bash
cd PokemonSolution
dotnet ef database update --project PokemonData --startup-project PokemonApi
dotnet run --project PokemonApi
```

L’API écoute sur **`http://localhost:5000`** (profil `http` dans `Properties/launchSettings.json`).  
Swagger : **`/swagger`**.

## Scénarios d’appels API

Dans un **second** terminal, avec l’API déjà démarrée :

```bash
dotnet run --project PokemonApiTests
```

12 scénarios couvrant les routes GET, POST, PUT, DELETE sur Dresseurs et Pokemons.

## Tests unitaires (challenge)

```bash
dotnet test --project PokemonApi.Tests
```

Les tests utilisent **`ASPNETCORE_ENVIRONMENT=Testing`** : SQLite est remplacé par une base **InMemory** nommée de façon fixe (`PokemonIntegrationTests`) pour que tous les `HttpClient` partagent les mêmes données. Au démarrage, `Program.cs` appelle `Migrate()` seulement si la base est relationnelle, sinon `EnsureCreated()`. Le fichier `AssemblyInfo.cs` désactive la parallélisation xUnit pour limiter les effets de bord.

### Ajustements API / modèle (compatibilité JSON)

- **POST/PUT Pokémon** : propriété de navigation `Dresseur?` (nullable) et `[Bind(...)]` sur les actions pour accepter un corps JSON `{ "nom", "type", "niveau", "dresseurId" }` sans objet `dresseur` imbriqué (sinon erreur de validation « The Dresseur field is required »).
- **DELETE** : utilisation de `FirstOrDefaultAsync` plutôt que `FindAsync` pour une suppression fiable avec le provider InMemory dans les scénarios de test.

## Routes disponibles

| Verbe  | Route                               | Description                   |
|--------|-------------------------------------|-------------------------------|
| GET    | /api/dresseurs                      | Lister les dresseurs          |
| GET    | /api/dresseurs/{id}                 | Dresseur par Id               |
| POST   | /api/dresseurs                      | Créer un dresseur             |
| PUT    | /api/dresseurs/{id}                 | Modifier un dresseur          |
| DELETE | /api/dresseurs/{id}                 | Supprimer (cascade Pokémon)   |
| GET    | /api/pokemons                       | Lister les Pokémon            |
| GET    | /api/pokemons/{id}                  | Pokémon par Id                |
| GET    | /api/pokemons/dresseur/{dresseurId} | Pokémon d’un dresseur         |
| POST   | /api/pokemons                       | Ajouter un Pokémon            |
| PUT    | /api/pokemons/{id}                  | Modifier un Pokémon           |
| DELETE | /api/pokemons/{id}                  | Supprimer un Pokémon          |

## Dépôt GitHub

Dépôt **public** : [https://github.com/AVTAVANTTOUT2/PokemonSolution](https://github.com/AVTAVANTTOUT2/PokemonSolution)

```bash
git clone https://github.com/AVTAVANTTOUT2/PokemonSolution.git
```

## Auteur

Elias GABER — BTS SIO SLAM
