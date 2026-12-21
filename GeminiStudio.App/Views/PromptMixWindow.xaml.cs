using System.Windows;
using GeminiStudio.App.ViewModels;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App.Views;

public partial class PromptMixWindow : Window
{
    public string Result { get; private set; } = string.Empty;

    public PromptMixWindow(string initialPrompt)
    {
        InitializeComponent();
        PromptA.Text = initialPrompt;
    }

    private async void OnMix(object sender, RoutedEventArgs e)
    {
        var a = PromptA.Text.Trim();
        var b = PromptB.Text.Trim();
        if (a.Length == 0 || b.Length == 0)
        {
            StatusText.Text = LocalizationService.T("Mix_FillBoth");
            return;
        }
        if (System.Windows.Application.Current.MainWindow?.DataContext is not MainViewModel vm)
        {
            StatusText.Text = LocalizationService.T("Mix_NoMain");
            return;
        }
        StatusText.Text = LocalizationService.T("Mix_Working");
        try
        {
            Result = await vm.MixPromptsAsync(a, b, CancellationToken.None);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            StatusText.Text = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
    }

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
