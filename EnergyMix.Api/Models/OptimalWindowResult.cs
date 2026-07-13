namespace EnergyMix.Api.Models;

public sealed record OptimalWindowResult(
    int WindowHours,
    DateTime StartTime,
    DateTime EndTime,
    double AverageCleanEnergyPercentage);
