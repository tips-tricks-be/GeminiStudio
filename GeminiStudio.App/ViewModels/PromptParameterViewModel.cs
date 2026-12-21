using CommunityToolkit.Mvvm.ComponentModel;
using GeminiStudio.Core.Localization;
using GeminiStudio.Core.Prompts;

namespace GeminiStudio.App.ViewModels;

public sealed partial class PromptParameterViewModel : ObservableObject
{
    public PromptParameter Parameter { get; }

    public string Label => Parameter.Label;

    public bool IsText => Parameter.Kind == PromptParameterKind.Text;
    public bool IsSlider => Parameter.Kind == PromptParameterKind.Slider;
    public bool IsOption => Parameter.Kind == PromptParameterKind.Option;

    public IReadOnlyList<string> Options => Parameter.Options;

    public double Min => Parameter.Min;
    public double Max => Parameter.Max;
    public double Step => Parameter.Step;

    [ObservableProperty]
    private string _value;

    [ObservableProperty]
    private double _sliderValue;

    public PromptParameterViewModel(PromptParameter parameter)
    {
        Parameter = parameter;
        _value = parameter.DefaultValue ?? string.Empty;
        _sliderValue = double.TryParse(_value, out var parsed) ? parsed : (parameter.Min + parameter.Max) / 2;
    }

    partial void OnSliderValueChanged(double value)
    {
        Value = value.ToString("0.##");
    }

    partial void OnValueChanged(string value)
    {
        if (IsSlider && double.TryParse(value, out var parsed) && Math.Abs(parsed - SliderValue) > 0.001)
        {
            SliderValue = parsed;
        }
    }

    public string EffectiveValue => LocalizationService.Instance.TranslateLiteral(Value);
}
