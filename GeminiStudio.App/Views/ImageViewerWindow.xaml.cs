using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace GeminiStudio.App.Views;

public partial class ImageViewerWindow : Window
{
    private double _zoom = 1.0;
    private bool _dragging;
    private Point _lastPosition;

    public ImageViewerWindow(BitmapSource image)
    {
        InitializeComponent();
        ViewerImage.Source = image;
    }

    private void OnMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var factor = e.Delta > 0 ? 1.1 : 1.0 / 1.1;
        SetZoom(_zoom * factor);
    }

    private void OnZoomIn(object sender, RoutedEventArgs e) => SetZoom(_zoom * 1.2);

    private void OnZoomOut(object sender, RoutedEventArgs e) => SetZoom(_zoom / 1.2);

    private void OnReset(object sender, RoutedEventArgs e)
    {
        _zoom = 1.0;
        Scale.ScaleX = 1.0;
        Scale.ScaleY = 1.0;
        Translate.X = 0;
        Translate.Y = 0;
    }

    private void SetZoom(double value)
    {
        _zoom = System.Math.Clamp(value, 0.1, 20.0);
        Scale.ScaleX = _zoom;
        Scale.ScaleY = _zoom;
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragging = true;
        _lastPosition = e.GetPosition(this);
        ((UIElement)sender).CaptureMouse();
    }

    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        _dragging = false;
        ((UIElement)sender).ReleaseMouseCapture();
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging)
        {
            return;
        }
        var position = e.GetPosition(this);
        Translate.X += position.X - _lastPosition.X;
        Translate.Y += position.Y - _lastPosition.Y;
        _lastPosition = position;
    }
}
