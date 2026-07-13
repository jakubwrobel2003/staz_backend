namespace EnergyMix.Api.Models;

/// <summary>Average percentage share of a single fuel source over some period.</summary>
public sealed record FuelShare(string Fuel, double Percentage);
