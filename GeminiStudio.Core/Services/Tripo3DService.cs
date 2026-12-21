using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.Core.Services;

public sealed class TripoApiException : Exception
{
    public int StatusCode { get; }
    public string? ApiCode { get; }

    public TripoApiException(int statusCode, string message, string? apiCode = null) : base(message)
    {
        StatusCode = statusCode;
        ApiCode = apiCode;
    }
}

public sealed record TripoProgress(string Message, int Percent = 0);

public sealed record TripoResult(
    string ModelPath,
    string TaskId,
    double CreditsConsumed,
    string? PreviewUrl,
    long SizeBytes);

public sealed record TripoQualityPreset(
    string Label,
    string TextureQuality,
    string GeometryQuality,
    int EstimatedCredits)
{
    public static IReadOnlyList<TripoQualityPreset> All { get; } = new[]
    {
        new TripoQualityPreset("Standaard", "standard", "standard", 30),
        new TripoQualityPreset("HD-textuur", "detailed", "standard", 40),
        new TripoQualityPreset("HD-geometrie", "standard", "detailed", 50),
        new TripoQualityPreset("HD-textuur + geometrie", "detailed", "detailed", 60)
    };
}

public sealed class Tripo3DService : IDisposable
{
    public const string BaseUrl = "https://openapi.tripo3d.ai/v3";
    private const string ModelVersion = "v3.1-20260211";
    private const int MaxImageBytes = 20 * 1024 * 1024;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan TaskTimeout = TimeSpan.FromMinutes(15);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private string _apiKey;

