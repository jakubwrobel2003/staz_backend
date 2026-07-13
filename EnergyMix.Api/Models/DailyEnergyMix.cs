namespace EnergyMix.Api.Models;

/// <summary>Average generation mix for a single calendar day (UTC).</summary>
public sealed record DailyEnergyMix(
    DateOnly Date,
    IReadOnlyList<FuelShare> GenerationMix,
    double CleanEnergyPercentage);
