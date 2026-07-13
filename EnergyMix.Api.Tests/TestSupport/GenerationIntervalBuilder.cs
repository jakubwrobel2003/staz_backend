using EnergyMix.Api.Models;

namespace EnergyMix.Api.Tests.TestSupport;

internal static class GenerationIntervalBuilder
{
    /// <summary>
    /// Builds a half-hourly interval starting at <paramref name="fromUtc"/> with the given
    /// fuel percentages. Any fuel not listed defaults to 0%.
    /// </summary>
    public static GenerationInterval HalfHour(DateTime fromUtc, params (string Fuel, double Percentage)[] shares)
    {
        var dict = shares.ToDictionary(s => s.Fuel, s => s.Percentage, StringComparer.OrdinalIgnoreCase);
        return new GenerationInterval(fromUtc, fromUtc.AddMinutes(30), dict);
    }
}
