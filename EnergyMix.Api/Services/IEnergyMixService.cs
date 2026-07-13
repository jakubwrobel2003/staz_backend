using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public interface IEnergyMixService
{
    Task<IReadOnlyList<DailyEnergyMix>> GetThreeDayMixAsync(CancellationToken cancellationToken = default);
}
