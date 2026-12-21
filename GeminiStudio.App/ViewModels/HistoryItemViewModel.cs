using CommunityToolkit.Mvvm.ComponentModel;
using GeminiStudio.Core.Models;

namespace GeminiStudio.App.ViewModels;

public sealed partial class HistoryItemViewModel : ObservableObject
{
    [ObservableProperty]
    private string _prompt = string.Empty;

    [ObservableProperty]
    private string _kind = string.Empty;

    [ObservableProperty]
    private DateTime _createdAt;

    [ObservableProperty]
    private object? _thumbnail;

    public byte[]? ImageBytes { get; init; }
    public string? ImageMimeType { get; init; }
    public string? VideoPath { get; init; }

    public string DisplayText =>
        $"{CreatedAt:HH:mm} · {Kind} · {(Prompt.Length > 60 ? Prompt[..60] + "…" : Prompt)}";

    public void RefreshDisplay() => OnPropertyChanged(nameof(DisplayText));
}
