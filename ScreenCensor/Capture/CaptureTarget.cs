namespace ScreenCensor.Capture;

public sealed class CaptureTarget
{
    public string DisplayName { get; set; } = string.Empty;

    // Can represent a window handle later
    public nint WindowHandle { get; set; }

    public bool IsDisplay { get; set; }
    public bool IsWindow => !IsDisplay;
}