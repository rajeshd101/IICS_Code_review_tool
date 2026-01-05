using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.Text.Json;

namespace ETL.CodeReview.Parsers.IICS;

/// <summary>
/// Parses IICS mapping JSON to canonical Mapping entity
/// </summary>
public class IICSMappingParser
{
    public Mapping Parse(string jsonContent, int projectId)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonContent);
            var root = doc.RootElement;

            var mapping = new Mapping
            {
                ProjectId = projectId,
                Name = GetStringProperty(root, "name") ?? "Unknown",
                Description = GetStringProperty(root, "description"),
                FolderPath = GetStringProperty(root, "location") ?? GetStringProperty(root, "path"),
                Platform = PlatformType.IICS,
                OriginalMetadataJson = jsonContent
            };

            // Parse transformations if available
            if (root.TryGetProperty("transformations", out var transformations) && 
                transformations.ValueKind == JsonValueKind.Array)
            {
                foreach (var transElement in transformations.EnumerateArray())
                {
                    var transformation = ParseTransformation(transElement);
                    if (transformation != null)
                    {
                        mapping.Transformations.Add(transformation);
                    }
                }
            }

            return mapping;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to parse IICS mapping JSON: {ex.Message}", ex);
        }
    }

    private Transformation? ParseTransformation(JsonElement element)
    {
        try
        {
            var name = GetStringProperty(element, "name");
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var typeStr = GetStringProperty(element, "type") ?? "Unknown";
            var transformationType = MapTransformationType(typeStr);

            var transformation = new Transformation
            {
                Name = name,
                Description = GetStringProperty(element, "description"),
                Type = transformationType,
                IsConnected = GetBoolProperty(element, "isConnected", true),
                PortCount = GetIntProperty(element, "portCount", 0),
                ExpressionCount = GetIntProperty(element, "expressionCount", 0)
            };

            // Store detailed properties as JSON
            if (element.TryGetProperty("properties", out var props))
            {
                transformation.PropertiesJson = props.GetRawText();
            }

            if (element.TryGetProperty("expressions", out var exprs))
            {
                transformation.ExpressionsJson = exprs.GetRawText();
            }

            if (element.TryGetProperty("ports", out var ports))
            {
                transformation.PortsJson = ports.GetRawText();
            }

            return transformation;
        }
        catch
        {
            return null;
        }
    }

    private TransformationType MapTransformationType(string iicsType)
    {
        return iicsType.ToLowerInvariant() switch
        {
            "source" => TransformationType.Source,
            "target" => TransformationType.Target,
            "expression" => TransformationType.Expression,
            "filter" => TransformationType.Filter,
            "joiner" => TransformationType.Joiner,
            "lookup" => TransformationType.Lookup,
            "aggregator" => TransformationType.Aggregator,
            "router" => TransformationType.Router,
            "sorter" => TransformationType.Sorter,
            "union" => TransformationType.Union,
            "rank" => TransformationType.Rank,
            _ => TransformationType.Unknown
        };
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

    private int GetIntProperty(JsonElement element, string propertyName, int defaultValue)
    {
        if (element.TryGetProperty(propertyName, out var prop) && 
            prop.ValueKind == JsonValueKind.Number)
        {
            return prop.GetInt32();
        }
        return defaultValue;
    }
}
