namespace GeminiStudio.Core.Models;

public sealed class UsageInfo
{
    public int PromptTokens { get; init; }
    public int CandidatesTokens { get; init; }
    public int TotalTokens { get; init; }

    public static UsageInfo Empty { get; } = new();

    public static UsageInfo FromJson(System.Text.Json.JsonElement root)
    {
        if (!root.TryGetProperty("usageMetadata", out var usage) &&
            !root.TryGetProperty("usage_metadata", out usage))
        {
            return Empty;
        }
        return new UsageInfo
        {
            PromptTokens = ReadInt(usage, "promptTokenCount", "prompt_token_count"),
            CandidatesTokens = ReadInt(usage, "candidatesTokenCount", "candidates_token_count"),
            TotalTokens = ReadInt(usage, "totalTokenCount", "total_token_count")
        };
    }

    private static int ReadInt(System.Text.Json.JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (element.TryGetProperty(name, out var value) && value.ValueKind == System.Text.Json.JsonValueKind.Number)
            {
                return value.GetInt32();
            }
        }
        return 0;
    }
}

public sealed class GeneratedImage
{
    public byte[] Data { get; init; } = Array.Empty<byte>();
    public string MimeType { get; init; } = "image/png";
    public string FileExtension => MimeType switch
    {
        "image/jpeg" => ".jpg",
        "image/webp" => ".webp",
        _ => ".png"
    };
}

public sealed class ImageGenerationResult
{
    public IReadOnlyList<GeneratedImage> Images { get; init; } = Array.Empty<GeneratedImage>();
    public string? TextResponse { get; init; }
    public UsageInfo Usage { get; init; } = UsageInfo.Empty;
}

public sealed class AnalysisResult
{
    public string Text { get; init; } = string.Empty;
    public UsageInfo Usage { get; init; } = UsageInfo.Empty;
}

public sealed class VideoGenerationResult
{
    public byte[] VideoData { get; init; } = Array.Empty<byte>();
    public string MimeType { get; init; } = "video/mp4";
    public UsageInfo Usage { get; init; } = UsageInfo.Empty;
}

public enum AspectRatio
{
    Square1x1,
    Landscape16x9,
    Portrait9x16,
    Landscape4x3,
    Portrait3x4,
    Landscape3x2,
    Portrait2x3
}

public static class AspectRatioExtensions
{
    public static string ToApiValue(this AspectRatio ratio) => ratio switch
    {
        AspectRatio.Square1x1 => "1:1",
        AspectRatio.Landscape16x9 => "16:9",
        AspectRatio.Portrait9x16 => "9:16",
        AspectRatio.Landscape4x3 => "4:3",
        AspectRatio.Portrait3x4 => "3:4",
        AspectRatio.Landscape3x2 => "3:2",
        AspectRatio.Portrait2x3 => "2:3",
        _ => "1:1"
    };
}

public enum VideoResolution
{
    R720p,
    R1080p
}
