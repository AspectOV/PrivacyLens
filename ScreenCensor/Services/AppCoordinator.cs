using ScreenCensor.Core;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Services;

public sealed class AppCoordinator
{
    private readonly IFrameSource _frameSource;
    private readonly IObjectDetector _objectDetector;
    private readonly IOverlayService _overlayService;

    public AppCoordinator(
        IFrameSource frameSource,
        IObjectDetector objectDetector,
        IOverlayService overlayService)
    {
        _frameSource = frameSource;
        _objectDetector = objectDetector;
        _overlayService = overlayService;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        await _overlayService.InitializeAsync(cancellationToken);
        await _frameSource.StartAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _frameSource.StopAsync(cancellationToken);
        await _overlayService.ShutdownAsync(cancellationToken);
    }

    public async Task TickAsync(CancellationToken cancellationToken = default)
    {
        var frame = await _frameSource.GetNextFrameAsync(cancellationToken);
        if (frame is null)
        {
            return;
        }

        var detections = await _objectDetector.DetectAsync(frame, cancellationToken);
        await _overlayService.ShowDetectionsAsync(detections, cancellationToken);
    }
}