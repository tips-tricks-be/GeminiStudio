using System.Text.Json;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Models;
using GeminiStudio.Core.Settings;

namespace GeminiStudio.Core.Services;

public sealed class ImageGenerationService
{
    private readonly GeminiClient _client;
    private readonly AppSettings _settings;

    public ImageGenerationService(GeminiClient client, AppSettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public async Task<ImageGenerationResult> GenerateAsync(
        string prompt,
        AspectRatio aspectRatio,
        int imageCount,
        byte[]? referenceImage,
        string? referenceMimeType,
        CancellationToken ct)
    {
        var images = new List<GeneratedImage>();
        string? text = null;
        var count = Math.Clamp(imageCount, 1, 4);
        var promptTokens = 0;
        var candidatesTokens = 0;
        var totalTokens = 0;

        for (var i = 0; i < count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var parts = new List<object>();
            if (referenceImage is { Length: > 0 })
            {
                parts.Add(new
                {
                    inline_data = new
                    {
                        mime_type = referenceMimeType ?? "image/png",
                        data = Convert.ToBase64String(referenceImage)
                    }
                });
            }
            parts.Add(new { text = prompt });

            var body = new Dictionary<string, object?>
            {
                ["contents"] = new[]
                {
                    new { role = "user", parts }
                },
                ["generationConfig"] = new Dictionary<string, object?>
                {
                    ["responseModalities"] = new[] { "IMAGE" },
                    ["imageConfig"] = new Dictionary<string, object>
                    {
                        ["aspectRatio"] = aspectRatio.ToApiValue(),
                        ["imageSize"] = "1K"
                    }
                }
            };

            using var doc = await _client.PostAsync(_settings.ImageModel, body, ct);
            var batch = ParseResponse(doc.RootElement);
            images.AddRange(batch.Images);
            if (string.IsNullOrEmpty(text))
            {
                text = batch.TextResponse;
            }
            var usage = UsageInfo.FromJson(doc.RootElement);
            promptTokens += usage.PromptTokens;
            candidatesTokens += usage.CandidatesTokens;
            totalTokens += usage.TotalTokens;
        }

        if (images.Count == 0)
        {
            throw new GeminiApiException(0, LocalizationService.T("Image_NoImage") + " " + (text ?? LocalizationService.T("Image_Quota")));
        }
        return new ImageGenerationResult
        {
            Images = images,
            TextResponse = text,
            Usage = new UsageInfo
            {
                PromptTokens = promptTokens,
                CandidatesTokens = candidatesTokens,
                TotalTokens = totalTokens
            }
        };
    }

    public async Task<ImageGenerationResult> EditAsync(
        byte[] image,
        string mimeType,
        byte[]? mask,
        string instruction,
        string imageSize,
        string? aspectRatio,
        CancellationToken ct)
    {
        var parts = new List<object>
        {
            new
            {
                inline_data = new
                {
                    mime_type = mimeType,
                    data = Convert.ToBase64String(image)
                }
            }
        };
        if (mask is { Length: > 0 })
        {
            parts.Add(new
            {
                inline_data = new
                {
                    mime_type = "image/png",
                    data = Convert.ToBase64String(mask)
                }
            });
        }
        parts.Add(new { text = instruction });

        var body = new Dictionary<string, object?>
        {
            ["contents"] = new[]
            {
                new { role = "user", parts }
            },
            ["generationConfig"] = new Dictionary<string, object?>
            {
                ["responseModalities"] = new[] { "IMAGE" },
                ["imageConfig"] = BuildImageConfig(imageSize, aspectRatio)
            }
        };

        using var doc = await _client.PostAsync(_settings.ImageModel, body, ct);
        var result = ParseResponse(doc.RootElement);
        if (result.Images.Count == 0)
        {
            throw new GeminiApiException(0,
                LocalizationService.T("Image_NoEditedImage") + " " + (result.TextResponse ?? string.Empty));
        }
        return new ImageGenerationResult
        {
            Images = result.Images,
            TextResponse = result.TextResponse,
            Usage = UsageInfo.FromJson(doc.RootElement)
        };
    }

    public async Task<ImageGenerationResult> UpscaleAsync(
        byte[] image,
        string mimeType,
        string imageSize,
        string? aspectRatio,
        CancellationToken ct)
    {
        const string instruction =
            "Upscale this image to the highest possible resolution and enhance fine details, " +
            "textures and edges. Keep the composition, colors, lighting and content exactly identical. " +
            "Do not add or remove any objects, do not change the framing.";
        return await EditAsync(image, mimeType, null, instruction, imageSize, aspectRatio, ct);
    }

    private static Dictionary<string, object> BuildImageConfig(string imageSize, string? aspectRatio)
    {
        var config = new Dictionary<string, object> { ["imageSize"] = imageSize };
        if (!string.IsNullOrWhiteSpace(aspectRatio))
        {
            config["aspectRatio"] = aspectRatio;
        }
        return config;
    }

    private static ImageGenerationResult ParseResponse(JsonElement root)
    {
        var images = new List<GeneratedImage>();
        string? text = null;

        if (root.TryGetProperty("candidates", out var candidates))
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
                    if (part.TryGetProperty("inlineData", out var inline) ||
                        part.TryGetProperty("inline_data", out inline))
                    {
                        var data = inline.GetProperty("data").GetString();
                        var mime = inline.TryGetProperty("mimeType", out var m)
                            ? m.GetString()
                            : inline.TryGetProperty("mime_type", out var m2) ? m2.GetString() : "image/png";
                        if (!string.IsNullOrEmpty(data))
                        {
                            images.Add(new GeneratedImage
                            {
                                Data = Convert.FromBase64String(data),
                                MimeType = mime ?? "image/png"
                            });
                        }
                    }
                    else if (part.TryGetProperty("text", out var partText))
                    {
                        text = string.IsNullOrEmpty(text)
                            ? partText.GetString()
                            : text + "\n" + partText.GetString();
                    }
                }
            }
        }

        return new ImageGenerationResult { Images = images, TextResponse = text };
    }
}
