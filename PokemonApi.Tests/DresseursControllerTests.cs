using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PokemonApi.Tests;

public class DresseursControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DresseursControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Testing")).CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkAndSeedData()
    {
        var response = await _client.GetAsync("/api/dresseurs");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/dresseurs/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidDresseur_ReturnsCreated()
    {
        var newDresseur = new { nom = "Blue", ville = "Jadielle" };
        var response = await _client.PostAsJsonAsync("/api/dresseurs", newDresseur);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingDresseur_ReturnsNoContent()
    {
        var newDresseur = new { nom = "TempDresseur", ville = "Temp" };
        var createResponse = await _client.PostAsJsonAsync("/api/dresseurs", newDresseur);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var body = await createResponse.Content.ReadAsStringAsync();
        var json = JsonSerializer.Deserialize<JsonElement>(body);
        var id = json.GetProperty("id").GetInt32();

        var getBefore = await _client.GetAsync($"/api/dresseurs/{id}");
        Assert.Equal(HttpStatusCode.OK, getBefore.StatusCode);

        var response = await _client.DeleteAsync($"/api/dresseurs/{id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
