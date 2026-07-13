using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

/// <summary>
/// Groups half-hourly Carbon Intensity generation-mix data by calendar day and
/// computes each day's average fuel shares and clean-energy percentage.
/// </summary>
public sealed class EnergyMixService(ICarbonIntensityClient client, TimeProvider timeProvider) : IEnergyMixService
{
    private const int DaysToShow = 3;

    public async Task<IReadOnlyList<DailyEnergyMix>> GetThreeDayMixAsync(CancellationToken cancellationToken = default)
    {
        var todayUtc = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var fromUtc = todayUtc.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = fromUtc.AddDays(DaysToShow);

        var intervals = await client.GetGenerationMixAsync(fromUtc, toUtc, cancellationToken);

        return ComputeDailyMixes(intervals, todayUtc, DaysToShow);
    }

    /// <summary>
    /// Pure computation: buckets intervals by their UTC calendar date and averages each
    /// fuel's share within a bucket. Exposed internally so it can be unit tested without
    /// a network call.
    /// </summary>
    internal static IReadOnlyList<DailyEnergyMix> ComputeDailyMixes(
        IReadOnlyList<GenerationInterval> intervals, DateOnly startDate, int days)
    {
        var result = new List<DailyEnergyMix>(days);

        for (var offset = 0; offset < days; offset++)
        {
            var date = startDate.AddDays(offset);
            var dayIntervals = intervals
                .Where(i => DateOnly.FromDateTime(i.From) == date)
                .ToList();

            var generationMix = AverageFuelShares(dayIntervals);
            var cleanPercentage = generationMix
                .Where(f => CleanEnergyFuels.Names.Contains(f.Fuel))
                .Sum(f => f.Percentage);

            result.Add(new DailyEnergyMix(date, generationMix, cleanPercentage));
        }

        return result;
    }

    internal static List<FuelShare> AverageFuelShares(IReadOnlyList<GenerationInterval> intervals)
    {
        if (intervals.Count == 0)
        {
            return [];
        }

        return intervals
            .SelectMany(i => i.FuelShares)
            .GroupBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Select(g => new FuelShare(g.Key, g.Average(kv => kv.Value)))
            .OrderByDescending(f => f.Percentage)
            .ToList();
    }
}
