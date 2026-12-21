using System.Text;

namespace GeminiStudio.Core.Prompts;

public static class PromptBuilder
{
    public static string Build(PromptTemplate template, IReadOnlyDictionary<string, string> values)
    {
        var result = new StringBuilder(template.BasePrompt);
        foreach (var parameter in template.Parameters)
        {
            var value = values.TryGetValue(parameter.Token, out var v) ? v : parameter.DefaultValue;
            if (string.IsNullOrWhiteSpace(value))
            {
                if (parameter.IsOptional)
                {
                    continue;
                }
                value = parameter.DefaultValue ?? string.Empty;
            }
            var formatted = parameter.FormatValue(value);
            if (parameter.Kind == PromptParameterKind.CheckList)
            {
                formatted = string.Join(", ",
                    value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            }
            if (string.IsNullOrWhiteSpace(formatted))
            {
                continue;
            }
            result.Replace("{{" + parameter.Token + "}}", formatted);
        }
        var text = result.ToString();
        text = string.Join(" ", text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        while (text.Contains("  "))
        {
            text = text.Replace("  ", " ");
        }
        return text.Trim().TrimEnd(',').Trim();
    }

    public static Dictionary<string, string> DefaultValues(PromptTemplate template)
    {
        var values = new Dictionary<string, string>();
        foreach (var parameter in template.Parameters)
        {
            values[parameter.Token] = parameter.Kind == PromptParameterKind.Slider
                ? ((parameter.Min + parameter.Max) / 2).ToString("0.#")
                : parameter.DefaultValue ?? string.Empty;
        }
        return values;
    }
}
