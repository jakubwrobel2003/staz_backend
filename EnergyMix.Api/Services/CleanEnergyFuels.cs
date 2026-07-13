namespace EnergyMix.Api.Services;

public static class CleanEnergyFuels
{
    public static readonly IReadOnlySet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "biomass", "nuclear", "hydro", "wind", "solar"
    };
}
