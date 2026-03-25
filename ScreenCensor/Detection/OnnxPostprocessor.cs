using ScreenCensor.Core;
using System.Collections.Generic;

namespace ScreenCensor.Detection;

public static class OnnxPostprocessor
{
    public static IReadOnlyList<DetectionResult> ParseOutputs(
        object? rawOutput,
        DetectorModelConfig config,
        IReadOnlyList<string> labels)
    {
        // Placeholder postprocessing
        return System.Array.Empty<DetectionResult>();
    }
}