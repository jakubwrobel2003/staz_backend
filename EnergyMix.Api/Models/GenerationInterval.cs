namespace EnergyMix.Api.Models;

public sealed record GenerationInterval(
    DateTime From,
    DateTime To,
    IReadOnlyDictionary<string, double> FuelShares);
