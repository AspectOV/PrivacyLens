using System.Collections.Generic;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace ScreenCensor.Overlay;

public sealed partial class OverlayWindow : Window
{
    public OverlayWindow()
    {
        InitializeComponent();
    }

    public void ClearRectangles()
    {
        OverlayCanvas.Children.Clear();
    }

    public void DrawRectangles(IEnumerable<OverlayRectangle> rectangles)
    {
        OverlayCanvas.Children.Clear();

        foreach (OverlayRectangle rect in rectangles)
        {
            Rectangle box = new()
            {
                Width = rect.Width,
                Height = rect.Height,
                Fill = new SolidColorBrush(Colors.Black)
            };

            Canvas.SetLeft(box, rect.X);
            Canvas.SetTop(box, rect.Y);
            OverlayCanvas.Children.Add(box);
        }
    }
}