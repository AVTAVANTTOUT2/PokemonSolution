namespace PokemonData.Models;

public class Dresseur
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public string? Ville { get; set; }
    public List<Pokemon> Pokemons { get; set; } = [];
}
