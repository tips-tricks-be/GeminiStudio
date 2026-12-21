using System.Windows.Media;

namespace GeminiStudio.App.Models;

public sealed class PromptPreset
{
    public string Name { get; init; } = string.Empty;

    public string Prompt { get; init; } = string.Empty;

    public string Category { get; init; } = "Beeld";

    public string Glyph { get; init; } = string.Empty;

    public Geometry? Icon { get; init; }

    public bool IsUserPreset { get; init; }

    public bool HasGlyph => Glyph.Length > 0;
}
