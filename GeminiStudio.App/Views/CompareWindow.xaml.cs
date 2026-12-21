using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GeminiStudio.Core.Localization;
using Microsoft.Win32;

namespace GeminiStudio.App.Views;

public partial class CompareWindow : Window
{
    public CompareWindow(BitmapSource before, BitmapSource after, string title)
    {
        InitializeComponent();
        Title = title;
        BeforeImage.Source = before;
        AfterImage.Source = after;
        Loaded += (_, _) => UpdateCompare();
    }

    private void OnHostSizeChanged(object sender, SizeChangedEventArgs e) => UpdateCompare();

    private void OnSliderChanged(object sender, RoutedPropertyChangedEventArgs<double> e) => UpdateCompare();

    private void UpdateCompare()
    {
        var width = CompareHost.ActualWidth;
        var height = CompareHost.ActualHeight;
        if (width <= 0 || height <= 0 || BeforeImage.Source is null)
        {
            return;
        }
        var fraction = PositionSlider.Value;
        BeforeImage.Clip = new RectangleGeometry(new Rect(0, 0, width * fraction, height));
        Divider.Margin = new Thickness(width * fraction, 0, 0, 0);
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        if (AfterImage.Source is not BitmapSource bitmap)
        {
            return;
        }
        var dialog = new SaveFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_PngImage")}|*.png",
            FileName = $"gemini_vergelijking_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(dialog.FileName);
        encoder.Save(stream);
    }
}
