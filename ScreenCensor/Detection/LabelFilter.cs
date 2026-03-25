using ScreenCensor.Core;
using System.Collections.Generic;

namespace ScreenCensor.Detection;

public static class LabelFilter
{
    public static IReadOnlyList<DetectionResult> KeepAllowedLabels(
        IReadOnlyList<DetectionResult> detections,
        IReadOnlySet<string> allowedLabels)
    {
        if (allowedLabels.Count == 0)
        {
            return detections;
        }

        List<DetectionResult> filtered = new();

        foreach (DetectionResult detection in detections)
        {
            if (allowedLabels.Contains(detection.Label))
            {
                filtered.Add(detection);
            }
        }

        return filtered;
    }
}