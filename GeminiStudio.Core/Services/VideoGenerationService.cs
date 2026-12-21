using System.Text.Json;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Models;
using GeminiStudio.Core.Settings;

namespace GeminiStudio.Core.Services;

public sealed class VideoGenerationService
{
    private readonly GeminiClient _client;
    private readonly AppSettings _settings;

    public VideoGenerationService(GeminiClient client, AppSettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public Task<VideoGenerationResult> GenerateAsync(
        string prompt,
        VideoResolution resolution,
        int durationSeconds,
        byte[]? referenceImage,
        string? referenceMimeType,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        return GenerateAsync(
            prompt, resolution, durationSeconds, referenceImage, referenceMimeType,
            null, null, progress, ct);
    }

    public async Task<VideoGenerationResult> GenerateAsync(
        string prompt,
        VideoResolution resolution,
        int durationSeconds,
        byte[]? firstFrame,
        string? firstFrameMimeType,
        byte[]? lastFrame,
        string? lastFrameMimeType,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        if (lastFrame is { Length: > 0 } && firstFrame is not { Length: > 0 })
        {
            throw new ArgumentException(
                LocalizationService.T("Video_EndWithoutStart"),
                nameof(lastFrame));
        }

        if (_settings.VideoModel.Contains("omni", StringComparison.OrdinalIgnoreCase))
        {
            return await GenerateViaInteractionsAsync(
                prompt, resolution, durationSeconds, firstFrame, firstFrameMimeType,
                lastFrame, lastFrameMimeType, progress, ct);
        }
        return await GenerateViaVeoAsync(
            prompt, resolution, durationSeconds, firstFrame, firstFrameMimeType,
            lastFrame, lastFrameMimeType, progress, ct);
    }

    private async Task<VideoGenerationResult> GenerateViaInteractionsAsync(
        string prompt,
        VideoResolution resolution,
        int durationSeconds,
        byte[]? firstFrame,
        string? firstFrameMimeType,
        byte[]? lastFrame,
        string? lastFrameMimeType,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        var hasFirstFrame = firstFrame is { Length: > 0 };
        var hasLastFrame = lastFrame is { Length: > 0 };
        var duration = hasLastFrame
            ? Math.Clamp(durationSeconds, 3, 10)
            : Math.Clamp(durationSeconds, 3, 15);

        var input = new List<object>();
        if (hasFirstFrame)
        {
            input.Add(new
            {
                type = "image",
                data = Convert.ToBase64String(firstFrame!),
                mime_type = firstFrameMimeType ?? "image/png"
            });
        }
        if (hasLastFrame)
        {
            input.Add(new
            {
                type = "image",
                data = Convert.ToBase64String(lastFrame!),
                mime_type = lastFrameMimeType ?? "image/png"
            });
        }
        input.Add(new { type = "text", text = BuildFramePrompt(prompt, hasFirstFrame, hasLastFrame) });

        var body = new Dictionary<string, object?>
        {
            ["model"] = _settings.VideoModel,
            ["input"] = input,
            ["response_format"] = new Dictionary<string, object>
            {
                ["type"] = "video",
                ["aspect_ratio"] = "16:9",
                ["resolution"] = resolution == VideoResolution.R1080p ? "1080p" : "720p",
                ["duration"] = duration + "s"
            }
        };

        progress?.Report(LocalizationService.T("Video_SendingRequest"));
        using var startDoc = await _client.PostInteractionsAsync(body, ct);
        var root = startDoc.RootElement;

        var completed = await TryReadInteractionVideo(root, ct);
        if (completed is not null)
        {
            progress?.Report(LocalizationService.T("Video_Received"));
            return completed;
        }

        var status = FindStringProperty(root, "status") ?? string.Empty;
        var id = root.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
        if (string.IsNullOrEmpty(id))
        {
            throw new GeminiApiException(0, LocalizationService.Format("Video_UnexpectedInteraction", Truncate(root)));
        }

        var polls = 0;
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(8), ct);
            polls++;
            progress?.Report(LocalizationService.Format("Video_PollingWithStatus", polls, status));
            using var opDoc = await _client.GetInteractionAsync(id, ct);
            var interaction = opDoc.RootElement;
            status = FindStringProperty(interaction, "status") ?? status;

            if (status.Equals("failed", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("error", StringComparison.OrdinalIgnoreCase))
            {
                throw new GeminiApiException(0, LocalizationService.Format("Video_Failed", Truncate(interaction)));
            }
            if (status.Equals("completed", StringComparison.OrdinalIgnoreCase))
            {
                var video = await TryReadInteractionVideo(interaction, ct);
                if (video is not null)
                {
                    return video;
                }
                throw new GeminiApiException(0, LocalizationService.T("Video_NoVideoInInteraction"));
            }
        }
        throw new OperationCanceledException(ct);
    }

