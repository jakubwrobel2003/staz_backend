using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

/// <summary>Talks to the public Carbon Intensity API (api.carbonintensity.org.uk).</summary>
public interface ICarbonIntensityClient
{
    /// <summary>
    /// Fetches half-hourly generation mix settlement periods for the given UTC range.
    /// </summary>
    Task<IReadOnlyList<GenerationInterval>> GetGenerationMixAsync(
        DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}
