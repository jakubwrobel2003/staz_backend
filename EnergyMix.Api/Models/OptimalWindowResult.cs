namespace EnergyMix.Api.Models;

/// <summary>The best contiguous charging window found within the forecast horizon.</summary>
public sealed record OptimalWindowResult(
    int WindowHours,
    DateTime StartTime,
    DateTime EndTime,
    double AverageCleanEnergyPercentage);
