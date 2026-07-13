using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public interface ICarbonIntensityClient
{
    Task<IReadOnlyList<GenerationInterval>> GetGenerationMixAsync(
        DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}
