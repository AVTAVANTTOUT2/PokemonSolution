using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace PokemonApi.Tests;

public class PokemonsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PokemonsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Testing")).CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/pokemons");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithInvalidDresseur_ReturnsBadRequest()
    {
        var pokemon = new { nom = "Mewtwo", type = "Psy", niveau = 70, dresseurId = 999 };
        var response = await _client.PostAsJsonAsync("/api/pokemons", pokemon);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetByDresseur_InvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/pokemons/dresseur/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
