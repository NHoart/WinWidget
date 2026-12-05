using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using CustomWidgets.WidgetProvider.Desktop;
using Xunit;
using Xunit.Sdk;

namespace CustomWidgets.WidgetProvider.Tests;

/// <summary>
/// SetVisible owns both halves of the host's visibility. This check runs a real
/// WPF window: if someone later drops the opacity assignment (or the native
/// call), the host becomes invisible or stays hit-testable, and the test fails.
/// </summary>
public sealed class DesktopLayerVisibilityTests
{
    [Fact]
    public void SetVisibleDrivesOpacityAndTheNativeWindowTogether()
    {
        Exception? failure = null;
        using var completed = new ManualResetEventSlim();
        var thread = new Thread(() =>
        {
            try
            {
                Verify();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                completed.Set();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.True(completed.Wait(TimeSpan.FromSeconds(30)), "The STA visibility check timed out.");
        if (failure is not null)
        {
            throw new XunitException(failure.ToString());
        }
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    private static void Verify()
    {
        var window = new Window
        {
            Width = 200,
            Height = 120,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
            Opacity = 0,
        };
        try
        {
            IntPtr handle = new WindowInteropHelper(window).EnsureHandle();
            var layer = new DesktopLayer();
            Assert.True(layer.Attach(window, 200, 120));

            layer.SetVisible(true);
            Assert.Equal(1d, window.Opacity);
            Assert.True(IsWindowVisible(handle));

            layer.SetVisible(false);
            Assert.Equal(0d, window.Opacity);
            Assert.False(IsWindowVisible(handle));
        }
        finally
        {
            window.Close();
        }
    }
}
