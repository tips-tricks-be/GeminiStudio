using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GeminiStudio.App.ViewModels;
using GeminiStudio.Core.Localization;
using Microsoft.Win32;

namespace GeminiStudio.App.Views;

public partial class MaskEditorWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly BitmapSource _source;
    private readonly byte[] _sourceBytes;
    private readonly string _sourceMime;
    private BitmapSource? _result;

    public MaskEditorWindow(BitmapSource source, byte[] sourceBytes, string sourceMime, MainViewModel viewModel)
    {
        InitializeComponent();
        _source = source;
        _sourceBytes = sourceBytes;
        _sourceMime = sourceMime;
        _viewModel = viewModel;
        InstructionBox.Text = LocalizationService.T("Mask_DefaultInstruction");
        SourceImage.Source = source;
        MaskInk.DefaultDrawingAttributes = new DrawingAttributes
        {
            Color = Color.FromArgb(150, 255, 60, 60),
            Width = 28,
            Height = 28,
            FitToCurve = true,
            StylusTip = StylusTip.Ellipse
        };
        Loaded += (_, _) => FitImage();
    }

    private void OnHostSizeChanged(object sender, SizeChangedEventArgs e) => FitImage();

    private void FitImage()
    {
        if (_source is null)
        {
            return;
        }
        var hostWidth = EditorHost.ActualWidth;
        var hostHeight = EditorHost.ActualHeight;
        if (hostWidth < 2 || hostHeight < 2)
        {
            return;
        }
        var scale = Math.Min(hostWidth / _source.PixelWidth, hostHeight / _source.PixelHeight);
        var width = Math.Max(1, _source.PixelWidth * scale);
        var height = Math.Max(1, _source.PixelHeight * scale);
        SourceImage.Width = width;
        SourceImage.Height = height;
        MaskInk.Width = width;
        MaskInk.Height = height;
    }

    private void OnClearMask(object sender, RoutedEventArgs e)
    {
        MaskInk.Strokes.Clear();
        StatusText.Text = LocalizationService.T("Mask_Cleared");
    }

    private async void OnApply(object sender, RoutedEventArgs e)
    {
        if (MaskInk.Strokes.Count == 0)
        {
            StatusText.Text = LocalizationService.T("Mask_PaintFirst");
            return;
        }
        var instruction = InstructionBox.Text.Trim();
        if (instruction.Length == 0)
        {
            StatusText.Text = LocalizationService.T("Mask_EnterInstruction");
            return;
        }

        ApplyButton.IsEnabled = false;
        StatusText.Text = LocalizationService.T("Mask_Applying");
        try
        {
            var maskPng = BuildMaskPng();
            var response = await _viewModel.EditImageAsync(
                _sourceBytes, _sourceMime, maskPng, instruction,
                MainViewModel.AspectRatioFor(_source.PixelWidth, _source.PixelHeight),
                CancellationToken.None);
            var edited = Decode(response.Images[0].Data);
            _result = Composite(_source, edited, BuildAlphaMask());
            ResultImage.Source = _result;
            ResultPlaceholder.Visibility = Visibility.Collapsed;
            StatusText.Text = LocalizationService.T("Mask_Ready");
        }
        catch (Exception ex)
        {
            StatusText.Text = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            ApplyButton.IsEnabled = true;
        }
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        if (_result is null)
        {
            StatusText.Text = LocalizationService.T("Mask_NoResultSave");
            return;
        }
        var dialog = new SaveFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_PngImage")}|*.png",
            FileName = $"gemini_bewerkt_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(_result));
        using var stream = File.Create(dialog.FileName);
        encoder.Save(stream);
        StatusText.Text = LocalizationService.Format("Status_Saved", dialog.FileName);
    }

    private void OnUseResult(object sender, RoutedEventArgs e)
    {
        if (_result is null)
        {
            StatusText.Text = LocalizationService.T("Mask_NoResultUse");
            return;
        }
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(_result));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        _viewModel.ApplyEditedImage(stream.ToArray(), InstructionBox.Text.Trim());
        StatusText.Text = LocalizationService.T("Mask_ResultApplied");
        Close();
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();

    private BitmapSource BuildAlphaMask()
    {
        var width = Math.Max(1, (int)Math.Round(MaskInk.ActualWidth));
        var height = Math.Max(1, (int)Math.Round(MaskInk.ActualHeight));
        var render = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        render.Render(MaskInk);
        var pixels = new byte[width * height * 4];
        render.CopyPixels(pixels, width * 4, 0);
        var gray = new byte[width * height];
        var output = new byte[width * height * 4];
        for (var i = 0; i < width * height; i++)
        {
            var painted = pixels[i * 4 + 3] > 12 ? (byte)255 : (byte)0;
            gray[i] = painted;
            output[i * 4] = painted;
            output[i * 4 + 1] = painted;
            output[i * 4 + 2] = painted;
            output[i * 4 + 3] = 255;
        }
        _lastMaskGray = gray;
        _lastMaskWidth = width;
        _lastMaskHeight = height;
        var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, output, width * 4);
        bitmap.Freeze();
        return bitmap;
    }

    private byte[] _lastMaskGray = Array.Empty<byte>();
    private int _lastMaskWidth;
    private int _lastMaskHeight;

    private byte[]? BuildMaskPng()
    {
        var alphaMask = BuildAlphaMask();
        if (_lastMaskWidth == 0 || _lastMaskHeight == 0)
        {
            return null;
        }
        var scaled = ScaleTo(alphaMask, _source.PixelWidth, _source.PixelHeight);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(scaled));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    private BitmapSource Composite(BitmapSource original, BitmapSource edited, BitmapSource alphaMask)
    {
        var width = original.PixelWidth;
        var height = original.PixelHeight;
        var editedScaled = ScaleTo(edited, width, height);
        var maskScaled = ScaleTo(alphaMask, width, height);

        var originalPixels = ReadBgra32(original, width, height);
        var editedPixels = ReadBgra32(editedScaled, width, height);
        var maskPixels = ReadBgra32(maskScaled, width, height);

        var output = new byte[width * height * 4];
        for (var i = 0; i < width * height; i++)
        {
            var weight = maskPixels[i * 4] / 255.0;
            if (weight <= 0)
            {
                output[i * 4] = originalPixels[i * 4];
                output[i * 4 + 1] = originalPixels[i * 4 + 1];
                output[i * 4 + 2] = originalPixels[i * 4 + 2];
                output[i * 4 + 3] = originalPixels[i * 4 + 3];
                continue;
            }
            for (var channel = 0; channel < 3; channel++)
            {
                var value = originalPixels[i * 4 + channel] * (1 - weight) +
                            editedPixels[i * 4 + channel] * weight;
                output[i * 4 + channel] = (byte)Math.Clamp((int)Math.Round(value), 0, 255);
            }
            output[i * 4 + 3] = 255;
        }
        var result = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, output, width * 4);
        result.Freeze();
        return result;
    }

    private static byte[] ReadBgra32(BitmapSource source, int width, int height)
    {
        var converted = source.Format == PixelFormats.Bgra32
            ? source
            : new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        var pixels = new byte[width * height * 4];
        converted.CopyPixels(pixels, width * 4, 0);
        return pixels;
    }

    private static BitmapSource ScaleTo(BitmapSource source, int width, int height)
    {
        if (source.PixelWidth == width && source.PixelHeight == height)
        {
            return source;
        }
        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var context = visual.RenderOpen())
        {
            context.DrawImage(source, new Rect(0, 0, width, height));
        }
        var target = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        target.Render(visual);
        target.Freeze();
        return target;
    }

    private static BitmapSource Decode(byte[] data)
    {
        using var stream = new MemoryStream(data);
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.StreamSource = stream;
        image.EndInit();
        image.Freeze();
        return image;
    }
}
