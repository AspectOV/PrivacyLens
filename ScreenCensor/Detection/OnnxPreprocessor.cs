using ScreenCensor.Capture;
using ScreenCensor.Core;

namespace ScreenCensor.Detection;

public static class OnnxPreprocessor
{
    public static float[] PrepareInput(FrameData frame, DetectorModelConfig config)
    {
        // Placeholder preprocessing
        int size = config.InputWidth * config.InputHeight * 3;
        return new float[size];
    }
}