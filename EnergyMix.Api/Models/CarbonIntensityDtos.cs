namespace EnergyMix.Api.Models;

public sealed record CarbonIntensityGenerationResponse(List<GenerationPeriodDto> Data);

public sealed record GenerationPeriodDto(DateTime From, DateTime To, List<FuelMixDto> Generationmix);

public sealed record FuelMixDto(string Fuel, double Perc);
