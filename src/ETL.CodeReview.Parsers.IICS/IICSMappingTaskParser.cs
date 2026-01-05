using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.Text.Json;

namespace ETL.CodeReview.Parsers.IICS;

/// <summary>
/// Parses IICS mapping task JSON to canonical MappingTask entity
/// </summary>
public class IICSMappingTaskParser
{
    public MappingTask Parse(string jsonContent, int projectId)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonContent);
            var root = doc.RootElement;

            var mappingTask = new MappingTask
            {
                ProjectId = projectId,
                Name = GetStringProperty(root, "name") ?? "Unknown",
                Description = GetStringProperty(root, "description"),
                FolderPath = GetStringProperty(root, "location") ?? GetStringProperty(root, "path"),
                Platform = PlatformType.IICS,
                MappingName = GetStringProperty(root, "mappingName"),
                OriginalMetadataJson = jsonContent
            };

            // Parse error handling configuration
            if (root.TryGetProperty("errorHandling", out var errorHandling))
            {
                mappingTask.ErrorLogPath = GetStringProperty(errorHandling, "errorLogPath");
                mappingTask.ErrorThreshold = GetIntProperty(errorHandling, "errorThreshold", null);
                mappingTask.StopOnError = GetBoolProperty(errorHandling, "stopOnError", false);
            }

            // Parse SQL commands
            if (root.TryGetProperty("preSql", out var preSql))
            {
                mappingTask.PreSql = preSql.GetRawText();
            }

            if (root.TryGetProperty("postSql", out var postSql))
            {
                mappingTask.PostSql = postSql.GetRawText();
            }

            return mappingTask;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to parse IICS mapping task JSON: {ex.Message}", ex);
        }
    }

    private string? GetStringProperty(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var prop) && 
            prop.ValueKind == JsonValueKind.String)
        {
            return prop.GetString();
        }
        return null;
    }

    private bool GetBoolProperty(JsonElement element, string propertyName, bool defaultValue)
    {
        if (element.TryGetProperty(propertyName, out var prop) && 
            (prop.ValueKind == JsonValueKind.True || prop.ValueKind == JsonValueKind.False))
        {
            return prop.GetBoolean();
        }
        return defaultValue;
    }

    private int? GetIntProperty(JsonElement element, string propertyName, int? defaultValue)
    {
        if (element.TryGetProperty(propertyName, out var prop) && 
            prop.ValueKind == JsonValueKind.Number)
        {
            return prop.GetInt32();
        }
        return defaultValue;
    }
}
