using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public interface IEnergyMixService
{
    /// <summary>Returns the averaged generation mix for today, tomorrow and the day after (UTC).</summary>
    Task<IReadOnlyList<DailyEnergyMix>> GetThreeDayMixAsync(CancellationToken cancellationToken = default);
}
