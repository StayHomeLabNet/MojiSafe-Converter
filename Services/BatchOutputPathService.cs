using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Services;

public sealed class BatchOutputPathService
{
    public string CreateOutputPath(string outputFolderPath, string inputFilePath, BatchOutputNamingOptions namingOptions)
    {
        var fileName = Path.GetFileNameWithoutExtension(inputFilePath);
        var extension = Path.GetExtension(inputFilePath);
        var pattern = string.IsNullOrWhiteSpace(namingOptions.Pattern)
            ? "{name}_converted{ext}"
            : namingOptions.Pattern.Trim();

        var outputFileName = pattern
            .Replace("{name}", fileName, StringComparison.OrdinalIgnoreCase)
            .Replace("{ext}", extension, StringComparison.OrdinalIgnoreCase)
            .Replace("{preset}", namingOptions.PresetName, StringComparison.OrdinalIgnoreCase)
            .Replace("{yyyyMMdd}", DateTime.Now.ToString("yyyyMMdd"), StringComparison.OrdinalIgnoreCase)
            .Replace("{yyyyMMdd_HHmmss}", DateTime.Now.ToString("yyyyMMdd_HHmmss"), StringComparison.OrdinalIgnoreCase);

        outputFileName = Path.GetFileName(outputFileName);
        if (string.IsNullOrWhiteSpace(outputFileName))
        {
            outputFileName = $"{fileName}_converted{extension}";
        }

        if (Path.GetExtension(outputFileName).Length == 0)
        {
            outputFileName += extension;
        }

        return Path.Combine(outputFolderPath, outputFileName);
    }
}
