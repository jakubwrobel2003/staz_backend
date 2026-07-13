# EnergyMix.Api

ASP.NET Core (.NET 8) minimal API backend for the UK energy-mix / EV charging window app.
Uses the public [Carbon Intensity API](https://carbon-intensity.github.io/api-definitions/?shell#get-generation-from-to)
as its only external data source.

## Endpoints

### `GET /api/energy-mix`

Returns the averaged generation mix for **today, tomorrow and the day after** (UTC calendar days).

```json
[
  {
    "date": "2026-07-13",
    "generationMix": [
      { "fuel": "gas", "percentage": 34.5 },
      { "fuel": "wind", "percentage": 28.1 }
    ],
    "cleanEnergyPercentage": 55.2
  }
]
```

`cleanEnergyPercentage` is the summed average share of `biomass`, `nuclear`, `hydro`, `wind` and `solar`.

### `GET /api/optimal-charging-window?hours={1-6}`

Finds the contiguous window of the requested length (in full hours), within the next 48 hours
of forecast data, with the highest average clean-energy share. The window may start on one day
and end on the next.

```json
{
  "windowHours": 3,
  "startTime": "2026-07-13T14:00:00Z",
  "endTime": "2026-07-13T17:00:00Z",
  "averageCleanEnergyPercentage": 62.3
}
```

`hours` outside `1-6` returns `400 Bad Request`. If the upstream API is unreachable the API
responds with `502 Bad Gateway`.

## Project layout

```
EnergyMix.Api/            minimal API app: Program.cs, Models/, Services/
EnergyMix.Api.Tests/      xUnit tests (pure logic + HTTP client, mocked with Moq)
```

The external API call is isolated behind `ICarbonIntensityClient`, and the grouping/averaging
(`EnergyMixService`) and sliding-window search (`OptimalWindowService`) are pure, statically
testable methods that never touch the network.

## Running locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer).

```bash
cd EnergyMix.Api
dotnet run
```

The API listens on `http://localhost:5080` (see `Properties/launchSettings.json`) and exposes
Swagger UI at `http://localhost:5080/swagger` in the `Development` environment.

By default, in `Development`, CORS allows requests from `http://localhost:5173` (the Vite dev
server used by the frontend) — see `appsettings.Development.json`.

## Running tests

```bash
dotnet test
```

## Configuration

| Setting                       | Purpose                                              | Default                                  |
|--------------------------------|-------------------------------------------------------|-------------------------------------------|
| `CarbonIntensityApi:BaseUrl`   | Base URL of the Carbon Intensity API                  | `https://api.carbonintensity.org.uk/`     |
| `Cors:AllowedOrigins`          | Origins allowed to call this API                       | `[]` (set per environment)                |

Any setting can be overridden with an environment variable, e.g.
`Cors__AllowedOrigins__0=https://your-frontend.onrender.com`.

## Docker / deploying to Render

A multi-stage `Dockerfile` is provided in this directory and builds/publishes only
`EnergyMix.Api` (the test project is excluded via `.dockerignore`). The container listens on
port `8080` (`ASPNETCORE_URLS=http://+:8080`).

On [Render](https://render.com/):

1. Create a new **Web Service**, connect this repository, set the runtime to **Docker**.
2. Set the environment variable `Cors__AllowedOrigins__0` to your deployed frontend's URL.
3. Render builds the image from `Dockerfile` and routes traffic to port `8080`.
