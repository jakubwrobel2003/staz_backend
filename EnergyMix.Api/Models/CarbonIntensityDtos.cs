namespace EnergyMix.Api.Models;

/// <summary>
/// Raw JSON shape returned by GET /generation/{from}/{to} on api.carbonintensity.org.uk.
/// Kept separate from <see cref="GenerationInterval"/> so the rest of the app never
/// depends on the external API's wire format.
/// </summary>
public sealed record CarbonIntensityGenerationResponse(List<GenerationPeriodDto> Data);

public sealed record GenerationPeriodDto(DateTime From, DateTime To, List<FuelMixDto> Generationmix);

public sealed record FuelMixDto(string Fuel, double Perc);
