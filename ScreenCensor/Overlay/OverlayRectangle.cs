namespace ScreenCensor.Overlay;

public sealed class OverlayRectangle
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public string Label { get; set; } = string.Empty;
    public float Confidence { get; set; }
}