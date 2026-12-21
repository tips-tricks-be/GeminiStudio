using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GeminiStudio.Core.Services;

public sealed class GeminiApiException : Exception
{
    public int StatusCode { get; }

    public GeminiApiException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public sealed class GeminiClient : IDisposable
{
    public const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta";

    private readonly HttpClient _http;
    private string _apiKey;

    public GeminiClient(string apiKey)
    {
        _apiKey = apiKey;
        _http = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10)
        };
    }

    public void SetApiKey(string apiKey)
    {
        _apiKey = apiKey;
    }

    public async Task<JsonDocument> PostAsync(string model, object body, CancellationToken ct)
    {
        var url = $"{BaseUrl}/models/{model}:generateContent";
        return await SendAsync(url, body, ct);
    }

    public async Task<JsonDocument> PostOperationAsync(string model, object body, CancellationToken ct)
    {
        var url = $"{BaseUrl}/models/{model}:predictLongRunning";
        return await SendAsync(url, body, ct);
    }

    public async Task<JsonDocument> PostInteractionsAsync(object body, CancellationToken ct)
    {
        var url = $"{BaseUrl}/interactions";
        return await SendAsync(url, body, ct);
    }

    public async Task<JsonDocument> GetInteractionAsync(string interactionId, CancellationToken ct)
    {
        var url = $"{BaseUrl}/interactions/{interactionId}";
        return await GetJsonAsync(url, ct);
    }

    public async Task<JsonDocument> GetOperationAsync(string operationName, CancellationToken ct)
    {
        var url = $"{BaseUrl}/{operationName}";
        return await GetJsonAsync(url, ct);
    }

    private async Task<JsonDocument> GetJsonAsync(string url, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("x-goog-api-key", _apiKey);
        var response = await _http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new GeminiApiException((int)response.StatusCode, ExtractError(json, response));
        }
        return JsonDocument.Parse(json);
    }

    public async Task<byte[]> DownloadAsync(string uri, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.Add("x-goog-api-key", _apiKey);
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync(ct);
            throw new GeminiApiException((int)response.StatusCode, ExtractError(json, response));
        }
        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    private async Task<JsonDocument> SendAsync(string url, object body, CancellationToken ct)
    {
        var payload = JsonSerializer.Serialize(body);
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        request.Headers.Add("x-goog-api-key", _apiKey);
        var response = await _http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new GeminiApiException((int)response.StatusCode, ExtractError(json, response));
        }
        return JsonDocument.Parse(json);
    }

    private static string ExtractError(string json, HttpResponseMessage response)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                if (error.TryGetProperty("message", out var message))
                {
                    return message.GetString() ?? response.ReasonPhrase ?? "API error";
                }
            }
        }
        catch
        {
        }
        return $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}";
    }
    public void Dispose()
    {
        _http.Dispose();
    }
}