    private async Task<VideoGenerationResult> GenerateViaVeoAsync(
        string prompt,
        VideoResolution resolution,
        int durationSeconds,
        byte[]? firstFrame,
        string? firstFrameMimeType,
        byte[]? lastFrame,
        string? lastFrameMimeType,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        var duration = Math.Clamp(durationSeconds, 4, 8);
        var instanceBody = new Dictionary<string, object?>();
        if (firstFrame is { Length: > 0 })
        {
            instanceBody["image"] = new
            {
                inlineData = new
                {
                    mimeType = firstFrameMimeType ?? "image/png",
                    data = Convert.ToBase64String(firstFrame)
                }
            };
        }
        if (lastFrame is { Length: > 0 })
        {
            instanceBody["lastFrame"] = new
            {
                inlineData = new
                {
                    mimeType = lastFrameMimeType ?? "image/png",
                    data = Convert.ToBase64String(lastFrame)
                }
            };
        }
        instanceBody["prompt"] = prompt;

        var body = new Dictionary<string, object?>
        {
            ["instances"] = new object[] { instanceBody },
            ["parameters"] = new Dictionary<string, object>
            {
                ["aspectRatio"] = "16:9",
                ["resolution"] = resolution == VideoResolution.R1080p ? "1080p" : "720p",
                ["durationSeconds"] = duration
            }
        };

        progress?.Report(LocalizationService.T("Video_SendingRequestShort"));
        using var startDoc = await _client.PostOperationAsync(_settings.VideoModel, body, ct);
        var root = startDoc.RootElement;

        var direct = await TryReadVideoAsync(root, ct);
        if (direct is not null)
        {
            progress?.Report(LocalizationService.T("Video_Received"));
            return direct;
        }

        var operationName = FindOperationName(root);
        if (operationName is null)
        {
            throw new GeminiApiException(0, LocalizationService.Format("Video_UnexpectedResponse", Truncate(root)));
        }

        var polls = 0;
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(8), ct);
            polls++;
            progress?.Report(LocalizationService.Format("Video_Polling", polls));
            using var opDoc = await _client.GetOperationAsync(operationName, ct);
            var op = opDoc.RootElement;

