using System.Collections.Generic;

namespace ScreenCensor.Core;

public sealed class DetectorModelPackage
{
    public string FolderPath { get; set; } = string.Empty;
    public string ModelPath { get; set; } = string.Empty;
    public string LabelsPath { get; set; } = string.Empty;

    public DetectorModelConfig Config { get; set; } = new();
    public IReadOnlyList<string> Labels { get; set; } = System.Array.Empty<string>();
}