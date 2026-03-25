using ScreenCensor.Capture;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Core;

public interface IFrameSource
{
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
    Task<FrameData?> GetNextFrameAsync(CancellationToken cancellationToken = default);
}