using System.Net;
using System.Text;
using EnergyMix.Api.Services;
using EnergyMix.Api.Tests.TestSupport;
using Microsoft.Extensions.Logging.Abstractions;

namespace EnergyMix.Api.Tests;

public class CarbonIntensityClientTests
{
    [Fact]
    public async Task GetGenerationMixAsync_BuildsExpectedUrl_AndMapsResponse()
    {
        const string json = """
        {
          "data": [
            {
              "from": "2026-07-13T00:00Z",
              "to": "2026-07-13T00:30Z",
              "generationmix": [
                { "fuel": "wind", "perc": 12.3 },
                { "fuel": "gas", "perc": 45.6 }
              ]
            }
          ]
        }
        """;

        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.carbonintensity.org.uk/") };
        var client = new CarbonIntensityClient(httpClient, NullLogger<CarbonIntensityClient>.Instance);

        var from = new DateTime(2026, 7, 13, 0, 0, 0, DateTimeKind.Utc);
        var to = new DateTime(2026, 7, 13, 0, 30, 0, DateTimeKind.Utc);

        var result = await client.GetGenerationMixAsync(from, to);

        Assert.Equal("/generation/2026-07-13T00:00Z/2026-07-13T00:30Z", handler.LastRequest!.RequestUri!.AbsolutePath);
        Assert.Single(result);
        Assert.Equal(12.3, result[0].FuelShares["wind"]);
        Assert.Equal(45.6, result[0].FuelShares["gas"]);
        Assert.Equal(from, result[0].From);
    }

    [Fact]
    public async Task GetGenerationMixAsync_HttpFailure_ThrowsCarbonIntensityClientException()
    {
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("network down"));
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.carbonintensity.org.uk/") };
        var client = new CarbonIntensityClient(httpClient, NullLogger<CarbonIntensityClient>.Instance);

        await Assert.ThrowsAsync<CarbonIntensityClientException>(
            () => client.GetGenerationMixAsync(DateTime.UtcNow, DateTime.UtcNow.AddDays(1)));
    }
}
