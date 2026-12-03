using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace EBDConecta.IntegrationTests;

public sealed class ApiIntegrationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = null,
                    ["Redis:ConnectionString"] = null,
                    ["Seq:ServerUrl"] = null,
                    ["Jwt:SigningKey"] = "integration-test-key-at-least-32-characters",
                    ["Jwt:Issuer"] = "http://localhost:8080",
                    ["Jwt:Audience"] = "ebd-conecta-pwa"
                });
            });
        });
    }

    [Fact]
    public async Task SwaggerDocument_ShouldBeAvailable()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task HealthEndpoint_ShouldBeAvailable()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/health");

        Assert.True(
            response.StatusCode is System.Net.HttpStatusCode.OK
                or System.Net.HttpStatusCode.ServiceUnavailable,
            "O health deve responder 200 ou 503 sem falhar como endpoint indisponível.");
    }

    [Fact]
    public async Task MetaEndpoint_ShouldBePublic()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/meta");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task MetaEndpoint_ShouldAcceptCompleteMetadata()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Correlation-Id", Guid.NewGuid().ToString());
        client.DefaultRequestHeaders.Add("X-Device-Id", Guid.NewGuid().ToString());
        client.DefaultRequestHeaders.Add("X-Client-Version", "1.0.0");
        client.DefaultRequestHeaders.Add("X-Platform", "web");

        var response = await client.GetAsync("/api/v1/meta");

        Assert.True(response.IsSuccessStatusCode);
    }
}
