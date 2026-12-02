using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Yuhui;

public sealed class EdgeProgressWindow : Window
{
    private readonly Border _fill;

    public event Action? ExpandRequested;

    public EdgeProgressWindow()
    {
        Width = 9;
        Height = 84;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        ShowInTaskbar = false;
        Topmost = true;
        ShowActivated = false;

        var canvas = new Grid { Background = System.Windows.Media.Brushes.Transparent };
        var rail = new Border
        {
            Width = 5,
            Height = 76,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
            CornerRadius = new CornerRadius(3),
            Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(177, 196, 185)),
            Opacity = .88
        };
        _fill = new Border
        {
            Width = 5,
            Height = 1,
            VerticalAlignment = VerticalAlignment.Bottom,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
            CornerRadius = new CornerRadius(3),
            Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(233, 139, 73))
        };
        canvas.Children.Add(rail);
        canvas.Children.Add(_fill);
        Content = canvas;
        MouseEnter += (_, _) => ExpandRequested?.Invoke();
    }

    public void UpdateProgress(double progress)
    {
        _fill.Height = Math.Max(2, 76 * Math.Clamp(progress, 0, 1));
    }

    public void ShowAtRightEdge()
    {
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Right - Width;
        Top = workArea.Top + Math.Max(88, workArea.Height * .19);
        if (!IsVisible) Show();
    }
}
