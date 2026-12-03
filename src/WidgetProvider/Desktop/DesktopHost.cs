using System.Windows;

namespace CustomWidgets.WidgetProvider.Desktop;

internal static class DesktopHost
{
    private const string MutexName = @"Local\CustomWidgets.DesktopHost";
    private const string ShowEventName = @"Local\CustomWidgets.DesktopHost.Show";

    public static void Run()
    {
        using var mutex = new Mutex(true, MutexName, out bool createdNew);
        if (!createdNew)
        {
            ShowRunningHost();
            return;
        }

        using var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);

        var thread = new Thread(() => RunUiThread(showEvent))
        {
            IsBackground = false,
            Name = "CustomWidgets desktop host"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }

    /// <summary>
    /// A second launch, for example from the Start menu, never starts a second
    /// host: it asks the running host to show itself once, so the launch is
    /// visible even when another app is in the foreground.
    /// </summary>
    private static void ShowRunningHost()
    {
        try
        {
            using var showEvent = EventWaitHandle.OpenExisting(ShowEventName);
            showEvent.Set();
            Log.Info("Desktop host is already running; asked it to show itself.");
        }
        catch (WaitHandleCannotBeOpenedException)
        {
            Log.Info("Desktop host is already running; second instance exits.");
        }
        catch (UnauthorizedAccessException ex)
        {
            Log.Warn($"Desktop host could not be asked to show itself: {ex.Message}");
        }
    }

    private static void RunUiThread(EventWaitHandle showEvent)
    {
        try
        {
            WinRT.ComWrappersSupport.InitializeComWrappers();
            var application = new Application
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose
            };

            var window = new DesktopHostWindow();
            var listener = new Thread(() => ListenForShowRequests(window, showEvent))
            {
                IsBackground = true,
                Name = "CustomWidgets desktop host launcher"
            };
            listener.Start();

            application.Run(window);
        }
        catch (Exception ex)
        {
            Log.Error("Desktop host terminated unexpectedly.", ex);
        }
    }

    private static void ListenForShowRequests(DesktopHostWindow window, EventWaitHandle showEvent)
    {
        while (true)
        {
            try
            {
                showEvent.WaitOne();
                window.Dispatcher.BeginInvoke(new Action(window.ShowFromLaunch));
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (Exception ex)
            {
                Log.Error("Desktop host could not be shown on request.", ex);
                return;
            }
        }
    }
}
