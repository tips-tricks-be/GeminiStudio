using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App.Services;

public sealed record BlenderJob(string Id, string Script);

public sealed record BlenderJobResult(string Id, bool Ok, string Message);

public sealed class BridgeServer : IDisposable
{
    public const int Port = 8765;

    private readonly HttpListener _listener = new();
    private readonly object _jobLock = new();
    private readonly Queue<BlenderJob> _jobs = new();
    private CancellationTokenSource? _cts;
    private Task? _loop;

    public bool IsRunning { get; private set; }

    public event Action<byte[], string>? ImageReceived;
    public event Action<BlenderJobResult>? BlenderJobCompleted;

    public string EnqueueBlenderJob(string script)
    {
        var job = new BlenderJob(Guid.NewGuid().ToString("N"), script);
        lock (_jobLock)
        {
            // Alleen de nieuwste opdracht telt: voorkomt dubbel uitvoeren bij een dubbele klik.
            _jobs.Clear();
            _jobs.Enqueue(job);
        }
        return job.Id;
    }

    public void Start()
    {
        if (IsRunning)
        {
            return;
        }
        try
        {
            _listener.Prefixes.Clear();
            _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
            _listener.Start();
            _cts = new CancellationTokenSource();
            _loop = Task.Run(() => ListenAsync(_cts.Token));
            IsRunning = true;
        }
        catch
        {
            IsRunning = false;
        }
    }

    private async Task ListenAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch
            {
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                continue;
            }

            _ = Task.Run(() => HandleAsync(context, ct), ct);
        }
    }

    private async Task HandleAsync(HttpListenerContext context, CancellationToken ct)
    {
        try
        {
            var method = context.Request.HttpMethod;
            var path = context.Request.Url?.AbsolutePath ?? "/";

            if (method == "GET" && path == "/blender/job")
            {
                await HandleJobRequestAsync(context);
                return;
            }

            if (method != "POST")
            {
                await WriteAsync(context, 405, LocalizationService.T("Bridge_PostOnly"));
                return;
            }

            using var memory = new MemoryStream();
            await context.Request.InputStream.CopyToAsync(memory, ct);
            var data = memory.ToArray();
            if (data.Length == 0)
            {
                await WriteAsync(context, 400, LocalizationService.T("Bridge_Empty"));
                return;
            }

            if (path == "/blender/result")
            {
                HandleJobResult(data);
                await WriteAsync(context, 200, "OK");
                return;
            }

            if (path is "/" or "")
            {
                var mime = context.Request.ContentType ?? "image/png";
                var separator = mime.IndexOf(';');
                if (separator > 0)
                {
                    mime = mime[..separator].Trim();
                }
                if (!mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    mime = DetectMime(data);
                }

                ImageReceived?.Invoke(data, mime);
                await WriteAsync(context, 200, "OK");
                return;
            }

            await WriteAsync(context, 404, LocalizationService.T("Bridge_Unknown"));
        }
        catch
        {
            try
            {
                await WriteAsync(context, 500, LocalizationService.T("Bridge_ProcessError"));
            }
            catch
            {
            }
        }
    }

    private async Task HandleJobRequestAsync(HttpListenerContext context)
    {
        BlenderJob? job;
        lock (_jobLock)
        {
            job = _jobs.Count > 0 ? _jobs.Dequeue() : null;
        }

        if (job is null)
        {
            context.Response.StatusCode = 204;
            context.Response.ContentLength64 = 0;
            context.Response.Close();
            return;
        }

        var json = JsonSerializer.Serialize(new { id = job.Id, script = job.Script });
        await WriteJsonAsync(context, 200, json);
    }

    private void HandleJobResult(byte[] data)
    {
        var id = string.Empty;
        var ok = false;
        var message = string.Empty;
        try
        {
            using var doc = JsonDocument.Parse(data);
            var root = doc.RootElement;
            if (root.TryGetProperty("id", out var idElement))
            {
                id = idElement.GetString() ?? string.Empty;
            }
            if (root.TryGetProperty("ok", out var okElement))
            {
                ok = okElement.ValueKind == JsonValueKind.True;
            }
            if (root.TryGetProperty("message", out var messageElement))
            {
                message = messageElement.GetString() ?? string.Empty;
            }
        }
        catch
        {
        }

        BlenderJobCompleted?.Invoke(new BlenderJobResult(id, ok, message));
    }

    private static string DetectMime(byte[] data)
    {
        if (data.Length > 8 &&
            data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
        {
            return "image/png";
        }
        if (data.Length > 3 && data[0] == 0xFF && data[1] == 0xD8)
        {
            return "image/jpeg";
        }
        return "image/png";
    }

    private static async Task WriteAsync(HttpListenerContext context, int status, string message)
    {
        var bytes = Encoding.UTF8.GetBytes(message);
        context.Response.StatusCode = status;
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;
        await context.Response.OutputStream.WriteAsync(bytes);
        context.Response.Close();
    }

    private static async Task WriteJsonAsync(HttpListenerContext context, int status, string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;
        await context.Response.OutputStream.WriteAsync(bytes);
        context.Response.Close();
    }

    public void Dispose()
    {
        try
        {
            _cts?.Cancel();
            _listener.Stop();
            _listener.Close();
        }
        catch
        {
        }
        IsRunning = false;
    }
}
