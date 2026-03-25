using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ScreenCensor.Core;

namespace ScreenCensor.Overlay;

public sealed class OverlayService : IOverlayService
{
    private OverlayWindow? _overlayWindow;

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _overlayWindow ??= new OverlayWindow();
        _overlayWindow.Activate();
        return Task.CompletedTask;
    }

    public Task ShowDetectionsAsync(
        IReadOnlyList<DetectionResult> detections,
        CancellationToken cancellationToken = default)
    {
        _overlayWindow ??= new OverlayWindow();
        _overlayWindow.Activate();

        List<OverlayRectangle> rectangles = new();

        foreach (DetectionResult detection in detections)
        {
            rectangles.Add(new OverlayRectangle
            {
                X = detection.X,
                Y = detection.Y,
                Width = detection.Width,
                Height = detection.Height,
                Label = detection.Label,
                Confidence = detection.Confidence
            });
        }

        _overlayWindow.DrawRectangles(rectangles);
        return Task.CompletedTask;
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _overlayWindow?.ClearRectangles();
        return Task.CompletedTask;
    }

    public Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        _overlayWindow?.Close();
        _overlayWindow = null;
        return Task.CompletedTask;
    }
}