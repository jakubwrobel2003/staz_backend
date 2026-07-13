using System.Globalization;
using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public sealed class CarbonIntensityClientException(string message, Exception? inner = null)
    : Exception(message, inner);

/// <summary>
/// HTTP client for the public Carbon Intensity API's generation-mix endpoint.
/// https://carbon-intensity.github.io/api-definitions/?shell#get-generation-from-to
/// </summary>
public sealed class CarbonIntensityClient(HttpClient httpClient, ILogger<CarbonIntensityClient> logger)
    : ICarbonIntensityClient
{
    private const string DateFormat = "yyyy-MM-ddTHH:mmZ";

    public async Task<IReadOnlyList<GenerationInterval>> GetGenerationMixAsync(
        DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        var from = fromUtc.ToString(DateFormat, CultureInfo.InvariantCulture);
        var to = toUtc.ToString(DateFormat, CultureInfo.InvariantCulture);
        var requestUri = $"generation/{from}/{to}";

        try
        {
            var response = await httpClient.GetFromJsonAsync<CarbonIntensityGenerationResponse>(
                requestUri, cancellationToken);

            if (response is null)
            {
                throw new CarbonIntensityClientException(
                    $"Carbon Intensity API returned an empty response for {requestUri}.");
            }

            return response.Data
                .Select(period => new GenerationInterval(
                    DateTime.SpecifyKind(period.From, DateTimeKind.Utc),
                    DateTime.SpecifyKind(period.To, DateTimeKind.Utc),
                    period.Generationmix.ToDictionary(
                        f => f.Fuel, f => f.Perc, StringComparer.OrdinalIgnoreCase)))
                .OrderBy(interval => interval.From)
                .ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or NotSupportedException)
        {
            logger.LogError(ex, "Failed to fetch generation mix from Carbon Intensity API for {RequestUri}", requestUri);
            throw new CarbonIntensityClientException(
                "Could not fetch data from the Carbon Intensity API.", ex);
        }
    }
}
