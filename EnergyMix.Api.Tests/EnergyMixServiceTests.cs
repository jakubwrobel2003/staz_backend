using EnergyMix.Api.Models;
using EnergyMix.Api.Services;
using EnergyMix.Api.Tests.TestSupport;
using Moq;

namespace EnergyMix.Api.Tests;

public class EnergyMixServiceTests
{
    private static readonly DateOnly Day1 = new(2026, 7, 13);
    private static readonly DateOnly Day2 = new(2026, 7, 14);

    [Fact]
    public void ComputeDailyMixes_GroupsIntervalsByDate_AndAveragesFuelShares()
    {
        var intervals = new[]
        {
            GenerationIntervalBuilder.HalfHour(Day1.ToDateTime(TimeOnly.MinValue), ("wind", 10), ("gas", 50)),
            GenerationIntervalBuilder.HalfHour(Day1.ToDateTime(new TimeOnly(0, 30)), ("wind", 20), ("gas", 30)),
            GenerationIntervalBuilder.HalfHour(Day2.ToDateTime(TimeOnly.MinValue), ("wind", 40), ("gas", 10)),
        };

        var result = EnergyMixService.ComputeDailyMixes(intervals, Day1, days: 2);

        Assert.Equal(2, result.Count);

        var day1Result = result[0];
        Assert.Equal(Day1, day1Result.Date);
        Assert.Equal(40, day1Result.GenerationMix.Single(f => f.Fuel == "gas").Percentage);
        Assert.Equal(15, day1Result.GenerationMix.Single(f => f.Fuel == "wind").Percentage);
        Assert.Equal(15, day1Result.CleanEnergyPercentage, precision: 6);

        var day2Result = result[1];
        Assert.Equal(Day2, day2Result.Date);
        Assert.Equal(40, day2Result.CleanEnergyPercentage, precision: 6);
    }

    [Fact]
    public void ComputeDailyMixes_SumsAllCleanFuelSources()
    {
        var intervals = new[]
        {
            GenerationIntervalBuilder.HalfHour(
                Day1.ToDateTime(TimeOnly.MinValue),
                ("biomass", 2), ("nuclear", 15), ("hydro", 3), ("wind", 20), ("solar", 5), ("coal", 10), ("gas", 45)),
        };

        var result = EnergyMixService.ComputeDailyMixes(intervals, Day1, days: 1);

        Assert.Equal(45, result[0].CleanEnergyPercentage, precision: 6);
    }

    [Fact]
    public void ComputeDailyMixes_DayWithNoData_ReturnsEmptyMixAndZeroClean()
    {
        var intervals = new[]
        {
            GenerationIntervalBuilder.HalfHour(Day1.ToDateTime(TimeOnly.MinValue), ("wind", 10)),
        };

        var result = EnergyMixService.ComputeDailyMixes(intervals, Day1, days: 2);

        Assert.Empty(result[1].GenerationMix);
        Assert.Equal(0, result[1].CleanEnergyPercentage);
    }

    [Fact]
    public async Task GetThreeDayMixAsync_RequestsTodayThroughThreeDaysAhead_AndReturnsThreeDays()
    {
        var now = new DateTimeOffset(2026, 7, 13, 15, 30, 0, TimeSpan.Zero);
        var expectedFrom = new DateTime(2026, 7, 13, 0, 0, 0, DateTimeKind.Utc);
        var expectedTo = new DateTime(2026, 7, 16, 0, 0, 0, DateTimeKind.Utc);

        var clientMock = new Mock<ICarbonIntensityClient>();
        clientMock
            .Setup(c => c.GetGenerationMixAsync(expectedFrom, expectedTo, It.IsAny<CancellationToken>()))
            .ReturnsAsync([GenerationIntervalBuilder.HalfHour(expectedFrom, ("wind", 50))]);

        var service = new EnergyMixService(clientMock.Object, new FixedTimeProvider(now));

        var result = await service.GetThreeDayMixAsync();

        Assert.Equal(3, result.Count);
        Assert.Equal(DateOnly.FromDateTime(now.UtcDateTime), result[0].Date);
        clientMock.Verify(c => c.GetGenerationMixAsync(expectedFrom, expectedTo, It.IsAny<CancellationToken>()), Times.Once);
    }
}