    public Tripo3DService(string apiKey)
    {
        _apiKey = apiKey?.Trim() ?? string.Empty;
        _http = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(15)
        };
    }

    public void SetApiKey(string apiKey)
    {
        _apiKey = apiKey?.Trim() ?? string.Empty;
    }

    public async Task<TripoResult> GenerateAsync(
        byte[] imageBytes,
        string mimeType,
        TripoQualityPreset quality,
        IProgress<TripoProgress>? progress,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new TripoApiException(0, LocalizationService.T("Tripo_NoKey"));
        }

        if (!_apiKey.StartsWith("tsk_", StringComparison.OrdinalIgnoreCase))
        {
            throw new TripoApiException(
                0,
                LocalizationService.T("Tripo_InvalidKey"));
        }

        if (imageBytes is not { Length: > 0 })
        {
            throw new TripoApiException(0, LocalizationService.T("Tripo_NoPhoto"));
        }

        if (imageBytes.Length > MaxImageBytes)
        {
            throw new TripoApiException(0, LocalizationService.T("Tripo_PhotoTooLarge"));
        }

        if (string.IsNullOrWhiteSpace(mimeType))
        {
            mimeType = "image/png";
        }

        try
        {
            progress?.Report(new TripoProgress(LocalizationService.T("Tripo_Uploading")));
            var fileToken = await UploadFileAsync(imageBytes, mimeType, ct);

            progress?.Report(new TripoProgress(LocalizationService.T("Tripo_StartingTask")));
            var taskId = await CreateTaskAsync(fileToken, quality, ct);

            progress?.Report(new TripoProgress(LocalizationService.T("Tripo_Generating")));
            var task = await WaitForTaskAsync(taskId, progress, ct);

            var modelUrl = task.Output?.ModelUrl;
            if (string.IsNullOrWhiteSpace(modelUrl))
            {
                modelUrl = task.Output?.PbrModelUrl;
            }
            if (string.IsNullOrWhiteSpace(modelUrl))
            {
                throw new TripoApiException(200, LocalizationService.T("Tripo_NoModelUrl"));
            }

            progress?.Report(new TripoProgress(LocalizationService.T("Tripo_Downloading"), 100));
            var path = await DownloadModelAsync(modelUrl, taskId, ct);
            var size = new FileInfo(path).Length;
            progress?.Report(new TripoProgress(LocalizationService.T("Tripo_Downloaded"), 100));

            return new TripoResult(
                path,
                taskId,
                task.CreditsConsumed ?? 0,
                task.Output?.RenderedImageUrl,
                size);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            throw new TripoApiException(0, LocalizationService.T("Tripo_Timeout"));
        }
        catch (HttpRequestException ex)
        {
            throw new TripoApiException(0, LocalizationService.Format("Tripo_Unreachable", ex.Message));
        }
    }

    private async Task<string> UploadFileAsync(byte[] imageBytes, string mimeType, CancellationToken ct)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(imageBytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
        var extension = mimeType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) ? ".jpg" : ".png";
        form.Add(file, "file", "photo" + extension);

        using var request = new HttpRequestMessage(HttpMethod.Post, BaseUrl + "/files") { Content = form };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        using var response = await _http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        var data = ParseData<UploadData>(json, response);
        if (string.IsNullOrWhiteSpace(data.FileToken))
        {
            throw new TripoApiException(200, LocalizationService.T("Tripo_NoFileToken"));
        }
        return data.FileToken;
    }

    private async Task<string> CreateTaskAsync(string fileToken, TripoQualityPreset quality, CancellationToken ct)
    {
        var payload = new Dictionary<string, object?>
        {
            ["input"] = fileToken,
            ["model"] = ModelVersion,
            ["texture"] = true,
            ["pbr"] = true,
            ["texture_version"] = "v3.5-20260815",
            ["texture_quality"] = quality.TextureQuality,
            ["geometry_quality"] = quality.GeometryQuality,
            ["face_limit"] = 100_000,
            ["auto_size"] = true,
            ["enable_image_autofix"] = true
        };

        using var content = new StringContent(
            JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(HttpMethod.Post, BaseUrl + "/generation/image-to-model")
        {
            Content = content
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        using var response = await _http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        var data = ParseData<CreateTaskData>(json, response);
        if (string.IsNullOrWhiteSpace(data.TaskId))
        {
            throw new TripoApiException(200, LocalizationService.T("Tripo_NoTaskId"));
        }
        return data.TaskId;
    }

    private async Task<TaskData> WaitForTaskAsync(
        string taskId,
        IProgress<TripoProgress>? progress,
        CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var lastPercent = -1;

        while (true)
        {
            ct.ThrowIfCancellationRequested();

            using var request = new HttpRequestMessage(
                HttpMethod.Get, BaseUrl + "/tasks/" + Uri.EscapeDataString(taskId));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _http.SendAsync(request, ct);
            var json = await response.Content.ReadAsStringAsync(ct);
            var data = ParseData<TaskData>(json, response);

            var status = (data.Status ?? string.Empty).Trim().ToLowerInvariant();
            var percent = (int)Math.Round(Math.Clamp(data.Progress ?? 0, 0, 100));
            if (percent != lastPercent)
            {
                lastPercent = percent;
                progress?.Report(new TripoProgress(LocalizationService.Format("Tripo_GeneratingPercent", percent), percent));
            }

            switch (status)
            {
                case "success":
                    return data;
                case "failed":
                case "cancelled":
                case "canceled":
                case "banned":
                case "expired":
                    throw new TripoApiException(
                        200,
                        LocalizationService.Format("Tripo_TaskFailed", string.IsNullOrWhiteSpace(data.ErrorMessage)
                            ? status
                            : data.ErrorMessage));
            }

            if (DateTime.UtcNow - started > TaskTimeout)
            {
                throw new TripoApiException(0, LocalizationService.T("Tripo_TaskTooLong"));
            }

            await Task.Delay(PollInterval, ct);
        }
    }

    private async Task<string> DownloadModelAsync(string url, string taskId, CancellationToken ct)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GeminiStudio", "models");
        Directory.CreateDirectory(folder);

        var safeId = new string(taskId.Where(char.IsLetterOrDigit).ToArray());
        if (safeId.Length > 40)
        {
            safeId = safeId[..40];
        }
        if (safeId.Length == 0)
        {
            safeId = "model";
        }

        var path = Path.Combine(folder, $"tripo_{safeId}_{DateTime.Now:yyyyMMdd_HHmmss}.glb");
        using var response = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new TripoApiException(
                (int)response.StatusCode,
                LocalizationService.Format("Tripo_DownloadFailed", (int)response.StatusCode));
        }

        await using (var stream = File.Create(path))
        {
            await response.Content.CopyToAsync(stream, ct);
        }

        var size = new FileInfo(path).Length;
        if (size < 1024)
        {
            try
            {
                File.Delete(path);
            }
            catch
            {
            }
            throw new TripoApiException(0, LocalizationService.T("Tripo_EmptyModel"));
        }

        return path;
    }

    private static T ParseData<T>(string json, HttpResponseMessage response)
    {
        TripoResponse<T>? envelope = null;
        try
        {
            envelope = JsonSerializer.Deserialize<TripoResponse<T>>(json, JsonOptions);
        }
        catch (JsonException)
        {
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new TripoApiException(
                (int)response.StatusCode,
                FriendlyHttpError((int)response.StatusCode, envelope?.Message));
        }

        if (envelope is null)
        {
            throw new TripoApiException(200, LocalizationService.T("Tripo_Unreadable"));
        }

        if (envelope.Code != 0)
        {
            var message = string.IsNullOrWhiteSpace(envelope.Message)
                ? LocalizationService.T("Tripo_ApiError")
                : envelope.Message;
            throw new TripoApiException(200, EnhanceCreditMessage(message), envelope.Code.ToString());
        }

        if (envelope.Data is null)
        {
            throw new TripoApiException(200, LocalizationService.T("Tripo_NoData"));
        }

        return envelope.Data;
    }

    private static string FriendlyHttpError(int status, string? message)
    {
        return status switch
        {
            (int)HttpStatusCode.Unauthorized => LocalizationService.T("Tripo_InvalidKeyHttp"),
            (int)HttpStatusCode.PaymentRequired => LocalizationService.T("Tripo_NoCredits"),
            (int)HttpStatusCode.TooManyRequests => LocalizationService.T("Tripo_TooMany"),
            _ => string.IsNullOrWhiteSpace(message)
                ? LocalizationService.Format("Tripo_HttpError", status)
                : EnhanceCreditMessage(message)
        };
    }

    private static string EnhanceCreditMessage(string message)
    {
        if (message.Contains("credit", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("balance", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("quota", StringComparison.OrdinalIgnoreCase))
        {
            return message.TrimEnd('.') + LocalizationService.T("Tripo_BuyCreditsSuffix");
        }
        return message;
    }

    private sealed class TripoResponse<T>
    {
        public int Code { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }

    private sealed class UploadData
    {
        public string? FileToken { get; set; }
    }

    private sealed class CreateTaskData
    {
        public string? TaskId { get; set; }
    }

    private sealed class TaskData
    {
        public string? TaskId { get; set; }
        public string? Status { get; set; }
        public double? Progress { get; set; }
        public double? CreditsConsumed { get; set; }
        public string? ErrorMessage { get; set; }
        public TaskOutput? Output { get; set; }
    }

    private sealed class TaskOutput
    {
        public string? ModelUrl { get; set; }
        public string? PbrModelUrl { get; set; }
        public string? RenderedImageUrl { get; set; }
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}
