using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using CustomWidgets.WidgetProvider.Services;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

public sealed class UpdateServiceTests
{
    private static readonly UpdateContext Context = new(
        new Version(1, 3, 1, 0),
        "CustomWidgets.WidgetProvider",
        "CN=CustomWidgets Development",
        "CustomWidgets.WidgetProvider_test!WidgetProvider");

    [Fact]
    public void NewerReleaseIsOffered()
    {
        using var feed = new ReleaseFeed(200, ReleaseJson("v2.0.0"));
        using var service = NewService(feed.SourceUri);

        UpdateCheckResult result = Check(service);

        Assert.True(result.Succeeded);
        Assert.False(result.ReleaseMissing);
        UpdateOffer? offer = result.Offer;
        Assert.NotNull(offer);
        Assert.Equal(new Version(2, 0, 0, 0), offer!.Version);
        Assert.Equal("CustomWidgets.msix", offer.AssetName);
    }

    [Fact]
    public void CurrentReleaseIsNotAnOffer()
    {
        using var feed = new ReleaseFeed(200, ReleaseJson("v1.3.1"));
        using var service = NewService(feed.SourceUri);

        UpdateCheckResult result = Check(service);

        Assert.True(result.Succeeded);
        Assert.False(result.ReleaseMissing);
        Assert.Null(result.Offer);
    }

    [Fact]
    public void MissingReleaseIsReportedSeparately()
    {
        using var feed = new ReleaseFeed(404, string.Empty);
        using var service = NewService(feed.SourceUri);

        UpdateCheckResult result = Check(service);

        // No release is not the same as being on the newest version.
        Assert.True(result.Succeeded);
        Assert.True(result.ReleaseMissing);
        Assert.Null(result.Offer);
    }

    [Fact]
    public void ServerErrorIsAFailure()
    {
        using var feed = new ReleaseFeed(500, string.Empty);
        using var service = NewService(feed.SourceUri);

        UpdateCheckResult result = Check(service);

        Assert.False(result.Succeeded);
        Assert.False(result.ReleaseMissing);
        Assert.Null(result.Offer);
        Assert.Contains("HTTP 500", result.Error!, StringComparison.Ordinal);
    }

    private static UpdateService NewService(Uri sourceUri) => new(
        Context,
        sourceUri,
        Path.Combine(
            Path.GetTempPath(),
            "custom-widgets-update-tests",
            Guid.NewGuid().ToString("N")));

    private static UpdateCheckResult Check(UpdateService service)
    {
        Task<UpdateCheckResult> task = service.CheckAsync(CancellationToken.None);
        Assert.True(task.Wait(TimeSpan.FromSeconds(10)), "The update check did not finish.");
        return task.Result;
    }

    private static string ReleaseJson(string tag) =>
        $$"""
        {
          "tag_name": "{{tag}}",
          "assets": [
            {
              "name": "CustomWidgets.msix",
              "browser_download_url": "https://example.invalid/CustomWidgets.msix"
            }
          ]
        }
        """;

    /// <summary>
    /// Minimal loopback stand-in for the release endpoint, so the real
    /// <see cref="UpdateService"/> and its HTTP handling are exercised.
    /// </summary>
    private sealed class ReleaseFeed : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly int _statusCode;
        private readonly string _body;

        public ReleaseFeed(int statusCode, string body)
        {
            _statusCode = statusCode;
            _body = body;
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            int port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            SourceUri = new Uri($"http://127.0.0.1:{port}/releases/latest");

            var thread = new Thread(Serve) { IsBackground = true };
            thread.Start();
        }

        public Uri SourceUri { get; }

        private void Serve()
        {
            while (true)
            {
                try
                {
                    using TcpClient client = _listener.AcceptTcpClient();
                    using NetworkStream stream = client.GetStream();
                    ReadRequest(stream);

                    byte[] body = Encoding.UTF8.GetBytes(_body);
                    string headers =
                        $"HTTP/1.1 {_statusCode} {Reason}\r\n" +
                        "Content-Type: application/json; charset=utf-8\r\n" +
                        $"Content-Length: {body.Length}\r\n" +
                        "Connection: close\r\n\r\n";
                    stream.Write(Encoding.ASCII.GetBytes(headers));
                    stream.Write(body);
                }
                catch (SocketException)
                {
                    return;
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
                catch (IOException)
                {
                    return;
                }
            }
        }

        private string Reason => _statusCode switch
        {
            200 => "OK",
            404 => "Not Found",
            _ => "Internal Server Error"
        };

        private static void ReadRequest(NetworkStream stream)
        {
            var buffer = new byte[8192];
            int total = 0;
            while (total < buffer.Length)
            {
                int read = stream.Read(buffer, total, buffer.Length - total);
                if (read == 0)
                {
                    return;
                }

                total += read;
                if (Encoding.ASCII.GetString(buffer, 0, total)
                    .Contains("\r\n\r\n", StringComparison.Ordinal))
                {
                    return;
                }
            }
        }

        public void Dispose() => _listener.Stop();
    }
}
