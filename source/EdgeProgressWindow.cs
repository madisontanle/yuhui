using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MediaBrushes = System.Windows.Media.Brushes;
using MediaColor = System.Windows.Media.Color;
using HAlign = System.Windows.HorizontalAlignment;
using VAlign = System.Windows.VerticalAlignment;

namespace Yuhui;

public sealed class EdgeProgressWindow : Window
{
    private const double RailHeight = 76;
    private readonly Border _fill;

    public event Action? ExpandRequested;

    public EdgeProgressWindow()
    {
        Width = 9;
        Height = 84;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = MediaBrushes.Transparent;
        ShowInTaskbar = false;
        Topmost = true;
        ShowActivated = false;

        var rail = new Border
        {
            Width = 5,
            Height = RailHeight,
            VerticalAlignment = VAlign.Center,
            HorizontalAlignment = HAlign.Center,
            CornerRadius = new CornerRadius(3),
            Background = new SolidColorBrush(MediaColor.FromRgb(177, 196, 185)),
            Opacity = .88
        };
        _fill = new Border
        {
            Width = 5,
            Height = 2,
            VerticalAlignment = VAlign.Bottom,
            HorizontalAlignment = HAlign.Center,
            CornerRadius = new CornerRadius(3),
            Background = new SolidColorBrush(MediaColor.FromRgb(233, 139, 73))
        };

        var grid = new Grid { Background = MediaBrushes.Transparent };
        grid.Children.Add(rail);
        grid.Children.Add(_fill);
        Content = grid;
        MouseEnter += (_, _) => ExpandRequested?.Invoke();
    }

    public void UpdateProgress(double progress) =>
        _fill.Height = Math.Max(2, RailHeight * Math.Clamp(progress, 0, 1));

    public void ShowAtRightEdge()
    {
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Right - Width;
        Top = workArea.Top + Math.Max(88, workArea.Height * .19);
        if (!IsVisible) Show();
    }
}
