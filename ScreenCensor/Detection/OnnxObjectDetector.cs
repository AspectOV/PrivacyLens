using ScreenCensor.Capture;
using ScreenCensor.Core;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Detection;

public sealed class OnnxObjectDetector : IObjectDetector
{
    private readonly DetectorModelPackage _modelPackage;

    public OnnxObjectDetector(DetectorModelPackage modelPackage)
    {
        _modelPackage = modelPackage;
    }

    public Task<IReadOnlyList<DetectionResult>> DetectAsync(
        FrameData frame,
        CancellationToken cancellationToken = default)
    {
        // Placeholder until ONNX Runtime is wired up
        IReadOnlyList<DetectionResult> detections = System.Array.Empty<DetectionResult>();
        return Task.FromResult(detections);
    }
}