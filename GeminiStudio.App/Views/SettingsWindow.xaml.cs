using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Settings;

namespace GeminiStudio.App.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;

    public SettingsWindow(AppSettings settings)
    {
        _settings = settings;
        InitializeComponent();
        ApiKeyBox.Password = settings.ApiKey;
        TripoKeyBox.Password = settings.TripoApiKey;
        SelectLanguage(LocalizationService.Normalize(settings.Language));
        SelectItem(ImageModelBox, settings.ImageModel);
        SelectItem(AnalysisModelBox, settings.AnalysisModel);
        SelectItem(VideoModelBox, settings.VideoModel);
        SelectItem(ThreeDModelBox, settings.ThreeDModel);
        CurrencyBox.Text = settings.Currency;
        InputPriceBox.Text = settings.InputPricePerMillion.ToString(CultureInfo.InvariantCulture);
        OutputPriceBox.Text = settings.OutputPricePerMillion.ToString(CultureInfo.InvariantCulture);
        VideoPriceBox.Text = settings.VideoPricePerSecond.ToString(CultureInfo.InvariantCulture);
        VideoHdPriceBox.Text = settings.VideoPricePerSecondHd.ToString(CultureInfo.InvariantCulture);
        MaxVideoPriceBox.Text = settings.MaxVideoPricePerGeneration.ToString(CultureInfo.InvariantCulture);
    }

    private static void SelectItem(ComboBox box, string value)
    {
        foreach (ComboBoxItem item in box.Items)
        {
            if (item.Content as string == value)
            {
                item.IsSelected = true;
                return;
            }
        }
    }

    private void SelectLanguage(string language)
    {
        foreach (ComboBoxItem item in LanguageBox.Items)
        {
            if (item.Tag as string == language)
            {
                item.IsSelected = true;
                return;
            }
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        _settings.Language = (LanguageBox.SelectedItem as ComboBoxItem)?.Tag as string
            ?? _settings.Language;
        _settings.ApiKey = ApiKeyBox.Password.Trim();
        _settings.TripoApiKey = TripoKeyBox.Password.Trim();
        _settings.ImageModel = (ImageModelBox.SelectedItem as ComboBoxItem)?.Content as string
            ?? _settings.ImageModel;
        _settings.AnalysisModel = (AnalysisModelBox.SelectedItem as ComboBoxItem)?.Content as string
            ?? _settings.AnalysisModel;
        _settings.VideoModel = (VideoModelBox.SelectedItem as ComboBoxItem)?.Content as string
            ?? _settings.VideoModel;
        _settings.ThreeDModel = (ThreeDModelBox.SelectedItem as ComboBoxItem)?.Content as string
            ?? _settings.ThreeDModel;
        if (!string.IsNullOrWhiteSpace(CurrencyBox.Text))
        {
            _settings.Currency = CurrencyBox.Text.Trim();
        }
        if (double.TryParse(InputPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var input))
        {
            _settings.InputPricePerMillion = input;
        }
        if (double.TryParse(OutputPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var output))
        {
            _settings.OutputPricePerMillion = output;
        }
        if (double.TryParse(VideoPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var video))
        {
            _settings.VideoPricePerSecond = Math.Max(0, video);
        }
        if (double.TryParse(VideoHdPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var videoHd))
        {
            _settings.VideoPricePerSecondHd = Math.Max(0, videoHd);
        }
        if (double.TryParse(MaxVideoPriceBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var maxVideo))
        {
            _settings.MaxVideoPricePerGeneration = Math.Max(0, maxVideo);
        }
        DialogResult = true;
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
