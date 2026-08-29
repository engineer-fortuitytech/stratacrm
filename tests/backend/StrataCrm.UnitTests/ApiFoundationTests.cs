using System.Net;
using System.Net.Http.Json;
using StrataCrm.Contracts;

namespace StrataCrm.UnitTests;

public sealed class ApiFoundationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task LiveHealthEndpointReturnsHealthy()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Healthy", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task CorrelationIdIsEchoedOnResponse()
    {
        const string correlationId = "phase1-test-correlation";
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add("X-Correlation-ID", correlationId);

        using var response = await client.SendAsync(request);

        Assert.Equal(correlationId, response.Headers.GetValues("X-Correlation-ID").Single());
    }

    [Fact]
    public async Task VersionedApiReturnsRuntimeInformationForDevelopmentPrincipal()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/system/info");
        var content = await response.Content.ReadFromJsonAsync<SystemInfoResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(content);
        Assert.Equal("v1", content.ApiVersion);
        Assert.Equal("Development", content.Environment);
    }
}
