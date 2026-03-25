using ScreenCensor.Core;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Capture;

public sealed class CaptureService : IFrameSource
{
    private bool _isRunning;

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        _isRunning = true;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        _isRunning = false;
        return Task.CompletedTask;
    }

    public Task<FrameData?> GetNextFrameAsync(CancellationToken cancellationToken = default)
    {
        if (!_isRunning)
        {
            return Task.FromResult<FrameData?>(null);
        }

        // Placeholder until real Windows.Graphics.Capture logic is added
        FrameData frame = new()
        {
            Width = 0,
            Height = 0,
            PixelData = Array.Empty<byte>(),
            BytesPerPixel = 4,
            TimestampUtc = DateTime.UtcNow
        };

        return Task.FromResult<FrameData?>(frame);
    }
}