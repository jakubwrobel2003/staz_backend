using EnergyMix.Api.Models;

namespace EnergyMix.Api.Tests.TestSupport;

internal static class GenerationIntervalBuilder
{
    public static GenerationInterval HalfHour(DateTime fromUtc, params (string Fuel, double Percentage)[] shares)
    {
        var dict = shares.ToDictionary(s => s.Fuel, s => s.Percentage, StringComparer.OrdinalIgnoreCase);
        return new GenerationInterval(fromUtc, fromUtc.AddMinutes(30), dict);
    }
}
