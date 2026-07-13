using EnergyMix.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "FrontendCorsPolicy";
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpClient<ICarbonIntensityClient, CarbonIntensityClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CarbonIntensityApi:BaseUrl"]
        ?? "https://api.carbonintensity.org.uk/");
});
builder.Services.AddScoped<IEnergyMixService, EnergyMixService>();
builder.Services.AddScoped<IOptimalWindowService, OptimalWindowService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy);

app.MapGet("/api/energy-mix", async (IEnergyMixService energyMixService, CancellationToken cancellationToken) =>
{
    try
    {
        var mix = await energyMixService.GetThreeDayMixAsync(cancellationToken);
        return Results.Ok(mix);
    }
    catch (CarbonIntensityClientException ex)
    {
        return Results.Problem(ex.Message, statusCode: StatusCodes.Status502BadGateway);
    }
})
.WithName("GetEnergyMix")
.WithOpenApi();

app.MapGet("/api/optimal-charging-window", async (int hours, IOptimalWindowService optimalWindowService, CancellationToken cancellationToken) =>
{
    if (hours is < 1 or > 6)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["hours"] = ["Window length must be a whole number of hours between 1 and 6."]
        });
    }

    try
    {
        var result = await optimalWindowService.FindOptimalWindowAsync(hours, cancellationToken);
        return Results.Ok(result);
    }
    catch (CarbonIntensityClientException ex)
    {
        return Results.Problem(ex.Message, statusCode: StatusCodes.Status502BadGateway);
    }
    catch (InsufficientForecastDataException ex)
    {
        return Results.Problem(ex.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
})
.WithName("GetOptimalChargingWindow")
.WithOpenApi();

app.Run();

public partial class Program;
