using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.IO.Compression;
using System.Text.Json;

namespace ETL.CodeReview.Parsers.IICS;

/// <summary>
/// Extracts and parses IICS export ZIP files
/// </summary>
public class IICSZipExtractor
{
    public async Task<IICSExportData> ExtractAsync(string zipFilePath)
    {
        if (!File.Exists(zipFilePath))
        {
            throw new FileNotFoundException($"ZIP file not found: {zipFilePath}");
        }

        var exportData = new IICSExportData();
        var tempDir = Path.Combine(Path.GetTempPath(), $"IICS_Extract_{Guid.NewGuid()}");

        try
        {
            // Extract ZIP
            Directory.CreateDirectory(tempDir);
            ZipFile.ExtractToDirectory(zipFilePath, tempDir);

            // Find and parse JSON files
            var jsonFiles = Directory.GetFiles(tempDir, "*.json", SearchOption.AllDirectories);

            foreach (var jsonFile in jsonFiles)
            {
                var fileName = Path.GetFileName(jsonFile);
                var content = await File.ReadAllTextAsync(jsonFile);

                // Determine file type and parse accordingly
                if (fileName.Contains("mapping", StringComparison.OrdinalIgnoreCase) && 
                    !fileName.Contains("task", StringComparison.OrdinalIgnoreCase))
                {
                    exportData.MappingJsonFiles.Add(new IICSJsonFile
                    {
                        FileName = fileName,
                        FilePath = jsonFile,
                        Content = content
                    });
                }
                else if (fileName.Contains("mappingtask", StringComparison.OrdinalIgnoreCase) ||
                         fileName.Contains("mapping_task", StringComparison.OrdinalIgnoreCase))
                {
                    exportData.MappingTaskJsonFiles.Add(new IICSJsonFile
                    {
                        FileName = fileName,
                        FilePath = jsonFile,
                        Content = content
                    });
                }
                else if (fileName.Contains("taskflow", StringComparison.OrdinalIgnoreCase) ||
                         fileName.Contains("workflow", StringComparison.OrdinalIgnoreCase))
                {
                    exportData.TaskflowJsonFiles.Add(new IICSJsonFile
                    {
                        FileName = fileName,
                        FilePath = jsonFile,
                        Content = content
                    });
                }
            }

            return exportData;
        }
        finally
        {
            // Cleanup temp directory
            if (Directory.Exists(tempDir))
            {
                try
                {
                    Directory.Delete(tempDir, true);
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }
}

public class IICSExportData
{
    public List<IICSJsonFile> MappingJsonFiles { get; set; } = new();
    public List<IICSJsonFile> MappingTaskJsonFiles { get; set; } = new();
    public List<IICSJsonFile> TaskflowJsonFiles { get; set; } = new();
}

public class IICSJsonFile
{
    public required string FileName { get; set; }
    public required string FilePath { get; set; }
    public required string Content { get; set; }
}
