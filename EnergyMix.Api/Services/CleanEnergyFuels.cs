namespace EnergyMix.Api.Services;

/// <summary>Fuel sources counted as "clean" for the purposes of this task.</summary>
public static class CleanEnergyFuels
{
    public static readonly IReadOnlySet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "biomass", "nuclear", "hydro", "wind", "solar"
    };
}
