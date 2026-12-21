namespace GeminiStudio.Core.Prompts;

public enum PromptParameterKind
{
    Text,
    Slider,
    Option,
    CheckList
}

public sealed class PromptParameter
{
    public string Token { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public PromptParameterKind Kind { get; init; }
    public string? DefaultValue { get; init; }
    public double Min { get; init; }
    public double Max { get; init; } = 100;
    public double Step { get; init; } = 1;
    public IReadOnlyList<string> Options { get; init; } = Array.Empty<string>();
    public IReadOnlyDictionary<double, string> SliderLabels { get; init; } =
        new Dictionary<double, string>();
    public bool IsOptional { get; init; }

    public string FormatValue(string value)
    {
        if (Kind == PromptParameterKind.Slider &&
            double.TryParse(value, out var number) &&
            SliderLabels.Count > 0)
        {
            var best = SliderLabels.Keys.OrderBy(k => Math.Abs(k - number)).First();
            if (Math.Abs(best - number) <= Step)
            {
                return SliderLabels[best];
            }
        }
        return value;
    }
}

public sealed class PromptTemplate
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string BasePrompt { get; init; } = string.Empty;
    public IReadOnlyList<PromptParameter> Parameters { get; init; } = Array.Empty<PromptParameter>();
}
