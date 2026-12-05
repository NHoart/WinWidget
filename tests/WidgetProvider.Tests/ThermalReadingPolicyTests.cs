using System.IO;
using CustomWidgets.WidgetProvider.Services;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

public sealed class ThermalReadingPolicyTests : IDisposable
{
    private static readonly DateTime Start = new(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc);

    private readonly string _statePath = Path.Combine(
        Path.GetTempPath(),
        "CustomWidgets.Tests",
        Guid.NewGuid().ToString("N") + ".json");

    public void Dispose()
    {
        try
        {
            File.Delete(_statePath);
        }
        catch (IOException)
        {
            // The file is only a test artefact in the temp folder.
        }
    }

    [Fact]
    public void AFrozenZoneIsShownUntilTheWindowEndsAndHiddenAfterwards()
    {
        var policy = new ThermalReadingPolicy(new ThermalZoneState(_statePath));

        for (int minute = 0; minute < 20; minute++)
        {
            Assert.True(policy.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(minute)));
        }

        Assert.False(policy.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(20)));
        Assert.True(policy.IsPlaceholder);
    }

    [Fact]
    public void AFrozenZoneStaysHiddenAfterARestart()
    {
        var first = new ThermalReadingPolicy(new ThermalZoneState(_statePath));
        for (int minute = 0; minute <= 20; minute++)
        {
            first.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(minute));
        }

        Assert.True(first.IsPlaceholder);

        // A new provider process reads the stored observation and hides the
        // placeholder immediately instead of showing it for another window.
        var restarted = new ThermalReadingPolicy(new ThermalZoneState(_statePath));
        Assert.False(restarted.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(21)));
        Assert.True(restarted.IsPlaceholder);
    }

    [Fact]
    public void AMovingZoneIsAlwaysShown()
    {
        var policy = new ThermalReadingPolicy(new ThermalZoneState(_statePath));

        for (int minute = 0; minute <= 30; minute++)
        {
            double reading = 40.0 + (minute % 2) * 0.1;
            Assert.True(policy.Accept(@"\_TZ.TZ10", reading, Start.AddMinutes(minute)));
        }

        Assert.False(policy.IsPlaceholder);
    }

    [Fact]
    public void AnotherZoneDoesNotInheritThePlaceholder()
    {
        var policy = new ThermalReadingPolicy(new ThermalZoneState(_statePath));
        for (int minute = 0; minute <= 20; minute++)
        {
            policy.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(minute));
        }

        Assert.True(policy.IsPlaceholder);

        Assert.True(policy.Accept(@"\_TZ.TZ11", 42.0, Start.AddMinutes(21)));
        Assert.False(policy.IsPlaceholder);
    }

    [Fact]
    public void AChangedValueEndsThePlaceholder()
    {
        var policy = new ThermalReadingPolicy(new ThermalZoneState(_statePath));
        for (int minute = 0; minute <= 20; minute++)
        {
            policy.Accept(@"\_TZ.TZ10", 16.9, Start.AddMinutes(minute));
        }

        Assert.True(policy.IsPlaceholder);

        Assert.True(policy.Accept(@"\_TZ.TZ10", 17.2, Start.AddMinutes(21)));
        Assert.False(policy.IsPlaceholder);
    }
}
