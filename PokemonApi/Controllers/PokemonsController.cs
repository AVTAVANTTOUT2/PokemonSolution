using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PokemonData;
using PokemonData.Models;

namespace PokemonApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PokemonsController : ControllerBase
{
    private readonly PokemonDbContext _context;
    public PokemonsController(PokemonDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<Pokemon>>> GetAll()
        => await _context.Pokemons.Include(p => p.Dresseur).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Pokemon>> GetById(int id)
    {
        var pokemon = await _context.Pokemons.Include(p => p.Dresseur).FirstOrDefaultAsync(p => p.Id == id);
        return pokemon is null ? NotFound() : pokemon;
    }

    [HttpGet("dresseur/{dresseurId}")]
    public async Task<ActionResult<List<Pokemon>>> GetByDresseur(int dresseurId)
    {
        if (!await _context.Dresseurs.AnyAsync(d => d.Id == dresseurId))
            return NotFound("Dresseur introuvable.");
        return await _context.Pokemons.Where(p => p.DresseurId == dresseurId).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Pokemon>> Create([Bind(nameof(Pokemon.Nom), nameof(Pokemon.Type), nameof(Pokemon.Niveau), nameof(Pokemon.DresseurId))] Pokemon pokemon)
    {
        if (!await _context.Dresseurs.AnyAsync(d => d.Id == pokemon.DresseurId))
            return BadRequest("Le dresseur spécifié n'existe pas.");
        _context.Pokemons.Add(pokemon);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = pokemon.Id }, pokemon);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [Bind(nameof(Pokemon.Id), nameof(Pokemon.Nom), nameof(Pokemon.Type), nameof(Pokemon.Niveau), nameof(Pokemon.DresseurId))] Pokemon pokemon)
    {
        if (id != pokemon.Id) return BadRequest("L'id de l'URL ne correspond pas à l'id du body.");
        if (!await _context.Dresseurs.AnyAsync(d => d.Id == pokemon.DresseurId))
            return BadRequest("Le dresseur spécifié n'existe pas.");
        _context.Entry(pokemon).State = EntityState.Modified;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Pokemons.AnyAsync(p => p.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pokemon = await _context.Pokemons.FirstOrDefaultAsync(p => p.Id == id);
        if (pokemon is null) return NotFound();
        _context.Pokemons.Remove(pokemon);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
