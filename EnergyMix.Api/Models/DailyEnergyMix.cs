namespace EnergyMix.Api.Models;

public sealed record DailyEnergyMix(
    DateOnly Date,
    IReadOnlyList<FuelShare> GenerationMix,
    double CleanEnergyPercentage);
