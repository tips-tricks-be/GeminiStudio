using System.Text;
using System.Text.Json;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Models;
using GeminiStudio.Core.Settings;

namespace GeminiStudio.Core.Services;

public sealed class BlenderScriptResult
{
    public string Script { get; init; } = string.Empty;
    public UsageInfo Usage { get; init; } = new();
}

public sealed class BlenderScriptService
{
    private readonly GeminiClient _client;
    private readonly AppSettings _settings;

    public BlenderScriptService(GeminiClient client, AppSettings settings)
    {
        _client = client;
        _settings = settings;
    }

    public async Task<BlenderScriptResult> GenerateAsync(
        string prompt,
        string style,
        string? texturePath,
        byte[]? photo,
        string? photoMime,
        CancellationToken ct)
    {
        var instruction = BuildInstruction(prompt, style, texturePath);

        var parts = new List<object>();
        if (photo is { Length: > 0 })
        {
            parts.Add(new
            {
                inline_data = new
                {
                    mime_type = string.IsNullOrWhiteSpace(photoMime) ? "image/png" : photoMime,
                    data = Convert.ToBase64String(photo)
                }
            });
        }
        parts.Add(new { text = instruction });

        var body = new Dictionary<string, object?>
        {
            ["contents"] = new[]
            {
                new { role = "user", parts = parts.ToArray() }
            },
            ["generationConfig"] = new
            {
                temperature = 0.2,
                maxOutputTokens = 32768
            }
        };

        Exception? lastError = null;
        for (var attempt = 0; attempt < 2; attempt++)
        {
            using var doc = await _client.PostAsync(_settings.ThreeDModel, body, ct);
            var text = StripCodeFences(ExtractText(doc.RootElement));
            if (IsCompleteScript(text))
            {
                return new BlenderScriptResult
                {
                    Script = text.Trim(),
                    Usage = UsageInfo.FromJson(doc.RootElement)
                };
            }

            lastError = new GeminiApiException(0, DescribeIncomplete(doc.RootElement));
        }

        throw lastError ?? new GeminiApiException(0, LocalizationService.T("Blender_NoUsableScript"));
    }

    public static string BuildImportScript(string glbPath, string collectionName = "GeminiStudio")
    {
        var safePath = glbPath.Replace("\"", "\\\"");
        var safeCollection = collectionName.Replace("\"", "\\\"");
        return
            "import bpy\n" +
            "import os\n\n" +
            "GLB_PATH = r\"" + safePath + "\"\n" +
            "COLLECTION = \"" + safeCollection + "\"\n\n" +
            "if not os.path.exists(GLB_PATH):\n" +
            "    raise FileNotFoundError(GLB_PATH)\n\n" +
            "coll = bpy.data.collections.get(COLLECTION)\n" +
            "if coll is None:\n" +
            "    coll = bpy.data.collections.new(COLLECTION)\n" +
            "if coll.name not in bpy.context.scene.collection.children:\n" +
            "    bpy.context.scene.collection.children.link(coll)\n\n" +
            "# Alleen de vorige GeminiStudio-inhoud opruimen; laat ander werk staan.\n" +
            "for obj in list(coll.objects):\n" +
            "    bpy.data.objects.remove(obj, do_unlink=True)\n\n" +
            "before = set(bpy.data.objects)\n" +
            "bpy.ops.import_scene.gltf(filepath=GLB_PATH)\n" +
            "imported = [obj for obj in bpy.data.objects if obj not in before]\n" +
            "for obj in imported:\n" +
            "    for old_collection in list(obj.users_collection):\n" +
            "        old_collection.objects.unlink(obj)\n" +
            "    coll.objects.link(obj)\n\n" +
            "bpy.context.view_layer.update()\n" +
            "print(\"GEMINI_DONE\")\n";
    }

    private static bool IsCompleteScript(string text)
    {
        return !string.IsNullOrWhiteSpace(text) &&
               text.Length > 200 &&
               text.Contains("bpy", StringComparison.Ordinal) &&
               text.Contains("GEMINI_DONE", StringComparison.Ordinal);
    }

    private static string DescribeIncomplete(JsonElement root)
    {
        var reason = string.Empty;
        if (root.TryGetProperty("candidates", out var candidates))
        {
            foreach (var candidate in candidates.EnumerateArray())
            {
                if (candidate.TryGetProperty("finishReason", out var finish) &&
                    finish.ValueKind == JsonValueKind.String)
                {
                    reason = finish.GetString() ?? string.Empty;
                }
                break;
            }
        }

        return reason == "MAX_TOKENS"
            ? LocalizationService.T("Blender_TooLong")
            : LocalizationService.Format("Blender_Incomplete", reason);
    }

    private static string BuildInstruction(string prompt, string style, string? texturePath)
    {
        var texture = string.IsNullOrWhiteSpace(texturePath) ? string.Empty : texturePath;
        return
            "You are an expert Blender 5.x Python (bpy) developer.\n" +
            "Write ONE complete Python script that builds a 3D model in the CURRENT Blender scene.\n\n" +
            "Rules:\n" +
            "- Output ONLY Python code. No markdown fences, no explanations.\n" +
            "- Target Blender 5.2 with bpy. Prefer mesh primitives, bmesh and modifiers over deprecated APIs.\n" +
            "- Create or reuse a collection named \"GeminiStudio\". Put every object you create into it.\n" +
            "- Remove only objects that are already inside that collection; never delete other user objects.\n" +
            "- Parent all created objects to an Empty named \"GeminiStudioRoot\" placed at the world origin.\n" +
            "- Use metric units. Size the model to roughly 1-2 meters unless the subject implies otherwise, resting on Z=0.\n" +
            "- Give the model a Principled BSDF material.\n" +
            "- If TEXTURE_PATH is not empty, load that image with bpy.data.images.load and use it as Base Color " +
            "through an Image Texture node; UV-unwrap with smart project and set roughness between 0.45 and 0.7.\n" +
            "- Use smooth shading where appropriate. Keep the result under about 100k triangles.\n" +
            "- The script must run without dialogs or add-ons. Wrap risky steps in try/except so it always finishes.\n" +
            "- Print exactly GEMINI_DONE as the last line.\n" +
            "- Put this line near the top, unchanged: TEXTURE_PATH = r\"" + texture + "\"\n\n" +
            "Subject (may be Dutch):\n" + prompt + "\n\n" +
            "Style: " + style + "\n";
    }

    private static string ExtractText(JsonElement root)
    {
        var builder = new StringBuilder();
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
                    if (part.TryGetProperty("text", out var text))
                    {
                        builder.Append(text.GetString());
                    }
                }
            }
        }
        return builder.ToString().Trim();
    }

    private static string StripCodeFences(string text)
    {
        var trimmed = text.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }
        var firstNewline = trimmed.IndexOf('\n');
        if (firstNewline >= 0)
        {
            trimmed = trimmed[(firstNewline + 1)..];
        }
        var end = trimmed.LastIndexOf("```", StringComparison.Ordinal);
        if (end >= 0)
        {
            trimmed = trimmed[..end];
        }
        return trimmed.Trim();
    }
}
