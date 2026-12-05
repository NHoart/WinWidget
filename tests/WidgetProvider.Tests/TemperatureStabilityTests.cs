using CustomWidgets.WidgetProvider.Services;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

public sealed class TemperatureStabilityTests
{
    private static readonly DateTime Start = new(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(10);

    private static TemperatureStability Tracker() => new(Window, minimumSamples: 6);

    [Fact]
    public void AChangingReadingStaysLive()
    {
        TemperatureStability tracker = Tracker();

        Assert.False(tracker.Observe(41.0, Start));
        Assert.False(tracker.Observe(41.5, Start.AddMinutes(1)));
        Assert.False(tracker.Observe(42.0, Start.AddMinutes(2)));
        Assert.False(tracker.Observe(41.0, Start.AddMinutes(11)));
        Assert.False(tracker.IsPlaceholder);
    }

    [Fact]
    public void AnUnchangedReadingBecomesAPlaceholderAfterTheWindow()
    {
        TemperatureStability tracker = Tracker();

        for (int minute = 0; minute < 6; minute++)
        {
            Assert.False(tracker.Observe(17.0, Start.AddMinutes(minute)));
        }

        // Six samples in six minutes: enough samples, but the window is open.
        Assert.False(tracker.IsPlaceholder);

        Assert.True(tracker.Observe(17.0, Start.AddMinutes(10)));
        Assert.True(tracker.IsPlaceholder);
    }

    [Fact]
    public void ManySamplesInsideTheWindowAreNotEnough()
    {
        TemperatureStability tracker = Tracker();

        for (int sample = 0; sample < 30; sample++)
        {
            Assert.False(tracker.Observe(17.0, Start.AddSeconds(sample * 15)));
        }

        Assert.False(tracker.IsPlaceholder);
    }

    [Fact]
    public void TooFewSamplesKeepTheReadingLive()
    {
        TemperatureStability tracker = Tracker();

        for (int sample = 0; sample < 5; sample++)
        {
            Assert.False(tracker.Observe(17.0, Start.AddMinutes(sample * 5)));
        }

        Assert.False(tracker.IsPlaceholder);
    }

    [Fact]
    public void AFrozenPlaceholderComesBackWhenTheZoneMoves()
    {
        TemperatureStability tracker = Tracker();

        for (int minute = 0; minute <= 10; minute++)
        {
            tracker.Observe(17.0, Start.AddMinutes(minute));
        }

        Assert.True(tracker.IsPlaceholder);

        Assert.False(tracker.Observe(17.5, Start.AddMinutes(11)));
        Assert.False(tracker.IsPlaceholder);
    }

    [Fact]
    public void TheSensorResolutionCountsAsAChange()
    {
        TemperatureStability tracker = Tracker();

        for (int minute = 0; minute <= 10; minute++)
        {
            tracker.Observe(45.0, Start.AddMinutes(minute));
        }

        Assert.True(tracker.IsPlaceholder);

        // 0.1 K is the counter resolution, so it is a real change.
        Assert.False(tracker.Observe(45.1, Start.AddMinutes(11)));
        Assert.False(tracker.IsPlaceholder);
    }
}
