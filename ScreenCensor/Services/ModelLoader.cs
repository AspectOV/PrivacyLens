using ScreenCensor.Core;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenCensor.Services;

public sealed class ModelLoader
{
    public async Task<DetectorModelPackage> LoadAsync(
        string modelFolderPath,
        CancellationToken cancellationToken = default)
    {
        string configPath = Path.Combine(modelFolderPath, "config.json");
        string labelsPath = Path.Combine(modelFolderPath, "labels.txt");

        DetectorModelConfig config = new();

        if (File.Exists(configPath))
        {
            string configJson = await File.ReadAllTextAsync(configPath, cancellationToken);
            config = JsonSerializer.Deserialize<DetectorModelConfig>(configJson)
                     ?? new DetectorModelConfig();
        }

        IReadOnlyList<string> labels = System.Array.Empty<string>();

        if (File.Exists(labelsPath))
        {
            labels = await File.ReadAllLinesAsync(labelsPath, cancellationToken);
        }

        return new DetectorModelPackage
        {
            FolderPath = modelFolderPath,
            ModelPath = Path.Combine(modelFolderPath, config.ModelFile),
            LabelsPath = labelsPath,
            Config = config,
            Labels = labels
        };
    }
}