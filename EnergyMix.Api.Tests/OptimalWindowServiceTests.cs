using EnergyMix.Api.Models;
using EnergyMix.Api.Services;
using EnergyMix.Api.Tests.TestSupport;
using Moq;

namespace EnergyMix.Api.Tests;

public class OptimalWindowServiceTests
{
    private static IReadOnlyList<GenerationInterval> CleanSeries(DateTime startUtc, params double[] cleanPercentages) =>
        cleanPercentages
            .Select((pct, i) => GenerationIntervalBuilder.HalfHour(
                startUtc.AddMinutes(30 * i), ("wind", pct), ("gas", 100 - pct)))
            .ToList();

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task FindOptimalWindowAsync_HoursOutOfRange_Throws(int hours)
    {
        var service = new OptimalWindowService(Mock.Of<ICarbonIntensityClient>(), TimeProvider.System);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.FindOptimalWindowAsync(hours));
    }

    [Fact]
    public void FindBestWindow_PicksTheContiguousWindowWithHighestAverageCleanShare()
    {
        var start = new DateTime(2026, 7, 13, 10, 0, 0, DateTimeKind.Utc);
        var intervals = CleanSeries(start, 10, 90, 90, 10);

        var result = OptimalWindowService.FindBestWindow(intervals, windowHours: 1);

        Assert.Equal(new DateTime(2026, 7, 13, 10, 30, 0, DateTimeKind.Utc), result.StartTime);
        Assert.Equal(new DateTime(2026, 7, 13, 11, 30, 0, DateTimeKind.Utc), result.EndTime);
        Assert.Equal(90, result.AverageCleanEnergyPercentage, precision: 6);
    }

    [Fact]
    public void FindBestWindow_WindowMaySpanAcrossMidnightIntoTheNextDay()
    {
        var start = new DateTime(2026, 7, 13, 23, 0, 0, DateTimeKind.Utc);
        var intervals = CleanSeries(start, 10, 90, 90, 10);

        var result = OptimalWindowService.FindBestWindow(intervals, windowHours: 1);

        Assert.Equal(new DateTime(2026, 7, 13, 23, 30, 0, DateTimeKind.Utc), result.StartTime);
        Assert.Equal(new DateTime(2026, 7, 14, 0, 30, 0, DateTimeKind.Utc), result.EndTime);
        Assert.Equal(90, result.AverageCleanEnergyPercentage, precision: 6);
    }

    [Fact]
    public void FindBestWindow_NotEnoughIntervals_ThrowsInsufficientForecastData()
    {
        var start = new DateTime(2026, 7, 13, 10, 0, 0, DateTimeKind.Utc);
        var intervals = CleanSeries(start, 10, 90);

        Assert.Throws<InsufficientForecastDataException>(() =>
            OptimalWindowService.FindBestWindow(intervals, windowHours: 6));
    }

    [Theory]
    [InlineData("2026-07-13T10:15:00Z", "2026-07-13T10:00:00Z")]
    [InlineData("2026-07-13T10:29:59Z", "2026-07-13T10:00:00Z")]
    [InlineData("2026-07-13T10:30:00Z", "2026-07-13T10:30:00Z")]
    [InlineData("2026-07-13T10:45:00Z", "2026-07-13T10:30:00Z")]
    public void FloorToHalfHour_RoundsDownToTheCurrentOrPreviousSettlementPeriod(string input, string expected)
    {
        var value = DateTime.Parse(input).ToUniversalTime();
        var expectedValue = DateTime.Parse(expected).ToUniversalTime();

        var result = OptimalWindowService.FloorToHalfHour(value);

        Assert.Equal(expectedValue, result);
    }

    [Fact]
    public async Task FindOptimalWindowAsync_RequestsNext48HoursFromFlooredNow()
    {
        var now = new DateTimeOffset(2026, 7, 13, 15, 47, 0, TimeSpan.Zero);
        var expectedFrom = new DateTime(2026, 7, 13, 15, 30, 0, DateTimeKind.Utc);
        var expectedTo = expectedFrom.AddHours(48);

        var clientMock = new Mock<ICarbonIntensityClient>();
        clientMock
            .Setup(c => c.GetGenerationMixAsync(expectedFrom, expectedTo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CleanSeries(expectedFrom, 50, 60));

        var service = new OptimalWindowService(clientMock.Object, new FixedTimeProvider(now));

        var result = await service.FindOptimalWindowAsync(1);

        Assert.Equal(1, result.WindowHours);
        clientMock.Verify(c => c.GetGenerationMixAsync(expectedFrom, expectedTo, It.IsAny<CancellationToken>()), Times.Once);
    }
}
