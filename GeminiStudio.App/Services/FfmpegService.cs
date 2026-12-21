using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App.Services;

public static class FfmpegService
{
    private const string DownloadUrl = "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip";

    private static string InstallDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GeminiStudio", "ffmpeg");

    public static string? FfmpegPath => FindExecutable("ffmpeg.exe");

    public static string? FfprobePath => FindExecutable("ffprobe.exe");

    public static bool IsAvailable => FfmpegPath is not null;

    private static string? FindExecutable(string fileName)
    {
        var local = Path.Combine(InstallDirectory, fileName);
        if (File.Exists(local))
        {
            return local;
        }
        var root = Path.Combine(InstallDirectory, "bin", fileName);
        if (File.Exists(root))
        {
            return root;
        }
        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
                     .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(directory.Trim(), fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
            catch
            {
            }
        }
        return null;
    }

    public static async Task DownloadAsync(IProgress<string>? progress, CancellationToken ct)
    {
        Directory.CreateDirectory(InstallDirectory);
        var archive = Path.Combine(Path.GetTempPath(), "gemini_ffmpeg.zip");

        progress?.Report(LocalizationService.T("Ffmpeg_Downloading"));
        using (var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) })
        using (var response = await client.GetAsync(DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength ?? 0;
            await using var input = await response.Content.ReadAsStreamAsync(ct);
            await using var output = File.Create(archive);
            var buffer = new byte[81920];
            long written = 0;
            int read;
            while ((read = await input.ReadAsync(buffer, ct)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read), ct);
                written += read;
                if (total > 0)
                {
                    progress?.Report(LocalizationService.Format("Ffmpeg_DownloadPercent", written * 100 / total));
                }
            }
        }

        progress?.Report(LocalizationService.T("Ffmpeg_Extracting"));
        var extractDirectory = Path.Combine(InstallDirectory, "temp");
        if (Directory.Exists(extractDirectory))
        {
            Directory.Delete(extractDirectory, true);
        }
        ZipFile.ExtractToDirectory(archive, extractDirectory);
        var sourceDirectory = Directory.GetDirectories(extractDirectory, "ffmpeg-*").FirstOrDefault()
                              ?? extractDirectory;
        var binDirectory = Path.Combine(sourceDirectory, "bin");
        if (!Directory.Exists(binDirectory))
        {
            binDirectory = sourceDirectory;
        }
        foreach (var file in Directory.GetFiles(binDirectory))
        {
            File.Copy(file, Path.Combine(InstallDirectory, Path.GetFileName(file)), true);
        }
        Directory.Delete(extractDirectory, true);
        File.Delete(archive);
        progress?.Report(LocalizationService.T("Ffmpeg_Done"));
    }

    public static async Task<(int ExitCode, string Output)> RunAsync(
        string arguments, CancellationToken ct)
    {
        var executable = FfmpegPath ?? throw new InvalidOperationException(LocalizationService.T("Ffmpeg_NotFound"));
        var info = new ProcessStartInfo
        {
            FileName = executable,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(info) ?? throw new InvalidOperationException(LocalizationService.T("Ffmpeg_NoStart"));
        var errorTask = process.StandardError.ReadToEndAsync(ct);
        await process.WaitForExitAsync(ct);
        return (process.ExitCode, await errorTask);
    }
}
