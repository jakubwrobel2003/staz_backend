namespace EnergyMix.Api.Models;

/// <summary>
/// A single half-hourly settlement period returned by the Carbon Intensity API,
/// with each fuel's share of generation for that period.
/// </summary>
public sealed record GenerationInterval(
    DateTime From,
    DateTime To,
    IReadOnlyDictionary<string, double> FuelShares);
