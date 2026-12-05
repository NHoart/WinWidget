using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CustomWidgets.WidgetProvider.Desktop;

namespace CustomWidgets.WidgetProvider.Services;

internal readonly record struct GaugeImageRequest(
    int? Value,
    int CanvasWidthPx,
    int CanvasHeightPx,
    GaugePalette Palette);

/// <summary>
/// Renders the board's gauge backgrounds. Adaptive Cards can paint a container
/// background but cannot draw an arc, so each ring is a transparent PNG around
/// the host-themed reading. The provider process is MTA and WPF needs an STA
/// thread, so missing images are rendered on a short-lived STA thread and their
/// data URIs are cached per value, canvas and palette.
/// </summary>
internal static class SystemGaugeImages
{
    private const int Scale = 2;
    private const double RingToHeight = 0.8;
    private const int CacheLimit = 512;

    private static readonly ConcurrentDictionary<GaugeImageRequest, string> Cache = new();
    private static int _failureLogged;

    internal static IReadOnlyList<string?> Render(
        IReadOnlyList<GaugeImageRequest> requests)
    {
        if (requests.Count == 0)
        {
            return Array.Empty<string?>();
        }

        var results = new string?[requests.Count];
        var missing = new List<int>();
        for (int i = 0; i < requests.Count; i++)
        {
            if (Cache.TryGetValue(requests[i], out string? cached))
            {
                results[i] = cached;
            }
            else
            {
                missing.Add(i);
            }
        }

        if (missing.Count == 0)
        {
            return results;
        }

        try
        {
            GaugeImageRequest[] pending = missing
                .Select(index => requests[index])
                .ToArray();
            string[] rendered = RenderOnStaThread(pending);

            for (int i = 0; i < missing.Count; i++)
            {
                results[missing[i]] = rendered[i];
                Cache[requests[missing[i]]] = rendered[i];
            }

            if (Cache.Count > CacheLimit)
            {
                Cache.Clear();

                // Keep the images this card is using so the next refresh hits.
                for (int i = 0; i < requests.Count; i++)
                {
                    if (results[i] is { } uri)
                    {
                        Cache[requests[i]] = uri;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            if (Interlocked.Exchange(ref _failureLogged, 1) == 0)
            {
                Log.Warn(
                    $"Board gauge images could not be rendered: " +
                    $"{ex.GetType().Name}: {ex.Message}");
            }
        }

        return results;
    }

    private static string[] RenderOnStaThread(GaugeImageRequest[] requests)
    {
        var images = new string[requests.Length];
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                for (int i = 0; i < requests.Length; i++)
                {
                    images[i] = RenderOne(requests[i]);
                }
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        })
        {
            IsBackground = true,
            Name = "Board gauge renderer"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
        {
            throw new InvalidOperationException(
                "Rendering a gauge image on the STA thread failed.",
                failure);
        }

        return images;
    }

    private static string RenderOne(GaugeImageRequest request)
    {
        int width = Math.Max(1, request.CanvasWidthPx * Scale);
        int height = Math.Max(1, request.CanvasHeightPx * Scale);

        var visual = new DrawingVisual();
        using (DrawingContext context = visual.RenderOpen())
        {
            var track = new SolidColorBrush(FromArgb(request.Palette.Track));
            track.Freeze();
            var accent = new SolidColorBrush(FromArgb(request.Palette.Accent));
            accent.Freeze();

            GaugeRing.DrawRing(
                context,
                new Point(width / 2.0, height / 2.0),
                height * RingToHeight,
                request.Value,
                track,
                accent);
        }

        var bitmap = new RenderTargetBitmap(
            width,
            height,
            96,
            96,
            PixelFormats.Pbgra32);
        bitmap.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return "data:image/png;base64," +
            Convert.ToBase64String(stream.ToArray());
    }

    private static Color FromArgb(uint argb) => Color.FromArgb(
        (byte)(argb >> 24),
        (byte)(argb >> 16),
        (byte)(argb >> 8),
        (byte)argb);
}
