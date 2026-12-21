using System.ComponentModel;
using System.Globalization;

namespace GeminiStudio.Core.Localization;

/// <summary>
/// Holds the active UI language and exposes translated strings.
/// Bindings in XAML use the indexer, so raising "Item[]" refreshes them live.
/// </summary>
public sealed class LocalizationService : INotifyPropertyChanged
{
    public const string Dutch = "nl";
    public const string English = "en";

    private static readonly CultureInfo DutchCulture = CultureInfo.GetCultureInfo("nl-NL");
    private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en-US");

    private string _language = Dutch;

    public static LocalizationService Instance { get; } = new();

    private LocalizationService()
    {
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler? LanguageChanged;

    public string Language
    {
        get => _language;
        set => SetLanguage(value);
    }

    public bool IsDutch => _language == Dutch;

    public bool IsEnglish => _language == English;

    public CultureInfo Culture => IsDutch ? DutchCulture : EnglishCulture;

    public string this[string key] => Get(key);

    public static string T(string key) => Instance.Get(key);

    public static string Format(string key, params object?[] args) =>
        string.Format(Instance.Culture, Instance.Get(key), args);

    public string Get(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return string.Empty;
        }

        if (!Strings.Ui.TryGetValue(key, out var entry))
        {
            return key;
        }

        return IsDutch ? entry.Nl : entry.En;
    }

    /// <summary>
    /// Translates well-known Dutch literals (template names, option values, preset names, ...).
    /// Unknown values are returned unchanged, so user text is never touched.
    /// </summary>
    public string TranslateLiteral(string? value)
    {
        if (string.IsNullOrEmpty(value) || IsDutch)
        {
            return value ?? string.Empty;
        }

        return Strings.Literals.TryGetValue(value, out var translated) ? translated : value;
    }

    /// <summary>
    /// Maps a known English literal back to its Dutch source value (used when
    /// switching back to Dutch after translating editable text parameters).
    /// </summary>
    public string TranslateLiteralFromEnglish(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value ?? string.Empty;
        }

        return Strings.ReverseLiterals.TryGetValue(value, out var original) ? original : value;
    }

    public void SetLanguage(string? language)
    {
        var normalized = Normalize(language);
        if (normalized == _language)
        {
            return;
        }

        _language = normalized;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsDutch)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnglish)));
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public static string Normalize(string? language) =>
        string.Equals(language, English, StringComparison.OrdinalIgnoreCase) ? English : Dutch;
}
