using System.Collections.Generic;

namespace ScreenCensor.Core;

public sealed class DetectorModelConfig
{
    public string Name { get; set; } = string.Empty;
    public int InputWidth { get; set; } = 640;
    public int InputHeight { get; set; } = 640;
    public float ConfidenceThreshold { get; set; } = 0.5f;
    public float NmsThreshold { get; set; } = 0.45f;

    // Example: "xywh_center", "xyxy"
    public string BoxFormat { get; set; } = "xywh_center";

    public string ModelFile { get; set; } = "model.onnx";
    public string LabelsFile { get; set; } = "labels.txt";

    public List<string> SupportedLabels { get; set; } = new();
}