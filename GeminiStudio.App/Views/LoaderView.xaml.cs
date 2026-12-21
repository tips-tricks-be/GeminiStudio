using System.Windows;
using System.Windows.Controls;

namespace GeminiStudio.App.Views;

public partial class LoaderView : UserControl
{
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(LoaderView),
        new PropertyMetadata("Bezig..."));

    public static readonly DependencyProperty DetailProperty = DependencyProperty.Register(
        nameof(Detail), typeof(string), typeof(LoaderView),
        new PropertyMetadata(string.Empty));

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string Detail
    {
        get => (string)GetValue(DetailProperty);
        set => SetValue(DetailProperty, value);
    }

    public LoaderView()
    {
        InitializeComponent();
    }
}
