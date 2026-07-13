using EnergyMix.Api.Models;

namespace EnergyMix.Api.Services;

public sealed class InsufficientForecastDataException(string message) : Exception(message);

/// <summary>
/// Slides a fixed-size window over the half-hourly forecast to find the period with the
/// highest average clean-energy share, per settlement periods (30 min each).
/// </summary>
public sealed class OptimalWindowService(ICarbonIntensityClient client, TimeProvider timeProvider) : IOptimalWindowService
{
    private const int ForecastHorizonHours = 48;
    private const int MinutesPerPeriod = 30;

    public async Task<OptimalWindowResult> FindOptimalWindowAsync(int windowHours, CancellationToken cancellationToken = default)
    {
        if (windowHours is < 1 or > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(windowHours), windowHours, "Window must be between 1 and 6 hours.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var fromUtc = FloorToHalfHour(now);
        var toUtc = fromUtc.AddHours(ForecastHorizonHours);

        var intervals = await client.GetGenerationMixAsync(fromUtc, toUtc, cancellationToken);

        return FindBestWindow(intervals, windowHours);
    }

    internal static DateTime FloorToHalfHour(DateTime value)
    {
        var minutes = value.Minute < MinutesPerPeriod ? 0 : MinutesPerPeriod;
        return new DateTime(value.Year, value.Month, value.Day, value.Hour, minutes, 0, DateTimeKind.Utc);
    }

    /// <summary>
    /// Pure computation over already-fetched intervals, exposed internally for unit testing.
    /// </summary>
    internal static OptimalWindowResult FindBestWindow(IReadOnlyList<GenerationInterval> intervals, int windowHours)
    {
        var periodsNeeded = windowHours * 2;

        if (intervals.Count < periodsNeeded)
        {
            throw new InsufficientForecastDataException(
                $"Not enough forecast data to evaluate a {windowHours}h window " +
                $"(need {periodsNeeded} half-hour periods, got {intervals.Count}).");
        }

        var cleanPercentagesPerPeriod = intervals
            .Select(i => i.FuelShares
                .Where(f => CleanEnergyFuels.Names.Contains(f.Key))
                .Sum(f => f.Value))
            .ToList();

        var bestStartIndex = 0;
        var bestAverage = double.MinValue;
        var windowSum = cleanPercentagesPerPeriod.Take(periodsNeeded).Sum();

        for (var startIndex = 0; startIndex <= cleanPercentagesPerPeriod.Count - periodsNeeded; startIndex++)
        {
            if (startIndex > 0)
            {
                windowSum += cleanPercentagesPerPeriod[startIndex + periodsNeeded - 1];
                windowSum -= cleanPercentagesPerPeriod[startIndex - 1];
            }

            var average = windowSum / periodsNeeded;
            if (average > bestAverage)
            {
                bestAverage = average;
                bestStartIndex = startIndex;
            }
        }

        var startTime = intervals[bestStartIndex].From;
        var endTime = intervals[bestStartIndex + periodsNeeded - 1].To;

        return new OptimalWindowResult(windowHours, startTime, endTime, bestAverage);
    }
}
