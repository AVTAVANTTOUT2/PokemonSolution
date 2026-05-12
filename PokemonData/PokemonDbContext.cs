using Microsoft.EntityFrameworkCore;
using PokemonData.Models;

namespace PokemonData;

public class PokemonDbContext : DbContext
{
    public DbSet<Dresseur> Dresseurs => Set<Dresseur>();
    public DbSet<Pokemon> Pokemons => Set<Pokemon>();

    public PokemonDbContext(DbContextOptions<PokemonDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pokemon>()
            .HasOne(p => p.Dresseur)
            .WithMany(d => d.Pokemons)
            .HasForeignKey(p => p.DresseurId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Dresseur>().HasData(
            new Dresseur { Id = 1, Nom = "Sacha", Ville = "Bourg Palette" },
            new Dresseur { Id = 2, Nom = "Ondine", Ville = "Azuria" },
            new Dresseur { Id = 3, Nom = "Pierre", Ville = "Argenta" }
        );

        modelBuilder.Entity<Pokemon>().HasData(
            new Pokemon { Id = 1, Nom = "Pikachu", Type = "Électrik", Niveau = 42, DresseurId = 1 },
            new Pokemon { Id = 2, Nom = "Dracaufeu", Type = "Feu", Niveau = 50, DresseurId = 1 },
            new Pokemon { Id = 3, Nom = "Stari", Type = "Eau", Niveau = 35, DresseurId = 2 },
            new Pokemon { Id = 4, Nom = "Psykokwak", Type = "Eau", Niveau = 28, DresseurId = 2 },
            new Pokemon { Id = 5, Nom = "Onix", Type = "Roche", Niveau = 40, DresseurId = 3 }
        );
    }
}
