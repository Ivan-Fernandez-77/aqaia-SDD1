using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EventPass.Api.IntegrationTests;

public sealed class HealthAndCatalogueContractTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthAndCatalogueContractTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthEndpointReturnsHealthy()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CatalogueEndpointReturnsThreeActivities()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/catalogue");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using var stream = await response.Content.ReadAsStreamAsync();
        using var document = await JsonDocument.ParseAsync(stream);
        Assert.Equal(3, document.RootElement.GetArrayLength());
    }

    [Fact]
    public async Task OpenApiContractContainsFoundationPaths()
    {
        var contractPath = FindRepositoryFile(
            "specs/001-technical-foundation/contracts/foundation.openapi.yaml");
        var contract = await File.ReadAllTextAsync(contractPath);

        Assert.Contains("/health:", contract);
        Assert.Contains("/api/catalogue:", contract);
        Assert.Contains("FoundationCatalogue", contract);
    }

    private static string FindRepositoryFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Repository contract file not found.", relativePath);
    }
}
