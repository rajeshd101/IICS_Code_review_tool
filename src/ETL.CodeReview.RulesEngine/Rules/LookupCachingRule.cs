using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.Text.Json;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Validates lookup transformation caching configuration
/// </summary>
public class LookupCachingRule : RuleBase
{
    public override string RuleId => "PERF-003";
    public override string RuleName => "Lookup Caching Configuration";
    public override string Category => "Performance";
    public override string Description => "Lookup transformations should use appropriate caching strategies for optimal performance";

    public override IEnumerable<RuleResult> CheckTransformation(Transformation transformation)
    {
        var violations = new List<RuleResult>();

        if (transformation.Type != TransformationType.Lookup)
        {
            return violations;
        }

        // Parse properties to check caching configuration
        if (string.IsNullOrEmpty(transformation.PropertiesJson))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Info,
                Message = $"Lookup '{transformation.Name}' has no caching configuration specified",
                Recommendation = "Configure appropriate caching strategy (cached, uncached, or dynamic) based on lookup table size and usage pattern",
                ObjectType = "Transformation",
                TransformationId = transformation.Id,
                ObjectName = transformation.Name
            });
            return violations;
        }

        try
        {
            using var doc = JsonDocument.Parse(transformation.PropertiesJson);
            var root = doc.RootElement;

            // Check for cache configuration
            var cacheEnabled = GetBoolProperty(root, "cacheEnabled", true);
            var cacheType = GetStringProperty(root, "cacheType");

            if (!cacheEnabled)
            {
                violations.Add(new RuleResult
                {
                    RuleId = RuleId,
                    RuleName = RuleName,
                    RuleCategory = Category,
                    Severity = Severity.Warning,
                    Message = $"Lookup '{transformation.Name}' has caching disabled",
                    Recommendation = "Enable caching unless the lookup table is very large or changes frequently. Uncached lookups can significantly impact performance",
                    ObjectType = "Transformation",
                    TransformationId = transformation.Id,
                    ObjectName = transformation.Name
                });
            }
        }
        catch
        {
            // Unable to parse properties, skip
        }

        return violations;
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

    private string? GetStringProperty(JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var prop) && 
            prop.ValueKind == JsonValueKind.String)
        {
            return prop.GetString();
        }
        return null;
    }
}
