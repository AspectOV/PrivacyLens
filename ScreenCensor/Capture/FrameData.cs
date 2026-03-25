using System;

namespace ScreenCensor.Capture;

public sealed class FrameData
{
    public byte[] PixelData { get; set; } = Array.Empty<byte>();
    public int Width { get; set; }
    public int Height { get; set; }

    // Example: BGRA8 = 4
    public int BytesPerPixel { get; set; } = 4;

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}