using ScreenCensor.Capture;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Core;

public interface IObjectDetector
{
    Task<IReadOnlyList<DetectionResult>> DetectAsync(
        FrameData frame,
        CancellationToken cancellationToken = default);
}