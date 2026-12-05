using System.Net;

namespace Dictator.Web.SmokeTests;

/// <summary>
///     Serves a published Blazor WebAssembly site (the <c>wwwroot</c> folder of <c>dotnet publish</c>) from a
///     random local port so that a real browser can load it exactly as GitHub Pages would. It only relies on
///     <see cref="HttpListener"/>, so it does not need the ASP.NET Core runtime.
/// </summary>
public sealed class StaticSiteHost : IAsyncDisposable
{
    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "text/html; charset=utf-8",
        [".js"] = "text/javascript; charset=utf-8",
        [".mjs"] = "text/javascript; charset=utf-8",
        [".css"] = "text/css; charset=utf-8",
        [".json"] = "application/json",
        [".wasm"] = "application/wasm",
        [".dll"] = "application/octet-stream",
        [".dat"] = "application/octet-stream",
        [".blat"] = "application/octet-stream",
        [".png"] = "image/png",
        [".ico"] = "image/x-icon",
        [".svg"] = "image/svg+xml"
    };

    private readonly HttpListener _listener;
    private readonly string _webRoot;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _loop;

    public string BaseUrl { get; }

    private StaticSiteHost(HttpListener listener, string webRoot, string baseUrl)
    {
        _listener = listener;
        // Keep a trailing separator so the containment check below cannot match a sibling folder such as "wwwroot2".
        _webRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(webRoot)) + Path.DirectorySeparatorChar;
        BaseUrl = baseUrl;
        _loop = Task.Run(ServeAsync);
    }

    public static Task<StaticSiteHost> StartAsync(string webRoot)
    {
        // HttpListener cannot bind to port 0, so probe for a free port.
        for (int attempt = 0; attempt < 20; attempt++)
        {
            int port = Random.Shared.Next(20000, 60000);
            string baseUrl = $"http://127.0.0.1:{port}/";
            var listener = new HttpListener();
            listener.Prefixes.Add(baseUrl);

            try
            {
                listener.Start();
                return Task.FromResult(new StaticSiteHost(listener, webRoot, baseUrl.TrimEnd('/')));
            }
            catch (HttpListenerException)
            {
                listener.Close();
            }
        }

        throw new InvalidOperationException("Could not find a free local port for the smoke test web server.");
    }

    private async Task ServeAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            HttpListenerContext context;

            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception) when (_cts.IsCancellationRequested || !_listener.IsListening)
            {
                return;
            }

            _ = Task.Run(() => HandleAsync(context));
        }
    }

    private async Task HandleAsync(HttpListenerContext context)
    {
        try
        {
            string relative = Uri.UnescapeDataString(context.Request.Url!.AbsolutePath).TrimStart('/');
            string path = Path.GetFullPath(Path.Combine(_webRoot, relative));

            // Never serve anything outside of the published folder; unknown routes fall back to the SPA shell.
            bool isInsideRoot = path.StartsWith(_webRoot, StringComparison.OrdinalIgnoreCase);
            if (!isInsideRoot || !File.Exists(path))
            {
                path = Path.Combine(_webRoot, "index.html");
            }

            byte[] content = await File.ReadAllBytesAsync(path);
            context.Response.ContentType = ContentTypes.GetValueOrDefault(Path.GetExtension(path), "application/octet-stream");
            context.Response.ContentLength64 = content.Length;
            await context.Response.OutputStream.WriteAsync(content);
        }
        catch (Exception)
        {
            context.Response.StatusCode = 500;
        }
        finally
        {
            context.Response.Close();
        }
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();
        _listener.Close();

        try
        {
            await _loop;
        }
        catch (Exception)
        {
            // The listener is closing; nothing left to observe.
        }

        _cts.Dispose();
    }
}
