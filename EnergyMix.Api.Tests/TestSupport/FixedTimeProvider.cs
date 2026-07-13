namespace EnergyMix.Api.Tests.TestSupport;

/// <summary>A <see cref="TimeProvider"/> that always reports a fixed instant, for deterministic tests.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
