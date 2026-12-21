using System.Text.Json;
using System.Text.Json.Serialization;

namespace GeminiStudio.Core.Settings;

public sealed class AppSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string Language { get; set; } = "nl";
    public string ImageModel { get; set; } = "gemini-3.1-flash-image";
    public string AnalysisModel { get; set; } = "gemini-3.5-flash";
    public string VideoModel { get; set; } = "gemini-omni-1.2-flash";
    public string ThreeDModel { get; set; } = "gemini-3.5-flash";

    public string ThreeDProvider { get; set; } = "Gratis";
    public string TripoQuality { get; set; } = "Standaard";
    public string TripoApiKey { get; set; } = string.Empty;

    public double InputPricePerMillion { get; set; } = 0.30;
    public double OutputPricePerMillion { get; set; } = 2.50;
    public double VideoPricePerSecond { get; set; } = 0.07;
    public double VideoPricePerSecondHd { get; set; } = 0.10;
    public double MaxVideoPricePerGeneration { get; set; } = 1.50;
    public string Currency { get; set; } = "EUR";

    private static string SettingsDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GeminiStudio");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
                return settings.Normalize();
            }
        }
        catch
        {
        }
        return new AppSettings();
    }

    private AppSettings Normalize()
    {
        Language = Localization.LocalizationService.Normalize(Language);

        if (string.IsNullOrWhiteSpace(VideoModel) ||
            VideoModel.Contains("veo-3.1", StringComparison.OrdinalIgnoreCase) ||
            VideoModel.Contains("1.1", StringComparison.OrdinalIgnoreCase) ||
            VideoModel.Contains("preview", StringComparison.OrdinalIgnoreCase))
        {
            VideoModel = "gemini-omni-1.2-flash";
        }

        if (string.IsNullOrWhiteSpace(ImageModel))
        {
            ImageModel = "gemini-3.1-flash-image";
        }

        if (string.IsNullOrWhiteSpace(AnalysisModel))
        {
            AnalysisModel = "gemini-3.5-flash";
        }

        if (string.IsNullOrWhiteSpace(ThreeDModel))
        {
            ThreeDModel = "gemini-3.5-flash";
        }

        if (ThreeDProvider is not ("Gratis" or "Tripo"))
        {
            ThreeDProvider = "Gratis";
        }

        if (TripoQuality is not ("Standaard" or "HD-textuur" or "HD-geometrie" or "HD-textuur + geometrie"))
        {
            TripoQuality = "Standaard";
        }

        if (VideoPricePerSecond < 0)
        {
            VideoPricePerSecond = 0;
        }

        if (VideoPricePerSecondHd < 0)
        {
            VideoPricePerSecondHd = 0;
        }

        if (MaxVideoPricePerGeneration < 0)
        {
            MaxVideoPricePerGeneration = 0;
        }

        return this;
    }

    public void Save()
    {
        Directory.CreateDirectory(SettingsDirectory);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, JsonOptions));
    }
}
