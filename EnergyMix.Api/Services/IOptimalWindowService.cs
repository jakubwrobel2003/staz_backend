using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public interface IOptimalWindowService
{
    Task<OptimalWindowResult> FindOptimalWindowAsync(int windowHours, CancellationToken cancellationToken = default);
}
