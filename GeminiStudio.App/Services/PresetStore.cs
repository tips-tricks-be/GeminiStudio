using System.IO;
using System.Text.Json;
using GeminiStudio.App.Models;

namespace GeminiStudio.App.Services;

public static class PresetStore
{
    private static string StoreDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GeminiStudio");

    private static string FilePath => Path.Combine(StoreDirectory, "presets.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static List<PromptPreset> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return new List<PromptPreset>();
            }
            var items = JsonSerializer.Deserialize<List<StoredPreset>>(File.ReadAllText(FilePath), JsonOptions);
            if (items is null)
            {
                return new List<PromptPreset>();
            }
            return items
                .Where(item => !string.IsNullOrWhiteSpace(item.Name) && !string.IsNullOrWhiteSpace(item.Prompt))
                .Select(item => new PromptPreset
                {
                    Name = item.Name!,
                    Prompt = item.Prompt!,
                    Category = string.IsNullOrWhiteSpace(item.Category) ? "Beeld" : item.Category!,
                    Glyph = string.IsNullOrWhiteSpace(item.Glyph) ? "\uE734" : item.Glyph!,
                    IsUserPreset = true
                })
                .ToList();
        }
        catch
        {
            return new List<PromptPreset>();
        }
    }

    public static void Save(IEnumerable<PromptPreset> presets)
    {
        try
        {
            System.IO.Directory.CreateDirectory(StoreDirectory);
            var items = presets
                .Where(preset => preset.IsUserPreset)
                .Select(preset => new StoredPreset
                {
                    Name = preset.Name,
                    Prompt = preset.Prompt,
                    Category = preset.Category,
                    Glyph = preset.Glyph
                })
                .ToList();
            File.WriteAllText(FilePath, JsonSerializer.Serialize(items, JsonOptions));
        }
        catch
        {
        }
    }

    private sealed class StoredPreset
    {
        public string? Name { get; set; }
        public string? Prompt { get; set; }
        public string? Category { get; set; }
        public string? Glyph { get; set; }
    }
}
