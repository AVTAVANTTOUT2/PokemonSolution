using System.Net.Http.Json;
using System.Text.Json;

// ═══════════════════════════════════════════════════════
//  SCÉNARIOS D'APPELS API — PokemonApi
//  Lancer l'API d'abord : dotnet run --project PokemonApi
//  Puis lancer ce projet : dotnet run --project PokemonApiTests
// ═══════════════════════════════════════════════════════

var baseUrl = "http://localhost:5000"; // Même port que Properties/launchSettings.json (profil http)
using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };

Console.WriteLine("══════════════════════════════════════════");
Console.WriteLine("  SCÉNARIOS D'APPELS API — PokemonApi");
Console.WriteLine("══════════════════════════════════════════\n");

// ── 1. GET /api/dresseurs — Lister tous les dresseurs ──
Console.WriteLine("▶ TEST 1 : GET /api/dresseurs (liste tous les dresseurs)");
var response = await client.GetAsync("/api/dresseurs");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
var body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body (extrait): {body[..Math.Min(200, body.Length)]}...\n");

// ── 2. GET /api/dresseurs/1 — Un dresseur par Id ──
Console.WriteLine("▶ TEST 2 : GET /api/dresseurs/1 (dresseur par Id)");
response = await client.GetAsync("/api/dresseurs/1");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body: {body[..Math.Min(300, body.Length)]}\n");

// ── 3. POST /api/dresseurs — Créer un dresseur ──
Console.WriteLine("▶ TEST 3 : POST /api/dresseurs (créer un dresseur)");
var newDresseur = new { nom = "Régis", ville = "Bourg Palette" };
response = await client.PostAsJsonAsync("/api/dresseurs", newDresseur);
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body: {body}\n");

// Récupérer l'Id du dresseur créé
var createdDresseur = JsonSerializer.Deserialize<JsonElement>(body);
var newDresseurId = createdDresseur.GetProperty("id").GetInt32();

// ── 4. PUT /api/dresseurs/{id} — Modifier un dresseur ──
Console.WriteLine($"▶ TEST 4 : PUT /api/dresseurs/{newDresseurId} (modifier le dresseur)");
var updatedDresseur = new { id = newDresseurId, nom = "Régis Chen", ville = "Bourg Palette" };
response = await client.PutAsJsonAsync($"/api/dresseurs/{newDresseurId}", updatedDresseur);
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}\n");

// ── 5. GET /api/pokemons — Lister tous les pokémon ──
Console.WriteLine("▶ TEST 5 : GET /api/pokemons (liste tous les pokémon)");
response = await client.GetAsync("/api/pokemons");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body (extrait): {body[..Math.Min(200, body.Length)]}...\n");

// ── 6. POST /api/pokemons — Ajouter un pokémon ──
Console.WriteLine($"▶ TEST 6 : POST /api/pokemons (ajouter Évoli au dresseur {newDresseurId})");
var newPokemon = new { nom = "Évoli", type = "Normal", niveau = 25, dresseurId = newDresseurId };
response = await client.PostAsJsonAsync("/api/pokemons", newPokemon);
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body: {body}\n");

var createdPokemon = JsonSerializer.Deserialize<JsonElement>(body);
var newPokemonId = createdPokemon.GetProperty("id").GetInt32();

// ── 7. GET /api/pokemons/{id} — Un pokémon par Id ──
Console.WriteLine($"▶ TEST 7 : GET /api/pokemons/{newPokemonId} (pokémon par Id)");
response = await client.GetAsync($"/api/pokemons/{newPokemonId}");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body: {body}\n");

// ── 8. GET /api/pokemons/dresseur/{id} — Pokémon d'un dresseur ──
Console.WriteLine("▶ TEST 8 : GET /api/pokemons/dresseur/1 (pokémon de Sacha)");
response = await client.GetAsync("/api/pokemons/dresseur/1");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}");
body = await response.Content.ReadAsStringAsync();
Console.WriteLine($"  Body: {body}\n");

// ── 9. PUT /api/pokemons/{id} — Modifier un pokémon ──
Console.WriteLine($"▶ TEST 9 : PUT /api/pokemons/{newPokemonId} (level up Évoli)");
var updatedPokemon = new { id = newPokemonId, nom = "Évoli", type = "Normal", niveau = 30, dresseurId = newDresseurId };
response = await client.PutAsJsonAsync($"/api/pokemons/{newPokemonId}", updatedPokemon);
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}\n");

// ── 10. DELETE /api/pokemons/{id} — Supprimer un pokémon ──
Console.WriteLine($"▶ TEST 10 : DELETE /api/pokemons/{newPokemonId} (supprimer Évoli)");
response = await client.DeleteAsync($"/api/pokemons/{newPokemonId}");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}\n");

// ── 11. DELETE /api/dresseurs/{id} — Supprimer un dresseur (cascade) ──
Console.WriteLine($"▶ TEST 11 : DELETE /api/dresseurs/{newDresseurId} (supprimer Régis + cascade)");
response = await client.DeleteAsync($"/api/dresseurs/{newDresseurId}");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}\n");

// ── 12. GET /api/dresseurs/999 — Test 404 Not Found ──
Console.WriteLine("▶ TEST 12 : GET /api/dresseurs/999 (test 404)");
response = await client.GetAsync("/api/dresseurs/999");
Console.WriteLine($"  Status: {(int)response.StatusCode} {response.StatusCode}\n");

Console.WriteLine("══════════════════════════════════════════");
Console.WriteLine("  ✅ Tous les scénarios exécutés !");
Console.WriteLine("══════════════════════════════════════════");
