using ETL.CodeReview.DataAccess;
using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.Parsers.IICS;
using Microsoft.EntityFrameworkCore;

namespace ETL.CodeReview.Services;

/// <summary>
/// Service for ingesting metadata from IICS exports
/// </summary>
public class MetadataIngestionService
{
    private readonly CodeReviewDbContext _context;
    private readonly IICSZipExtractor _zipExtractor;
    private readonly IICSMappingParser _mappingParser;
    private readonly IICSMappingTaskParser _mappingTaskParser;

    public MetadataIngestionService(
        CodeReviewDbContext context,
        IICSZipExtractor zipExtractor,
        IICSMappingParser mappingParser,
        IICSMappingTaskParser mappingTaskParser)
    {
        _context = context;
        _zipExtractor = zipExtractor;
        _mappingParser = mappingParser;
        _mappingTaskParser = mappingTaskParser;
    }

    public async Task<IngestionResult> IngestIICSZipAsync(int projectId, string zipFilePath, IProgress<string>? progress = null)
    {
        var result = new IngestionResult();

        try
        {
            progress?.Report("Extracting ZIP file...");
            var exportData = await _zipExtractor.ExtractAsync(zipFilePath);

            progress?.Report($"Found {exportData.MappingJsonFiles.Count} mappings, {exportData.MappingTaskJsonFiles.Count} mapping tasks");

            // Parse mappings
            foreach (var mappingFile in exportData.MappingJsonFiles)
            {
                try
                {
                    progress?.Report($"Parsing mapping: {mappingFile.FileName}");
                    var mapping = _mappingParser.Parse(mappingFile.Content, projectId);
                    _context.Mappings.Add(mapping);
                    result.MappingsParsed++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Failed to parse mapping {mappingFile.FileName}: {ex.Message}");
                }
            }

            // Parse mapping tasks
            foreach (var taskFile in exportData.MappingTaskJsonFiles)
            {
                try
                {
                    progress?.Report($"Parsing mapping task: {taskFile.FileName}");
                    var mappingTask = _mappingTaskParser.Parse(taskFile.Content, projectId);
                    _context.MappingTasks.Add(mappingTask);
                    result.MappingTasksParsed++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Failed to parse mapping task {taskFile.FileName}: {ex.Message}");
                }
            }

            progress?.Report("Saving to database...");
            await _context.SaveChangesAsync();

            // Update project metadata sync time
            var project = await _context.Projects.FindAsync(projectId);
            if (project != null)
            {
                project.LastMetadataSync = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            result.IsSuccess = true;
            progress?.Report("Ingestion completed successfully");
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Errors.Add($"Ingestion failed: {ex.Message}");
        }

        return result;
    }
}

public class IngestionResult
{
    public bool IsSuccess { get; set; }
    public int MappingsParsed { get; set; }
    public int MappingTasksParsed { get; set; }
    public int TaskflowsParsed { get; set; }
    public List<string> Errors { get; set; } = new();
}
