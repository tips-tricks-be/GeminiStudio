using System.Text;
using System.Text.Json;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Models;
using GeminiStudio.Core.Settings;

namespace GeminiStudio.Core.Services;

public sealed class ImageAnalysisService
{
    private readonly GeminiClient _client;
    private readonly AppSettings _settings;

    public ImageAnalysisService(GeminiClient client, AppSettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public async Task<AnalysisResult> MixPromptsAsync(string promptA, string promptB, CancellationToken ct)
    {
        var instruction =
            "Combine the two image prompts below into one single, coherent image prompt.\n" +
            "Keep the visual elements of both that do not conflict. If they conflict, choose the most specific detail.\n" +
            "Return only the final prompt, in the same language as the prompts (Dutch if Dutch), " +
            "as one paragraph without quotes, headings or extra explanation.\n\n" +
            "Prompt A:\n" + promptA + "\n\nPrompt B:\n" + promptB;

        var body = new Dictionary<string, object?>
        {
            ["contents"] = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[] { new { text = instruction } }
                }
            },
            ["generationConfig"] = new
            {
                temperature = 0.7,
                maxOutputTokens = 1024
            }
        };

        using var doc = await _client.PostAsync(_settings.AnalysisModel, body, ct);
        var builder = new StringBuilder();
        if (doc.RootElement.TryGetProperty("candidates", out var candidates))
        {
            foreach (var candidate in candidates.EnumerateArray())
            {
                if (!candidate.TryGetProperty("content", out var content) ||
                    !content.TryGetProperty("parts", out var parts))
                {
                    continue;
                }
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var text))
                    {
                        builder.Append(text.GetString());
                    }
                }
            }
        }
        var result = builder.ToString().Trim();
        if (string.IsNullOrEmpty(result))
        {
            throw new GeminiApiException(0, LocalizationService.T("Analysis_NoResponse"));
        }
        return new AnalysisResult { Text = result, Usage = UsageInfo.FromJson(doc.RootElement) };
    }

    public async Task<AnalysisResult> AnalyzeAsync(
        byte[] image,
        string mimeType,
        string instruction,
        CancellationToken ct)
    {
        var body = new Dictionary<string, object?>
        {
            ["contents"] = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new
                        {
                            inline_data = new
                            {
                                mime_type = mimeType,
                                data = Convert.ToBase64String(image)
                            }
                        },
                        new { text = string.IsNullOrWhiteSpace(instruction) ? LocalizationService.T("Analysis_DefaultInstruction") : instruction }
                    }
                }
            },
            ["generationConfig"] = new
            {
                temperature = 0.4,
                maxOutputTokens = 4096
            }
        };

        using var doc = await _client.PostAsync(_settings.AnalysisModel, body, ct);
        var builder = new StringBuilder();
        if (doc.RootElement.TryGetProperty("candidates", out var candidates))
        {
            foreach (var candidate in candidates.EnumerateArray())
            {
                if (!candidate.TryGetProperty("content", out var content) ||
                    !content.TryGetProperty("parts", out var parts))
                {
                    continue;
                }
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var text))
                    {
                        builder.Append(text.GetString());
                    }
                }
            }
        }
        var result = builder.ToString().Trim();
        if (string.IsNullOrEmpty(result))
        {
            throw new GeminiApiException(0, LocalizationService.T("Analysis_NoResponse"));
        }
        return new AnalysisResult { Text = result, Usage = UsageInfo.FromJson(doc.RootElement) };
    }
}
