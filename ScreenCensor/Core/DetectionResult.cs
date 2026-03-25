namespace ScreenCensor.Core;

public sealed class DetectionResult
{
    public string Label { get; set; } = string.Empty;
    public float Confidence { get; set; }

    // Bounding box in frame-space coordinates
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
}