namespace PokemonData.Models;

public class Pokemon
{
    public int Id { get; set; }
    public required string Nom { get; set; }
    public required string Type { get; set; }
    public int Niveau { get; set; } = 1;
    public int DresseurId { get; set; }
    public Dresseur? Dresseur { get; set; }
}
