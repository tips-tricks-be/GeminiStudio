using System.Diagnostics;
using System.IO;
using System.Windows;
using GeminiStudio.App.ViewModels;
using GeminiStudio.Core.Localization;

namespace GeminiStudio.App;

public partial class MainWindow : Window
{
    private MainViewModel? _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        AllowDrop = true;
        Drop += OnDrop;
        DataContextChanged += OnDataContextChanged;
        TrySetIcon();
        Attach(DataContext as MainViewModel);
    }

    private void TrySetIcon()
    {
        try
        {
            var info = System.Windows.Application.GetResourceStream(
                new Uri("pack://application:,,,/app.ico"));
            if (info is not null)
            {
                Icon = System.Windows.Media.Imaging.BitmapFrame.Create(info.Stream);
            }
        }
        catch
        {
        }
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e) =>
        Attach(e.NewValue as MainViewModel);

    private void Attach(MainViewModel? viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.OpenVideoRequested -= OpenInSystemPlayer;
            _viewModel.MyPresets.CollectionChanged -= OnPresetsChanged;
        }
        _viewModel = viewModel;
        if (_viewModel is not null)
        {
            _viewModel.OpenVideoRequested += OpenInSystemPlayer;
            _viewModel.MyPresets.CollectionChanged += OnPresetsChanged;
        }
    }

    private void OnPresetsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
        {
            PresetScroll.ScrollToTop();
        }
    }

    private void OpenInSystemPlayer(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                if (DataContext is MainViewModel vm0)
                {
                    vm0.Status = LocalizationService.T("Status_NoVideoToOpen");
                }
                return;
            }
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
            if (DataContext is MainViewModel vm)
            {
                vm.Status = LocalizationService.T("Status_VideoOpened");
            }
        }
        catch (Exception ex)
        {
            if (DataContext is MainViewModel vm)
            {
                vm.Status = LocalizationService.Format("Status_VideoOpenFailed", ex.Message);
            }
        }
    }

    private void OnDrop(object sender, DragEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
        {
            return;
        }
        if (e.Data.GetDataPresent(DataFormats.FileDrop) &&
            e.Data.GetData(DataFormats.FileDrop) is string[] files &&
            files.Length > 0)
        {
            viewModel.SetReferenceFromFile(files[0]);
            viewModel.SelectedTabIndex = e.KeyStates.HasFlag(DragDropKeyStates.ControlKey) ? 1 : 0;
        }
    }

    private void PlayVideo(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm && !string.IsNullOrEmpty(vm.VideoPath))
        {
            OpenInSystemPlayer(vm.VideoPath);
        }
        else if (DataContext is MainViewModel vm2)
        {
            vm2.Status = LocalizationService.T("Status_NoVideoToOpen");
        }
    }

    private void OnImageClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount < 2)
        {
            return;
        }
        if (sender is System.Windows.Controls.Image image && image.Source is System.Windows.Media.Imaging.BitmapSource bitmap)
        {
            var viewer = new Views.ImageViewerWindow(bitmap)
            {
                Owner = this
            };
            viewer.Show();
        }
    }

    private void OnCopyAnalysis(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel vm || string.IsNullOrWhiteSpace(vm.AnalysisResult))
        {
            return;
        }

        try
        {
            Clipboard.SetText(vm.AnalysisResult);
            vm.Status = LocalizationService.T("Status_AnalysisCopied");
        }
        catch (Exception ex)
        {
            MessageBox.Show(LocalizationService.Format("Status_CopyFailed", ex.Message), "Gemini Studio",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OnCopyBlenderScript(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel vm || string.IsNullOrWhiteSpace(vm.BlenderScript))
        {
            return;
        }

        try
        {
            Clipboard.SetText(vm.BlenderScript);
            vm.Status = LocalizationService.T("Status_ScriptCopied");
        }
        catch (Exception ex)
        {
            MessageBox.Show(LocalizationService.Format("Status_CopyFailed", ex.Message), "Gemini Studio",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
