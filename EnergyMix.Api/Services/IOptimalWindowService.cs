using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public interface IOptimalWindowService
{
    /// <summary>
    /// Finds the contiguous window of the given length, within the next two days of
    /// forecast data, that maximises the average clean-energy percentage.
    /// </summary>
    /// <param name="windowHours">Charging window length in full hours (1-6).</param>
    Task<OptimalWindowResult> FindOptimalWindowAsync(int windowHours, CancellationToken cancellationToken = default);
}
