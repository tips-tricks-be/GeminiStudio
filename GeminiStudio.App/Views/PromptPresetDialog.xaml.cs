using System.Windows;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App.Views;

public partial class PromptPresetDialog : Window
{
    private readonly string[] _categories = { "Beeld", "Video", "3D" };

    public string PresetName { get; private set; } = string.Empty;

    public string PresetPrompt { get; private set; } = string.Empty;

    public string PresetCategory { get; private set; } = "Beeld";

    public PromptPresetDialog(string category, string prompt, string defaultName)
    {
        InitializeComponent();
        CategoryBox.ItemsSource = _categories;
        CategoryBox.SelectedItem = _categories.Contains(category) ? category : _categories[0];
        NameBox.Text = defaultName;
        PromptBox.Text = prompt;
        Loaded += (_, _) =>
        {
            NameBox.Focus();
            NameBox.SelectAll();
        };
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show(this, LocalizationService.T("PresetDialog_GiveName"),
                LocalizationService.T("PresetDialog_Title"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        PresetName = name;
        PresetPrompt = PromptBox.Text.Trim();
        PresetCategory = CategoryBox.SelectedItem as string ?? "Beeld";
        DialogResult = true;
    }

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