            if (op.TryGetProperty("error", out var opError))
            {
                throw new GeminiApiException(0, LocalizationService.Format("Video_Failed", ErrorMessage(opError)));
            }
            if (op.TryGetProperty("done", out var done) && done.GetBoolean())
            {
                var video = await TryReadVideoAsync(op, ct);
                if (video is not null)
                {
                    return video;
                }
                throw new GeminiApiException(0, LocalizationService.T("Video_NoVideoInOperation"));
            }
        }
        throw new OperationCanceledException(ct);
    }

    private async Task<VideoGenerationResult?> TryReadInteractionVideo(JsonElement root, CancellationToken ct)
    {
        var videoElement = FindVideoContent(root);
        if (videoElement is null)
        {
            return null;
        }
        var element = videoElement.Value;
        var mimeType = "video/mp4";
        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty("mime_type", out var mime) ||
                element.TryGetProperty("mimeType", out mime))
            {
                mimeType = mime.GetString() ?? mimeType;
            }
            if (element.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.String)
            {
                var bytes = Convert.FromBase64String(data.GetString()!);
                if (bytes.Length > 0)
                {
                    return new VideoGenerationResult { VideoData = bytes, MimeType = mimeType };
                }
            }
            if (element.TryGetProperty("uri", out var uri) && uri.ValueKind == JsonValueKind.String)
            {
                var uriText = uri.GetString();
                if (!string.IsNullOrEmpty(uriText))
                {
                    var bytes = await _client.DownloadAsync(uriText, ct);
                    if (bytes.Length > 0)
                    {
                        return new VideoGenerationResult { VideoData = bytes, MimeType = mimeType };
                    }
                }
            }
        }
        return null;
    }

    private static JsonElement? FindVideoContent(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var isVideo = (element.TryGetProperty("type", out var type) &&
                           type.ValueKind == JsonValueKind.String &&
                           type.GetString() is "video") ||
                          (element.TryGetProperty("mime_type", out var mime) &&
                           mime.ValueKind == JsonValueKind.String &&
                           mime.GetString()?.StartsWith("video/") == true);
            if (isVideo &&
                (element.TryGetProperty("data", out _) || element.TryGetProperty("uri", out _)))
            {
                return element;
            }
            foreach (var property in element.EnumerateObject())
            {
                var nested = FindVideoContent(property.Value);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nested = FindVideoContent(item);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        return null;
    }

    private async Task<VideoGenerationResult?> TryReadVideoAsync(JsonElement root, CancellationToken ct)
    {
        var uri = FindVideoUri(root);
        if (uri is null)
        {
            return null;
        }
        byte[] data;
        if (uri.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            data = await _client.DownloadAsync(uri, ct);
        }
        else if (File.Exists(uri))
        {
            data = await File.ReadAllBytesAsync(uri, ct);
        }
        else
        {
            return null;
        }
        if (data.Length == 0)
        {
            return null;
        }
        var mimeType = "video/mp4";
        var mime = FindStringProperty(root, "mimeType");
        if (!string.IsNullOrEmpty(mime))
        {
            mimeType = mime;
        }
        return new VideoGenerationResult { VideoData = data, MimeType = mimeType };
    }

    private static string? FindStringProperty(JsonElement element, string propertyName)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (property.NameEquals(propertyName) && property.Value.ValueKind == JsonValueKind.String)
                {
                    return property.Value.GetString();
                }
                var nested = FindStringProperty(property.Value, propertyName);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nested = FindStringProperty(item, propertyName);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        return null;
    }

    private static string? FindVideoUri(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (property.NameEquals("uri") || property.NameEquals("fileUri"))
                {
                    var uri = property.Value.GetString();
                    if (!string.IsNullOrEmpty(uri) &&
                        (uri.StartsWith("http", StringComparison.OrdinalIgnoreCase) || Path.IsPathRooted(uri)))
                    {
                        return uri;
                    }
                }
                var nested = FindVideoUri(property.Value);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nested = FindVideoUri(item);
                if (nested is not null)
                {
                    return nested;
                }
            }
        }
        return null;
    }

    private static string? FindOperationName(JsonElement root)
    {
        if (root.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String)
        {
            return name.GetString();
        }
        return null;
    }

    private static string BuildFramePrompt(string prompt, bool hasFirstFrame, bool hasLastFrame)
    {
        if (hasFirstFrame && hasLastFrame)
        {
            return "Use the first image as the starting frame and the second image as the final frame. " +
                   "Create one smooth, continuous shot that transitions naturally from the first image " +
                   "to the last image. " + prompt;
        }
        if (hasFirstFrame)
        {
            return "Use this image as the starting frame. " + prompt;
        }
        return prompt;
    }

    private static string ErrorMessage(JsonElement error)
    {
        return error.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String
            ? msg.GetString() ?? error.GetRawText()
            : error.GetRawText();
    }

    private static string Truncate(JsonElement root)
    {
        var text = root.GetRawText();
        return text.Length > 500 ? text[..500] : text;
    }
}
