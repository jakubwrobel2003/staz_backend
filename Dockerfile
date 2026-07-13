FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY EnergyMix.Api/EnergyMix.Api.csproj EnergyMix.Api/
RUN dotnet restore EnergyMix.Api/EnergyMix.Api.csproj

COPY EnergyMix.Api/ EnergyMix.Api/
RUN dotnet publish EnergyMix.Api/EnergyMix.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "EnergyMix.Api.dll"]
