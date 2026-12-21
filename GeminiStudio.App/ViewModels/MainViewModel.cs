using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeminiStudio.App.Models;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Models;
using GeminiStudio.Core.Prompts;
using GeminiStudio.Core.Services;
using GeminiStudio.Core.Settings;
using Microsoft.Win32;

namespace GeminiStudio.App.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly AppSettings _settings;
    private readonly GeminiClient _client;
    private readonly ImageGenerationService _imageService;
    private readonly ImageAnalysisService _analysisService;
    private readonly VideoGenerationService _videoService;
    private readonly BlenderScriptService _blenderService;
    private readonly Tripo3DService _tripoService;
    private readonly Services.BridgeServer _bridge;

    private CancellationTokenSource? _cts;
    private byte[]? _referenceBytes;
    private string? _referenceMime;
    private byte[]? _lastFrameBytes;
    private string? _lastFrameMime;
    private byte[]? _threeDPhotoBytes;
    private string? _threeDPhotoMime;
    private BitmapSource? _compareBefore;
    private BitmapSource? _compareAfter;

    public event Action<string>? OpenVideoRequested;

    [ObservableProperty]
    private int _sessionPromptTokens;

    [ObservableProperty]
    private int _sessionOutputTokens;

    [ObservableProperty]
    private int _sessionTotalTokens;

    [ObservableProperty]
    private int _sessionCalls;

    private double _sessionVideoCost;

    public string UsageSummary =>
        LocalizationService.Format(
            "Usage_Session",
            SessionCalls,
            SessionTotalTokens,
            SessionPromptTokens,
            SessionOutputTokens,
            EstimatedCostText);

    public string LanguageToggleText => LocalizationService.Instance.IsDutch ? "English" : "Nederlands";

    public string LanguageToggleTooltip => LocalizationService.Instance["Language_ToggleTooltip"];

    public string EstimatedCostText
    {
        get
        {
            var cost = (SessionPromptTokens / 1_000_000.0 * _settings.InputPricePerMillion) +
                       (SessionOutputTokens / 1_000_000.0 * _settings.OutputPricePerMillion) +
                       _sessionVideoCost;
            return $"{_settings.Currency} {cost:0.0000}";
        }
    }

    partial void OnSessionPromptTokensChanged(int value) => OnPropertyChanged(nameof(UsageSummary));
    partial void OnSessionOutputTokensChanged(int value) => OnPropertyChanged(nameof(UsageSummary));
    partial void OnSessionTotalTokensChanged(int value) => OnPropertyChanged(nameof(UsageSummary));
    partial void OnSessionCallsChanged(int value) => OnPropertyChanged(nameof(UsageSummary));

    public void RefreshPricing()
    {
        OnPropertyChanged(nameof(UsageSummary));
        OnPropertyChanged(nameof(VideoCostEstimateText));
        OnPropertyChanged(nameof(IsVideoEstimateOverBudget));
        OnPropertyChanged(nameof(CanGenerateVideo));
    }

    private void TrackUsage(GeminiStudio.Core.Models.UsageInfo usage)
    {
        SessionCalls++;
        SessionPromptTokens += usage.PromptTokens;
        SessionOutputTokens += usage.CandidatesTokens;
        SessionTotalTokens += usage.TotalTokens;
    }

    private ObservableCollection<PromptTemplate> _templates = new(BuiltinTemplates.All);
    public ObservableCollection<PromptTemplate> Templates
    {
        get => _templates;
        private set => SetProperty(ref _templates, value);
    }

    public ObservableCollection<PromptParameterViewModel> Parameters { get; } = new();
    public ObservableCollection<HistoryItemViewModel> History { get; } = new();
    public ObservableCollection<BitmapSource> ResultImages { get; } = new();

    [ObservableProperty]
    private BitmapSource? _selectedResult;

    private BitmapSource? SelectedResultImage =>
        SelectedResult ?? (ResultImages.Count > 0 ? ResultImages[0] : null);

    public ObservableCollection<PromptPreset> BuiltInPresets { get; } = new(PresetLibrary.BuiltIn);
    public ObservableCollection<PromptPreset> MyPresets { get; } = new();
    public ObservableCollection<PromptPreset> VisiblePresets { get; } = new();
    public ObservableCollection<PromptPreset> VisibleMyPresets { get; } = new();

    private string[] _presetCategories = { "Beeld", "Video", "3D" };
    public string[] PresetCategories
    {
        get => _presetCategories;
        private set => SetProperty(ref _presetCategories, value);
    }

    [ObservableProperty]
    private string _selectedPresetCategory = "Beeld";

    partial void OnSelectedPresetCategoryChanged(string value) => RefreshPresets();

    private void RefreshPresets()
    {
        VisiblePresets.Clear();
        foreach (var preset in BuiltInPresets.Where(item => item.Category == SelectedPresetCategory))
        {
            VisiblePresets.Add(preset);
        }
        VisibleMyPresets.Clear();
        foreach (var preset in MyPresets.Where(item => item.Category == SelectedPresetCategory))
        {
            VisibleMyPresets.Add(preset);
        }
    }

    [RelayCommand]
    private void ResetPrompt()
    {
        foreach (var parameter in Parameters)
        {
            if (parameter.IsText)
            {
                parameter.Value = string.Empty;
            }
        }
        PromptText = string.Empty;
        Status = LocalizationService.T("Status_PromptCleared");
    }

    [RelayCommand]
    private void UsePreset(PromptPreset? preset)
    {
        if (preset is null)
        {
            return;
        }

        var promptParameter = Parameters.FirstOrDefault(item => item.Parameter.Token == "prompt");
        if (promptParameter is not null)
        {
            promptParameter.Value = AppendFragment(promptParameter.Value, preset.Prompt);
            Status = LocalizationService.Format("Status_PresetAdded", preset.Name);
            return;
        }

        PromptText = AppendFragment(PromptText, preset.Prompt);
        Status = LocalizationService.Format("Status_PresetAdded", preset.Name);
    }

    private static string AppendFragment(string? current, string fragment)
    {
        if (string.IsNullOrWhiteSpace(current))
        {
            return fragment;
        }

        var trimmed = current.TrimEnd();
        if (trimmed.EndsWith(',') || trimmed.EndsWith('.') || trimmed.EndsWith(';'))
        {
            return trimmed + " " + fragment;
        }

        return trimmed + ", " + fragment;
    }

    [RelayCommand]
    private void SaveCurrentAsPreset()
    {
        var prompt = PromptText.Trim();
        if (prompt.Length == 0)
        {
            Status = LocalizationService.T("Status_PromptEmptySave");
            return;
        }
        var dialog = new Views.PromptPresetDialog(SelectedPresetCategory, prompt, LocalizationService.T("Main_DefaultPresetName"))
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        var preset = new PromptPreset
        {
            Name = dialog.PresetName,
            Prompt = dialog.PresetPrompt,
            Category = dialog.PresetCategory,
            Glyph = "\uE734",
            IsUserPreset = true
        };
        MyPresets.Insert(0, preset);
        Services.PresetStore.Save(MyPresets);
        RefreshPresets();
        SelectedPresetCategory = preset.Category;
        Status = LocalizationService.Format("Status_PresetSaved", preset.Name);
    }

    [RelayCommand]
    private void DeletePreset(PromptPreset? preset)
    {
        if (preset is null || !preset.IsUserPreset)
        {
            return;
        }
        MyPresets.Remove(preset);
        Services.PresetStore.Save(MyPresets);
        RefreshPresets();
        Status = LocalizationService.Format("Status_PresetDeleted", preset.Name);
    }

    public string[] AspectRatios { get; } =
        { "1:1", "16:9", "9:16", "4:3", "3:4", "3:2", "2:3" };

    public string[] VideoResolutions { get; } = { "720p", "1080p" };

    public int[] VideoDurations => _lastFrameBytes is { Length: > 0 }
        ? new[] { 4, 6, 8, 10 }
        : new[] { 4, 6, 8, 10, 12, 15 };

    public string VideoDurationHint => _lastFrameBytes is { Length: > 0 }
        ? LocalizationService.T("Video_DurationHintEnd")
        : LocalizationService.T("Video_DurationHintNoEnd");

    private VideoResolution SelectedVideoResolutionValue =>
        SelectedVideoResolution == "1080p" ? VideoResolution.R1080p : VideoResolution.R720p;

    private double EstimateVideoCost(int seconds, VideoResolution resolution) =>
        seconds * (resolution == VideoResolution.R1080p
            ? _settings.VideoPricePerSecondHd
            : _settings.VideoPricePerSecond);

    public string VideoCostEstimateText
    {
        get
        {
            var cost = EstimateVideoCost(VideoDuration, SelectedVideoResolutionValue);
            var text = LocalizationService.Format(
                "Video_CostEstimate",
                _settings.Currency, cost, VideoDuration, SelectedVideoResolution);
            if (_settings.MaxVideoPricePerGeneration > 0)
            {
                text += cost > _settings.MaxVideoPricePerGeneration
                    ? LocalizationService.Format(
                        "Video_CostAboveMax", _settings.Currency, _settings.MaxVideoPricePerGeneration)
                    : LocalizationService.Format(
                        "Video_CostWithinMax", _settings.Currency, _settings.MaxVideoPricePerGeneration);
            }
            return text;
        }
    }

    public bool IsVideoEstimateOverBudget
    {
        get
        {
            if (_settings.MaxVideoPricePerGeneration <= 0)
            {
                return false;
            }
            var cost = EstimateVideoCost(VideoDuration, SelectedVideoResolutionValue);
            return cost > _settings.MaxVideoPricePerGeneration;
        }
    }

    public bool CanGenerateVideo => CanGenerate && !IsVideoEstimateOverBudget;

    partial void OnSelectedVideoResolutionChanged(string value)
    {
        OnPropertyChanged(nameof(VideoCostEstimateText));
        OnPropertyChanged(nameof(IsVideoEstimateOverBudget));
        OnPropertyChanged(nameof(CanGenerateVideo));
    }

    partial void OnVideoDurationChanged(int value)
    {
        OnPropertyChanged(nameof(VideoCostEstimateText));
        OnPropertyChanged(nameof(IsVideoEstimateOverBudget));
        OnPropertyChanged(nameof(CanGenerateVideo));
    }

    public int[] ImageCounts { get; } = { 1, 2, 3, 4 };

    [ObservableProperty]
    private PromptTemplate _selectedTemplate;

    [ObservableProperty]
    private string _promptText = string.Empty;

    [ObservableProperty]
    private string _status = string.Empty;

    [ObservableProperty]
    private string _bridgeStatus = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _selectedAspectRatio = "16:9";

    [ObservableProperty]
    private int _imageCount = 1;

    [ObservableProperty]
    private string _analysisInstruction = string.Empty;

    [ObservableProperty]
    private string _analysisResult = string.Empty;

    [ObservableProperty]
    private string _selectedVideoResolution = "720p";

    [ObservableProperty]
    private int _videoDuration = 8;

    [ObservableProperty]
    private string _videoStatusText = string.Empty;

    [ObservableProperty]
    private BitmapSource? _referencePreview;

    [ObservableProperty]
    private string _referenceInfo = string.Empty;

    [ObservableProperty]
    private BitmapSource? _lastFramePreview;

    [ObservableProperty]
    private string _lastFrameInfo = string.Empty;

    [ObservableProperty]
    private string _videoPath = string.Empty;

    [ObservableProperty]
    private double _videoPositionSeconds;

    [ObservableProperty]
    private double _videoDurationSeconds = 100;

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string _threeDPrompt = string.Empty;

    private string[] _threeDProviders = { "Gratis", "Tripo" };
    public string[] ThreeDProviders
    {
        get => _threeDProviders;
        private set => SetProperty(ref _threeDProviders, value);
    }

    [ObservableProperty]
    private string _selectedThreeDProvider = "Gratis";

    private string[] _tripoQualities =
        TripoQualityPreset.All.Select(preset => preset.Label).ToArray();
    public string[] TripoQualities
    {
        get => _tripoQualities;
        private set => SetProperty(ref _tripoQualities, value);
    }

    [ObservableProperty]
    private string _selectedTripoQuality = "Standaard";

    public bool IsPaidRoute => SelectedThreeDProvider == "Tripo";
    public bool IsFreeRoute => !IsPaidRoute;

    public string ThreeDPromptLabel => IsPaidRoute
        ? LocalizationService.T("ThreeD_PromptPaid")
        : LocalizationService.T("ThreeD_PromptFree");

    public string ThreeDRouteHint => IsPaidRoute
        ? LocalizationService.T("ThreeD_RoutePaid")
        : LocalizationService.T("ThreeD_RouteFree");

    public string TripoKeyStatus => string.IsNullOrWhiteSpace(_settings?.TripoApiKey)
        ? LocalizationService.T("ThreeD_TripoKeyMissing")
        : LocalizationService.T("ThreeD_TripoKeySet");

    private string[] _threeDStyles =
        { "Realistisch", "Stylized", "Low-poly", "Product", "Architectuur" };
    public string[] ThreeDStyles
    {
        get => _threeDStyles;
        private set => SetProperty(ref _threeDStyles, value);
    }

    [ObservableProperty]
    private string _selectedThreeDStyle = "Realistisch";

    [ObservableProperty]
    private bool _usePhotoAsTexture = true;

    [ObservableProperty]
    private BitmapSource? _threeDPhotoPreview;

    [ObservableProperty]
    private string _threeDPhotoInfo = string.Empty;

    [ObservableProperty]
    private string _blenderScript = string.Empty;

    [ObservableProperty]
    private string _threeDStatus = string.Empty;

    public string VideoPositionText => VideoDurationSeconds > 0
        ? $"{FormatTime(VideoPositionSeconds)} / {FormatTime(VideoDurationSeconds)}"
        : "00:00";

    partial void OnVideoPositionSecondsChanged(double value)
    {
        OnPropertyChanged(nameof(VideoPositionText));
    }

    partial void OnVideoDurationSecondsChanged(double value)
    {
        OnPropertyChanged(nameof(VideoPositionText));
    }

    private static string FormatTime(double seconds)
    {
        var span = TimeSpan.FromSeconds(Math.Max(0, seconds));
        return $"{(int)span.TotalMinutes:00}:{span.Seconds:00}";
    }

    public MainViewModel()
    {
        _settings = AppSettings.Load();
        LocalizationService.Instance.SetLanguage(_settings.Language);
        _client = new GeminiClient(_settings.ApiKey);
        _imageService = new ImageGenerationService(_client, _settings);
        _analysisService = new ImageAnalysisService(_client, _settings);
        _videoService = new VideoGenerationService(_client, _settings);
        _blenderService = new BlenderScriptService(_client, _settings);
        _tripoService = new Tripo3DService(_settings.TripoApiKey);
        _selectedThreeDProvider = _settings.ThreeDProvider;
        _selectedTripoQuality = _settings.TripoQuality;

        Status = LocalizationService.T("Status_Ready");
        AnalysisInstruction = LocalizationService.T("Main_AnalysisInstructionDefault");
        ReferenceInfo = LocalizationService.T("Main_NoReference");
        LastFrameInfo = LocalizationService.T("Main_NoEndFrame");
        ThreeDPhotoInfo = LocalizationService.T("Main_NoPhoto");
        ThreeDStatus = LocalizationService.T("ThreeD_DefaultStatus");

        _bridge = new Services.BridgeServer();
        _bridge.ImageReceived += OnBridgeImageReceived;
        _bridge.BlenderJobCompleted += OnBlenderJobCompleted;
        _bridge.Start();
        BridgeStatus = _bridge.IsRunning
            ? LocalizationService.Format("Status_BridgeActive", Services.BridgeServer.Port)
            : LocalizationService.T("Status_BridgeUnavailable");

        _selectedTemplate = Templates[0];
        ApplyTemplate(_selectedTemplate);

        foreach (var preset in Services.PresetStore.Load())
        {
            MyPresets.Add(preset);
        }
        RefreshPresets();
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        var target = LocalizationService.Instance.IsDutch
            ? LocalizationService.English
            : LocalizationService.Dutch;
        ApplyLanguage(target);
    }

    public void ApplyLanguage(string? language)
    {
        var normalized = LocalizationService.Normalize(language);
        var toEnglish = normalized == LocalizationService.English;
        _settings.Language = normalized;
        _settings.Save();
        LocalizationService.Instance.SetLanguage(normalized);
        RefreshLocalizedUi(toEnglish);
    }

    private void RefreshLocalizedUi(bool toEnglish)
    {
        var hadReference = _referenceBytes is { Length: > 0 };
        var hadLastFrame = _lastFrameBytes is { Length: > 0 };
        var hadThreeDPhoto = _threeDPhotoBytes is { Length: > 0 };
        var defaultAnalysisNl = "Beschrijf dit beeld gedetailleerd in het Nederlands.";
        var defaultAnalysisEn = "Describe this image in detail in English.";
        if (string.IsNullOrEmpty(AnalysisInstruction) ||
            AnalysisInstruction == defaultAnalysisNl ||
            AnalysisInstruction == defaultAnalysisEn)
        {
            AnalysisInstruction = LocalizationService.T("Main_AnalysisInstructionDefault");
        }

        if (!hadReference)
        {
            ReferenceInfo = LocalizationService.T("Main_NoReference");
        }
        if (!hadLastFrame)
        {
            LastFrameInfo = LocalizationService.T("Main_NoEndFrame");
        }
        if (!hadThreeDPhoto)
        {
            ThreeDPhotoInfo = LocalizationService.T("Main_NoPhoto");
        }
        if (string.IsNullOrWhiteSpace(BlenderScript))
        {
            ThreeDStatus = LocalizationService.T("ThreeD_DefaultStatus");
        }
        BridgeStatus = _bridge.IsRunning
            ? LocalizationService.Format("Status_BridgeActive", Services.BridgeServer.Port)
            : LocalizationService.T("Status_BridgeUnavailable");
        if (!IsBusy)
        {
            Status = LocalizationService.T("Status_Ready");
        }

        RefreshLocalizedCollections(toEnglish);
        foreach (var item in History)
        {
            item.RefreshDisplay();
        }

        OnPropertyChanged(nameof(UsageSummary));
        OnPropertyChanged(nameof(LanguageToggleText));
        OnPropertyChanged(nameof(LanguageToggleTooltip));
        OnPropertyChanged(nameof(VideoDurationHint));
        OnPropertyChanged(nameof(VideoCostEstimateText));
        OnPropertyChanged(nameof(IsVideoEstimateOverBudget));
        OnPropertyChanged(nameof(CanGenerateVideo));
        OnPropertyChanged(nameof(ThreeDPromptLabel));
        OnPropertyChanged(nameof(ThreeDRouteHint));
        OnPropertyChanged(nameof(TripoKeyStatus));
        OnPropertyChanged(nameof(CanGenerate3D));
    }

    private void RefreshLocalizedCollections(bool toEnglish)
    {
        // Template and parameter labels/options are translated by the LocLit converter
        // in XAML; replacing the collections forces those bindings to re-evaluate.
        var selectedTemplateId = SelectedTemplate?.Id;
        var values = Parameters.ToDictionary(p => p.Parameter.Token, p => p.Value);
        var promptText = PromptText;

        var templates = new ObservableCollection<PromptTemplate>(BuiltinTemplates.All);
        Templates = templates;
        var template = templates.FirstOrDefault(t => t.Id == selectedTemplateId) ?? templates[0];
        SelectedTemplate = null!;
        SelectedTemplate = template;
        foreach (var parameter in Parameters)
        {
            if (values.TryGetValue(parameter.Parameter.Token, out var value))
            {
                if (parameter.IsText)
                {
                    value = toEnglish
                        ? LocalizationService.Instance.TranslateLiteral(value)
                        : LocalizationService.Instance.TranslateLiteralFromEnglish(value);
                }
                parameter.Value = value;
            }
        }
        PromptText = promptText;

        var category = SelectedPresetCategory;
        PresetCategories = new[] { "Beeld", "Video", "3D" };
        SelectedPresetCategory = category;
        RefreshPresets();

        ThreeDProviders = new[] { "Gratis", "Tripo" };
        ThreeDStyles = new[] { "Realistisch", "Stylized", "Low-poly", "Product", "Architectuur" };
        TripoQualities = TripoQualityPreset.All.Select(preset => preset.Label).ToArray();
    }

    private void OnBridgeImageReceived(byte[] data, string mime)
    {
        var application = System.Windows.Application.Current;
        application?.Dispatcher.BeginInvoke(new Action(() =>
        {
            try
            {
                var bitmap = CreateBitmap(data);
                _referenceBytes = data;
                _referenceMime = mime;
                ReferencePreview = bitmap;
                ReferenceInfo = LocalizationService.Format("Status_BridgeReceivedAt", DateTime.Now.ToString("HH:mm:ss"));
                RefreshStylizeAvailability();
                SelectedTabIndex = 0;
                Status = LocalizationService.T("Status_BridgeImageReceived");
            }
            catch
            {
            }
        }));
    }

    private void OnBlenderJobCompleted(Services.BlenderJobResult result)
    {
        var application = System.Windows.Application.Current;
        application?.Dispatcher.BeginInvoke(new Action(() =>
        {
            ThreeDStatus = result.Ok
                ? LocalizationService.Format("Status_BlenderReady", result.Message)
                : LocalizationService.Format("Status_BlenderError", result.Message);
            Status = ThreeDStatus;
        }));
    }

    partial void OnSelectedTemplateChanged(PromptTemplate value)
    {
        ApplyTemplate(value);
    }

    private void ApplyTemplate(PromptTemplate? template)
    {
        Parameters.Clear();
        if (template is null)
        {
            return;
        }
        foreach (var parameter in template.Parameters)
        {
            var vm = new PromptParameterViewModel(parameter);
            vm.PropertyChanged += (_, _) => UpdatePromptPreview();
            Parameters.Add(vm);
        }
        UpdatePromptPreview();
    }

    private void UpdatePromptPreview()
    {
        if (SelectedTemplate is null)
        {
            return;
        }
        var values = Parameters.ToDictionary(p => p.Parameter.Token, p => p.EffectiveValue);
        PromptText = PromptBuilder.Build(SelectedTemplate, values);
    }

    partial void OnPromptTextChanged(string value)
    {
        OnPropertyChanged(nameof(CanGenerate));
        OnPropertyChanged(nameof(CanGenerateVideo));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanGenerate));
        OnPropertyChanged(nameof(CanGenerate3D));
        OnPropertyChanged(nameof(CanGenerateVideo));
        RefreshStylizeAvailability();
    }

    partial void OnThreeDPromptChanged(string value)
    {
        OnPropertyChanged(nameof(CanGenerate3D));
    }

    partial void OnSelectedThreeDProviderChanged(string value)
    {
        _settings.ThreeDProvider = value;
        _settings.Save();
        OnPropertyChanged(nameof(IsPaidRoute));
        OnPropertyChanged(nameof(IsFreeRoute));
        OnPropertyChanged(nameof(ThreeDPromptLabel));
        OnPropertyChanged(nameof(ThreeDRouteHint));
        OnPropertyChanged(nameof(CanGenerate3D));
    }

    partial void OnSelectedTripoQualityChanged(string value)
    {
        _settings.TripoQuality = value;
        _settings.Save();
    }

    public bool CanGenerate =>
        !IsBusy &&
        !string.IsNullOrWhiteSpace(PromptText) &&
        !string.IsNullOrWhiteSpace(_settings.ApiKey);

    public bool CanGenerate3D =>
        !IsBusy &&
        (IsPaidRoute
            ? _threeDPhotoBytes is { Length: > 0 } &&
              !string.IsNullOrWhiteSpace(_settings.TripoApiKey)
            : !string.IsNullOrWhiteSpace(ThreeDPrompt) &&
              !string.IsNullOrWhiteSpace(_settings.ApiKey));

    [RelayCommand]
    private async Task GenerateImageAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        var prompt = PromptText;
        if (string.IsNullOrWhiteSpace(prompt))
        {
            Status = LocalizationService.T("Common_EmptyPrompt");
            return;
        }
        var ratio = ParseAspectRatio(SelectedAspectRatio);
        var count = Math.Clamp(ImageCount, 1, 4);
        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_ImageGenerating");
        try
        {
            var result = await _imageService.GenerateAsync(
                prompt, ratio, count, _referenceBytes, _referenceMime, _cts.Token);
            ResultImages.Clear();
            foreach (var image in result.Images)
            {
                ResultImages.Add(CreateBitmap(image.Data));
            }
            SelectedResult = ResultImages.FirstOrDefault();
            TrackUsage(result.Usage);
            Status = result.Images.Count > 0
                ? LocalizationService.Format("Status_ImagesGenerated", result.Images.Count, UsageSummary)
                : LocalizationService.Format(
                    "Status_NoImages", result.TextResponse ?? LocalizationService.T("Status_Empty"));
            if (result.Images.Count > 0)
            {
                AddHistory("HistoryKind_Image", prompt, result.Images[0].Data, result.Images[0].MimeType, null);
            }
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (GeminiApiException ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private async Task AnalyzeAsync()
    {
        if (_referenceBytes is null)
        {
            Status = LocalizationService.T("Status_AnalyzeFirst");
            return;
        }
        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_Analyzing");
        try
        {
            var result = await _analysisService.AnalyzeAsync(
                _referenceBytes, _referenceMime ?? "image/png", AnalysisInstruction, _cts.Token);
            AnalysisResult = result.Text;
            TrackUsage(result.Usage);
            Status = LocalizationService.Format("Status_AnalysisDone", UsageSummary);
            AddHistory("HistoryKind_Analysis", AnalysisInstruction, null, null, null);
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (GeminiApiException ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private async Task GenerateVideoAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        var prompt = PromptText;
        if (string.IsNullOrWhiteSpace(prompt))
        {
            Status = LocalizationService.T("Common_EmptyPrompt");
            return;
        }
        if (_lastFrameBytes is { Length: > 0 } && _referenceBytes is not { Length: > 0 })
        {
            Status = LocalizationService.T("Status_EndWithoutStart");
            return;
        }
        if (_lastFrameBytes is { Length: > 0 } && VideoDuration > 10)
        {
            VideoDuration = 10;
        }
        var resolution = SelectedVideoResolution == "1080p"
            ? VideoResolution.R1080p
            : VideoResolution.R720p;
        var estimatedCost = EstimateVideoCost(VideoDuration, resolution);
        if (_settings.MaxVideoPricePerGeneration > 0 &&
            estimatedCost > _settings.MaxVideoPricePerGeneration)
        {
            Status = LocalizationService.Format(
                "Status_OverBudget",
                _settings.Currency,
                estimatedCost,
                _settings.Currency,
                _settings.MaxVideoPricePerGeneration);
            return;
        }
        _cts = new CancellationTokenSource();
        IsBusy = true;
        var startTime = DateTime.Now;
        using var timerCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
        var timerTask = RunElapsedTimerAsync(startTime, timerCts.Token);
        var progress = new Progress<string>(text =>
        {
            VideoStatusText = text;
            Status = text;
        });
        try
        {
            var result = await _videoService.GenerateAsync(
                prompt, resolution, VideoDuration,
                _referenceBytes, _referenceMime,
                _lastFrameBytes, _lastFrameMime,
                progress, _cts.Token);
            var path = Path.Combine(Path.GetTempPath(),
                $"gemini_video_{DateTime.Now:yyyyMMdd_HHmmss}.mp4");
            await File.WriteAllBytesAsync(path, result.VideoData, _cts.Token);
            timerCts.Cancel();
            VideoPath = path;
            TrackUsage(result.Usage);
            _sessionVideoCost += estimatedCost;
            OnPropertyChanged(nameof(UsageSummary));
            VideoStatusText = LocalizationService.Format(
                "Status_VideoDone", FormatTime((DateTime.Now - startTime).TotalSeconds));
            Status = LocalizationService.Format("Status_VideoGenerated", UsageSummary);
            AddHistory("HistoryKind_Video", prompt, null, null, path);
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (GeminiApiException ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            timerCts.Cancel();
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    private async Task RunElapsedTimerAsync(DateTime startTime, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var elapsed = DateTime.Now - startTime;
                VideoStatusText = LocalizationService.Format("Status_Elapsed", FormatTime(elapsed.TotalSeconds));
                Status = LocalizationService.Format("Status_VideoGeneratingElapsed", VideoStatusText);
                await Task.Delay(TimeSpan.FromSeconds(1), ct);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _cts?.Cancel();
    }

    [RelayCommand]
    private void LoadThreeDPhoto()
    {
        var dialog = new OpenFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_Images")}|*.png;*.jpg;*.jpeg;*.webp;*.bmp|{LocalizationService.T("Dialog_AllFiles")}|*.*"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        try
        {
            var bytes = File.ReadAllBytes(dialog.FileName);
            _threeDPhotoBytes = bytes;
            _threeDPhotoMime = MimeFromExtension(Path.GetExtension(dialog.FileName));
            ThreeDPhotoPreview = CreateBitmap(bytes);
            ThreeDPhotoInfo = $"{Path.GetFileName(dialog.FileName)} ({bytes.Length / 1024} KB)";
            Status = LocalizationService.T("Status_3DPhotoLoaded");
            OnPropertyChanged(nameof(CanGenerate3D));
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Status_PhotoLoadFailed", ex.Message);
        }
    }

    [RelayCommand]
    private void ClearThreeDPhoto()
    {
        _threeDPhotoBytes = null;
        _threeDPhotoMime = null;
        ThreeDPhotoPreview = null;
        ThreeDPhotoInfo = LocalizationService.T("Main_NoPhoto");
        OnPropertyChanged(nameof(CanGenerate3D));
    }

    [RelayCommand]
    private async Task GenerateThreeDAsync()
    {
        if (IsPaidRoute)
        {
            await GenerateTripoAsync();
            return;
        }

        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        var prompt = ThreeDPrompt.Trim();
        if (prompt.Length == 0)
        {
            Status = LocalizationService.T("Status_Describe3DFirst");
            return;
        }

        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_3DScriptCreating");
        ThreeDStatus = LocalizationService.T("Status_3DThinking");
        try
        {
            string? texturePath = null;
            if (UsePhotoAsTexture && _threeDPhotoBytes is { Length: > 0 })
            {
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "GeminiStudio", "assets");
                Directory.CreateDirectory(folder);
                var extension = _threeDPhotoMime switch
                {
                    "image/jpeg" => ".jpg",
                    "image/webp" => ".webp",
                    "image/bmp" => ".bmp",
                    _ => ".png"
                };
                texturePath = Path.Combine(folder, $"tex_{DateTime.Now:yyyyMMdd_HHmmss}{extension}");
                await File.WriteAllBytesAsync(texturePath, _threeDPhotoBytes, _cts.Token);
            }

            var result = await _blenderService.GenerateAsync(
                prompt, SelectedThreeDStyle, texturePath,
                _threeDPhotoBytes, _threeDPhotoMime, _cts.Token);

            BlenderScript = result.Script;
            TrackUsage(result.Usage);
            AddHistory("HistoryKind_3D", prompt, null, null, null);
            _bridge.EnqueueBlenderJob(result.Script);
            ThreeDStatus = LocalizationService.T("Status_3DScriptReady");
            Status = LocalizationService.Format("Status_3DGenerated", UsageSummary);
            SelectedTabIndex = 3;
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
            ThreeDStatus = LocalizationService.T("Common_Cancelled");
        }
        catch (GeminiApiException ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
            ThreeDStatus = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
            ThreeDStatus = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    private async Task GenerateTripoAsync()
    {
        if (string.IsNullOrWhiteSpace(_settings.TripoApiKey))
        {
            Status = LocalizationService.T("Status_NoTripoKey");
            ThreeDStatus = Status;
            return;
        }

        if (_threeDPhotoBytes is not { Length: > 0 })
        {
            Status = LocalizationService.T("Status_LoadPhotoFirst");
            ThreeDStatus = Status;
            return;
        }

        var quality = TripoQualityPreset.All.FirstOrDefault(
            preset => preset.Label == SelectedTripoQuality) ?? TripoQualityPreset.All[0];

        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_TripoPreparing");
        ThreeDStatus = LocalizationService.T("Status_TripoPreparing");
        try
        {
            var imageBytes = PrepareTripoImage(_threeDPhotoBytes);
            var progress = new Progress<TripoProgress>(update =>
            {
                ThreeDStatus = update.Message;
                Status = update.Message;
            });

            var result = await _tripoService.GenerateAsync(
                imageBytes, "image/png", quality, progress, _cts.Token);

            BlenderScript = BlenderScriptService.BuildImportScript(result.ModelPath);
            AddHistory(
                "HistoryKind_3DTripo",
                string.IsNullOrWhiteSpace(ThreeDPrompt) ? "Tripo image-to-3D" : ThreeDPrompt.Trim(),
                _threeDPhotoBytes,
                _threeDPhotoMime,
                null);
            _bridge.EnqueueBlenderJob(BlenderScript);

            var credits = result.CreditsConsumed > 0
                ? LocalizationService.Format("Status_TripoCredits", result.CreditsConsumed)
                : LocalizationService.T("Status_TripoCreditsUnknown");
            var sizeMb = result.SizeBytes / 1024.0 / 1024.0;
            ThreeDStatus = LocalizationService.Format("Status_TripoDone", credits, sizeMb);
            Status = ThreeDStatus;
            SelectedTabIndex = 3;
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
            ThreeDStatus = LocalizationService.T("Common_Cancelled");
        }
        catch (TripoApiException ex)
        {
            Status = LocalizationService.Format("Status_TripoError", ex.Message);
            ThreeDStatus = LocalizationService.Format("Status_TripoError", ex.Message);
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
            ThreeDStatus = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    private static byte[] PrepareTripoImage(byte[] data)
    {
        var source = CreateBitmap(data);
        var longestSide = Math.Max(source.PixelWidth, source.PixelHeight);
        BitmapSource image = source;
        if (longestSide > 2048)
        {
            var scale = 2048.0 / longestSide;
            var resized = new TransformedBitmap(
                source, new System.Windows.Media.ScaleTransform(scale, scale));
            resized.Freeze();
            image = resized;
        }

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    [RelayCommand]
    private void SendScriptToBlender()
    {
        if (string.IsNullOrWhiteSpace(BlenderScript))
        {
            ThreeDStatus = LocalizationService.T("Status_Generate3DFirst");
            return;
        }
        _bridge.EnqueueBlenderJob(BlenderScript);
        ThreeDStatus = LocalizationService.T("Status_ScriptResent");
        Status = ThreeDStatus;
    }

    private static string ImageFileFilter =>
        $"{LocalizationService.T("Dialog_Images")}|*.png;*.jpg;*.jpeg;*.webp;*.gif;*.bmp|{LocalizationService.T("Dialog_AllFiles")}|*.*";

    [RelayCommand]
    private void LoadReferenceImage()
    {
        var dialog = new OpenFileDialog
        {
            Filter = ImageFileFilter
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        SetReferenceFromFile(dialog.FileName);
    }

    public void SetReferenceFromFile(string path)
    {
        try
        {
            var bytes = File.ReadAllBytes(path);
            _referenceBytes = bytes;
            _referenceMime = MimeFromExtension(Path.GetExtension(path));
            ReferencePreview = CreateBitmap(bytes);
            ReferenceInfo = $"{Path.GetFileName(path)} ({bytes.Length / 1024} KB)";
            RefreshStylizeAvailability();
            Status = LocalizationService.T("Status_ReferenceLoaded");
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Status_ImageLoadFailed", ex.Message);
        }
    }

    [RelayCommand]
    private void ClearReference()
    {
        _referenceBytes = null;
        _referenceMime = null;
        ReferencePreview = null;
        ReferenceInfo = LocalizationService.T("Main_NoReference");
        RefreshStylizeAvailability();
    }

    [RelayCommand]
    private void LoadLastFrameImage()
    {
        var dialog = new OpenFileDialog
        {
            Filter = ImageFileFilter
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        try
        {
            var bytes = File.ReadAllBytes(dialog.FileName);
            _lastFrameBytes = bytes;
            _lastFrameMime = MimeFromExtension(Path.GetExtension(dialog.FileName));
            LastFramePreview = CreateBitmap(bytes);
            LastFrameInfo = $"{Path.GetFileName(dialog.FileName)} ({bytes.Length / 1024} KB)";
            if (VideoDuration > 10)
            {
                VideoDuration = 10;
            }
            OnPropertyChanged(nameof(VideoDurations));
            OnPropertyChanged(nameof(VideoDurationHint));
            RefreshVideoEstimate();
            RefreshStylizeAvailability();
            Status = LocalizationService.T("Status_EndFrameLoaded");
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Status_EndFrameLoadFailed", ex.Message);
        }
    }

    [RelayCommand]
    private void ClearLastFrameImage()
    {
        _lastFrameBytes = null;
        _lastFrameMime = null;
        LastFramePreview = null;
        LastFrameInfo = LocalizationService.T("Main_NoEndFrame");
        OnPropertyChanged(nameof(VideoDurations));
        OnPropertyChanged(nameof(VideoDurationHint));
        RefreshVideoEstimate();
        RefreshStylizeAvailability();
    }

    private const string CartoonStyleInstruction =
        "Transform this photo into a charming 3D animated film still in a Pixar-like cartoon style. " +
        "Keep the same composition, poses, clothing, camera angle, background and number of people. " +
        "Render every person and object as a stylized animated character with smooth, clearly non-photorealistic features. " +
        "Do not add or remove people, no text, no watermark, no frame.";

    public bool CanStylizeReference =>
        !IsBusy && _referenceBytes is { Length: > 0 } && !string.IsNullOrWhiteSpace(_settings.ApiKey);

    public bool CanStylizeLastFrame =>
        !IsBusy && _lastFrameBytes is { Length: > 0 } && !string.IsNullOrWhiteSpace(_settings.ApiKey);

    private void RefreshStylizeAvailability()
    {
        OnPropertyChanged(nameof(CanStylizeReference));
        OnPropertyChanged(nameof(CanStylizeLastFrame));
    }

    [RelayCommand]
    private Task StylizeReferenceImageAsync() => StylizeFrameAsync(false);

    [RelayCommand]
    private Task StylizeLastFrameImageAsync() => StylizeFrameAsync(true);

    private async Task StylizeFrameAsync(bool isLastFrame)
    {
        if (IsBusy)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        var image = isLastFrame ? _lastFrameBytes : _referenceBytes;
        var mime = isLastFrame ? _lastFrameMime : _referenceMime;
        var labelKey = isLastFrame ? "Status_EndImageWord" : "Status_StartImageWord";
        var label = LocalizationService.T(labelKey);
        if (image is not { Length: > 0 })
        {
            Status = LocalizationService.Format("Status_LoadFrameFirst", label);
            return;
        }
        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.Format("Status_CartoonMaking", label);
        try
        {
            var source = CreateBitmap(image);
            var result = await _imageService.EditAsync(
                image, mime ?? "image/png", null, CartoonStyleInstruction, "2K",
                AspectRatioFor(source.PixelWidth, source.PixelHeight), _cts.Token);
            var generated = result.Images[0];
            TrackUsage(result.Usage);
            var bitmap = CreateBitmap(generated.Data);
            var sizeText = $"{generated.Data.Length / 1024} KB";
            var cartoonInfo = LocalizationService.Format("Status_CartoonSize", sizeText);
            if (isLastFrame)
            {
                _lastFrameBytes = generated.Data;
                _lastFrameMime = generated.MimeType;
                LastFramePreview = bitmap;
                LastFrameInfo = cartoonInfo;
            }
            else
            {
                _referenceBytes = generated.Data;
                _referenceMime = generated.MimeType;
                ReferencePreview = bitmap;
                ReferenceInfo = cartoonInfo;
            }
            AddHistory("HistoryKind_Cartoon", CartoonStyleInstruction, generated.Data, generated.MimeType, null);
            Status = LocalizationService.Format(
                "Status_CartoonDone",
                LocalizationService.T(isLastFrame ? "Status_EndImageCap" : "Status_StartImageCap"),
                UsageSummary);
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (GeminiApiException ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
            RefreshStylizeAvailability();
        }
    }

    private void RefreshVideoEstimate()
    {
        OnPropertyChanged(nameof(VideoCostEstimateText));
        OnPropertyChanged(nameof(IsVideoEstimateOverBudget));
        OnPropertyChanged(nameof(CanGenerateVideo));
    }

    [RelayCommand]
    private void UseResultAsReference()
    {
        var bitmap = SelectedResultImage;
        if (bitmap is null)
        {
            Status = LocalizationService.T("Status_NoResultForReference");
            return;
        }
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        _referenceBytes = stream.ToArray();
        _referenceMime = "image/png";
        ReferencePreview = bitmap;
        ReferenceInfo = LocalizationService.T("Status_LastResultAsReference");
        RefreshStylizeAvailability();
        Status = LocalizationService.T("Status_ResultUsedAsReference");
    }

    [RelayCommand]
    private void SaveResult()
    {
        var bitmap = SelectedResultImage;
        if (bitmap is null)
        {
            Status = LocalizationService.T("Status_NoImageToSave");
            return;
        }
        var index = SelectedResult is not null ? ResultImages.IndexOf(SelectedResult) : 0;
        if (index < 0)
        {
            index = 0;
        }
        var dialog = new SaveFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_PngImage")}|*.png",
            FileName = $"gemini_{index + 1}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(dialog.FileName);
        encoder.Save(stream);
        Status = LocalizationService.Format("Status_Saved", dialog.FileName);
    }

    [RelayCommand]
    private void SaveVideo()
    {
        if (string.IsNullOrEmpty(VideoPath) || !File.Exists(VideoPath))
        {
            Status = LocalizationService.T("Status_NoVideoToSave");
            return;
        }
        var dialog = new SaveFileDialog
        {
            Filter = $"{LocalizationService.T("Dialog_Mp4Video")}|*.mp4",
            FileName = $"gemini_video_{DateTime.Now:yyyyMMdd_HHmmss}.mp4"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }
        File.Copy(VideoPath, dialog.FileName, true);
        Status = LocalizationService.Format("Status_VideoSaved", dialog.FileName);
    }

    public async Task<string> MixPromptsAsync(string promptA, string promptB, CancellationToken ct)
    {
        var result = await _analysisService.MixPromptsAsync(promptA, promptB, ct);
        TrackUsage(result.Usage);
        return result.Text;
    }

    public async Task<ImageGenerationResult> EditImageAsync(
        byte[] imageBytes,
        string mime,
        byte[]? maskPng,
        string instruction,
        string aspectRatio,
        CancellationToken ct)
    {
        var result = await _imageService.EditAsync(
            imageBytes, mime, maskPng, instruction, "2K", aspectRatio, ct);
        TrackUsage(result.Usage);
        return result;
    }

    public static string AspectRatioFor(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            return "1:1";
        }
        var ratio = (double)width / height;
        var options = new (string Label, double Value)[]
        {
            ("1:1", 1.0),
            ("16:9", 16.0 / 9.0),
            ("9:16", 9.0 / 16.0),
            ("4:3", 4.0 / 3.0),
            ("3:4", 3.0 / 4.0),
            ("3:2", 3.0 / 2.0),
            ("2:3", 2.0 / 3.0)
        };
        return options.OrderBy(o => Math.Abs(o.Value - ratio)).First().Label;
    }

    public void ApplyEditedImage(byte[] pngBytes, string prompt)
    {
        var bitmap = CreateBitmap(pngBytes);
        ResultImages.Clear();
        ResultImages.Add(bitmap);
        SelectedResult = bitmap;
        AddHistory("HistoryKind_Edited", prompt, pngBytes, "image/png", null);
        SelectedTabIndex = 0;
        Status = LocalizationService.Format("Status_EditApplied", UsageSummary);
    }

    [RelayCommand]
    private void EditImage()
    {
        var bitmap = SelectedResultImage;
        if (bitmap is null)
        {
            Status = LocalizationService.T("Status_GenerateFirstToEdit");
            return;
        }
        var bytes = BitmapToPng(bitmap);
        var window = new Views.MaskEditorWindow(bitmap, bytes, "image/png", this)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    [RelayCommand]
    private async Task UpscaleAsync()
    {
        var source = SelectedResultImage;
        if (source is null)
        {
            Status = LocalizationService.T("Status_NoImageToUpscale");
            return;
        }
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        var bytes = BitmapToPng(source);
        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_Upscaling");
        try
        {
            var result = await _imageService.UpscaleAsync(bytes, "image/png", "2K",
                AspectRatioFor(source.PixelWidth, source.PixelHeight), _cts.Token);
            TrackUsage(result.Usage);
            var upscaled = CreateBitmap(result.Images[0].Data);
            _compareBefore = source;
            _compareAfter = upscaled;
            ResultImages.Clear();
            ResultImages.Add(upscaled);
            SelectedResult = upscaled;
            AddHistory("HistoryKind_Upscale", "Upscale", result.Images[0].Data, "image/png", null);
            Status = LocalizationService.Format("Status_Upscaled", UsageSummary);
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (Exception)
        {
            var upscaled = LocalUpscale(source);
            _compareBefore = source;
            _compareAfter = upscaled;
            ResultImages.Clear();
            ResultImages.Add(upscaled);
            SelectedResult = upscaled;
            Status = LocalizationService.T("Status_LocalUpscaled");
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void Compare()
    {
        if (_compareBefore is null || _compareAfter is null)
        {
            Status = LocalizationService.T("Status_UpscaleFirst");
            return;
        }
        var window = new Views.CompareWindow(_compareBefore, _compareAfter, LocalizationService.T("Compare_Title"))
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    [RelayCommand]
    private void OpenVideoTools()
    {
        var window = new Views.VideoToolsWindow
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        window.ShowDialog();
    }

    [RelayCommand]
    private void MixPrompts()
    {
        var window = new Views.PromptMixWindow(PromptText)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        if (window.ShowDialog() == true && !string.IsNullOrWhiteSpace(window.Result))
        {
            PromptText = window.Result;
            Status = LocalizationService.T("Status_MixedPromptLoaded");
        }
    }

    [RelayCommand]
    private void Vary()
    {
        var bitmap = SelectedResultImage;
        if (bitmap is null)
        {
            Status = LocalizationService.T("Status_GenerateFirstToVary");
            return;
        }
        var bytes = BitmapToPng(bitmap);
        _ = VaryAsync(bytes, PromptText);
    }

    private async Task VaryAsync(byte[] sourceBytes, string prompt)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            Status = LocalizationService.T("Common_NoApiKey");
            return;
        }
        _cts = new CancellationTokenSource();
        IsBusy = true;
        Status = LocalizationService.T("Status_VariationMaking");
        try
        {
            const string instruction =
                "Create a fresh variation of this image. Keep the same subject and general style, " +
                "but change details, composition elements, lighting and mood slightly. " +
                "Follow this direction: ";
            var sourceBitmap = CreateBitmap(sourceBytes);
            var result = await _imageService.EditAsync(
                sourceBytes, "image/png", null, instruction + prompt, "2K",
                AspectRatioFor(sourceBitmap.PixelWidth, sourceBitmap.PixelHeight), _cts.Token);
            TrackUsage(result.Usage);
            var variation = CreateBitmap(result.Images[0].Data);
            _compareBefore = sourceBitmap;
            _compareAfter = variation;
            ResultImages.Add(variation);
            SelectedResult = variation;
            AddHistory("HistoryKind_Variation", prompt, result.Images[0].Data, "image/png", null);
            Status = LocalizationService.Format("Status_VariationAdded", UsageSummary);
        }
        catch (OperationCanceledException)
        {
            Status = LocalizationService.T("Common_Cancelled");
        }
        catch (Exception ex)
        {
            Status = LocalizationService.Format("Common_ErrorFormat", ex.Message);
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private static BitmapSource LocalUpscale(BitmapSource source)
    {
        var width = source.PixelWidth * 2;
        var height = source.PixelHeight * 2;
        var visual = new System.Windows.Media.DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawImage(source, new System.Windows.Rect(0, 0, width, height));
        }
        var target = new RenderTargetBitmap(width, height, 96, 96,
            System.Windows.Media.PixelFormats.Pbgra32);
        System.Windows.Media.RenderOptions.SetBitmapScalingMode(visual,
            System.Windows.Media.BitmapScalingMode.HighQuality);
        target.Render(visual);
        target.Freeze();
        return target;
    }

    private static byte[] BitmapToPng(BitmapSource bitmap)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    [RelayCommand]
    private void ReuseHistory(HistoryItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }
        PromptText = item.Prompt;
        Status = LocalizationService.T("Status_PromptFromHistory");
    }

    [RelayCommand]
    private void ReplayHistory(HistoryItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }
        if (!string.IsNullOrEmpty(item.VideoPath) && File.Exists(item.VideoPath))
        {
            VideoPath = item.VideoPath;
            SelectedTabIndex = 2;
            Status = LocalizationService.T("Status_VideoFromHistory");
            OpenVideoRequested?.Invoke(item.VideoPath);
            return;
        }
        if (item.ImageBytes is { Length: > 0 })
        {
            var bitmap = CreateBitmap(item.ImageBytes);
            ResultImages.Clear();
            ResultImages.Add(bitmap);
            SelectedResult = bitmap;
            SelectedTabIndex = 0;
            Status = LocalizationService.T("Status_ImageFromHistory");
            return;
        }
        Status = LocalizationService.T("Status_NothingToShow");
    }

    [RelayCommand]
    private void OpenSettings()
    {
        var window = new Views.SettingsWindow(_settings)
        {
            Owner = System.Windows.Application.Current.MainWindow
        };
        if (window.ShowDialog() == true)
        {
            _settings.Save();
            _client.SetApiKey(_settings.ApiKey);
            _tripoService.SetApiKey(_settings.TripoApiKey);
            ApplyLanguage(_settings.Language);
            RefreshPricing();
            Status = LocalizationService.T("Status_SettingsSaved");
            OnPropertyChanged(nameof(CanGenerate));
            OnPropertyChanged(nameof(CanGenerate3D));
            OnPropertyChanged(nameof(TripoKeyStatus));
            RefreshStylizeAvailability();
        }
    }

    [RelayCommand]
    private void ClearHistory()
    {
        History.Clear();
    }

    private void AddHistory(string kind, string prompt, byte[]? imageBytes, string? mime, string? videoPath)
    {
        object? thumbnail = null;
        if (imageBytes is not null)
        {
            try
            {
                thumbnail = CreateBitmap(imageBytes);
            }
            catch
            {
            }
        }
        History.Insert(0, new HistoryItemViewModel
        {
            Prompt = prompt,
            Kind = LocalizationService.Instance.TranslateLiteral(
                kind.StartsWith("HistoryKind_", StringComparison.Ordinal)
                    ? LocalizationService.T(kind)
                    : kind),
            CreatedAt = DateTime.Now,
            Thumbnail = thumbnail,
            ImageBytes = imageBytes,
            ImageMimeType = mime,
            VideoPath = videoPath
        });
    }

    private static BitmapSource CreateBitmap(byte[] data)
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

    private static AspectRatio ParseAspectRatio(string value) => value switch
    {
        "16:9" => AspectRatio.Landscape16x9,
        "9:16" => AspectRatio.Portrait9x16,
        "4:3" => AspectRatio.Landscape4x3,
        "3:4" => AspectRatio.Portrait3x4,
        "3:2" => AspectRatio.Landscape3x2,
        "2:3" => AspectRatio.Portrait2x3,
        _ => AspectRatio.Square1x1
    };

    private static string MimeFromExtension(string extension) => extension.ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        _ => "image/png"
    };
}
