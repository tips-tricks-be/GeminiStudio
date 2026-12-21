using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using GeminiStudio.App.Services;
using GeminiStudio.Core.Localization;
using Microsoft.Win32;

namespace GeminiStudio.App.Views;

public partial class VideoToolsWindow : Window
{
    private string? _videoPath;
    private double _duration;

    public VideoToolsWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => UpdateFfmpegBanner();
        LogText.Text = LocalizationService.T("VideoTools_ChooseHint");
    }

    private void UpdateFfmpegBanner()
    {
        FfmpegBanner.Visibility = FfmpegService.IsAvailable ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnPickVideo(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_Video")}|*.mp4;*.mov;*.mkv;*.avi;*.webm;*.m4v|{LocalizationService.T("Dialog_AllFiles")}|*.*"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        _videoPath = dialog.FileName;
        VideoName.Text = Path.GetFileName(_videoPath);
        VideoInfo.Text = $"{new FileInfo(_videoPath).Length / 1024.0 / 1024.0:0.0} MB";
        _ = ReadDurationAsync();
        UpdateFfmpegBanner();
    }

    private async Task ReadDurationAsync()
    {
        if (_videoPath is null || !FfmpegService.IsAvailable)
        {
            return;
        }
        try
        {
            var (_, output) = await FfmpegService.RunAsync($"-hide_banner -i \"{_videoPath}\"", CancellationToken.None);
            var match = Regex.Match(output, @"Duration:\s*(\d+):(\d+):(\d+(?:\.\d+)?)");
            if (match.Success)
            {
                _duration = int.Parse(match.Groups[1].Value) * 3600 +
                            int.Parse(match.Groups[2].Value) * 60 +
                            double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                VideoInfo.Text = $"{new FileInfo(_videoPath).Length / 1024.0 / 1024.0:0.0} MB · " +
                                 $"{_duration:0.0} sec";
                EndBox.Text = _duration.ToString("0.##", CultureInfo.InvariantCulture);
            }
        }
        catch
        {
        }
    }

    private async void OnDownloadFfmpeg(object sender, RoutedEventArgs e)
    {
        StatusText.Text = LocalizationService.T("VideoTools_Downloading");
        var progress = new Progress<string>(message => StatusText.Text = message);
        try
        {
            await FfmpegService.DownloadAsync(progress, CancellationToken.None);
            StatusText.Text = LocalizationService.T("VideoTools_FfmpegInstalled");
            UpdateFfmpegBanner();
            await ReadDurationAsync();
        }
        catch (Exception ex)
        {
            StatusText.Text = LocalizationService.Format("VideoTools_DownloadFailed", ex.Message);
        }
    }

    private async void OnRun(object sender, RoutedEventArgs e)
    {
        if (_videoPath is null)
        {
            StatusText.Text = LocalizationService.T("VideoTools_ChooseFirst");
            return;
        }
        if (!FfmpegService.IsAvailable)
        {
            StatusText.Text = LocalizationService.T("VideoTools_FfmpegMissing");
            return;
        }

        var start = 0.0;
        var end = 0.0;
        var hasTrim = double.TryParse(StartBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out start) &&
                      double.TryParse(EndBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out end) &&
                      end > start;
        var resolutionIndex = ResolutionBox.SelectedIndex;
        var output = BuildOutputPath(resolutionIndex);

        var filters = new List<string>();
        switch (resolutionIndex)
        {
            case 1:
                filters.Add("scale=iw*2:ih*2:flags=lanczos");
                break;
            case 2:
                filters.Add("scale=-2:1080:flags=lanczos");
                break;
            case 3:
                filters.Add("scale=-2:720:flags=lanczos");
                break;
            case 4:
                filters.Add("scale=-2:2160:flags=lanczos");
                break;
        }

        var arguments = $"-y -hide_banner ";
        if (hasTrim)
        {
            arguments += $"-ss {start.ToString("0.###", CultureInfo.InvariantCulture)} " +
                         $"-to {end.ToString("0.###", CultureInfo.InvariantCulture)} ";
        }
        arguments += $"-i \"{_videoPath}\" ";
        if (filters.Count > 0)
        {
            arguments += $"-vf \"{string.Join(",", filters)}\" ";
        }
        arguments += "-c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p ";
        if (hasTrim || filters.Count > 0)
        {
            arguments += "-c:a aac -b:a 192k ";
        }
        else
        {
            arguments += "-c:a copy ";
        }
        arguments += $"-movflags +faststart \"{output}\"";

        StatusText.Text = LocalizationService.T("VideoTools_Working");
        LogText.Text = "ffmpeg " + arguments;
        try
        {
            var (code, outputText) = await FfmpegService.RunAsync(arguments, CancellationToken.None);
            LogText.Text = outputText.Length > 4000 ? outputText[^4000..] : outputText;
            StatusText.Text = code == 0
                ? LocalizationService.Format("VideoTools_Done", output)
                : LocalizationService.Format("VideoTools_FfmpegError", code);
        }
        catch (Exception ex)
        {
            StatusText.Text = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
    }

    private string BuildOutputPath(int resolutionIndex)
    {
        var directory = Path.GetDirectoryName(_videoPath) ?? Path.GetTempPath();
        var name = Path.GetFileNameWithoutExtension(_videoPath);
        var suffix = resolutionIndex switch
        {
            1 => "_2x",
            2 => "_1080p",
            3 => "_720p",
            4 => "_4k",
            _ => "_edit"
        };
        return Path.Combine(directory, name + suffix + ".mp4");
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
