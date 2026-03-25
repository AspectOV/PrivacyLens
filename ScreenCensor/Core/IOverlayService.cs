using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Core;

public interface IOverlayService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task ShowDetectionsAsync(
        IReadOnlyList<DetectionResult> detections,
        CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
    Task ShutdownAsync(CancellationToken cancellationToken = default);
}