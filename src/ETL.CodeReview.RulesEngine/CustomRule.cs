using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine;

/// <summary>
/// A custom rule defined by the user at runtime
/// </summary>
public class CustomRule : RuleBase
{
    public override string RuleId { get; }
    public override string RuleName { get; }
    public override string Category { get; }
    public override string Description { get; }
    
    public string CheckType { get; set; } = "Mapping"; // Mapping, MappingTask, Transformation
    public string ConditionExpression { get; set; } = string.Empty;
    public string ViolationMessage { get; set; } = string.Empty;
    public string RecommendationText { get; set; } = string.Empty;
    public Severity CustomSeverity { get; set; } = Severity.Warning;

    public CustomRule(string ruleId, string ruleName, string category, string description)
    {
        RuleId = ruleId;
        RuleName = ruleName;
        Category = category;
        Description = description;
    }

    public override IEnumerable<RuleResult> CheckMapping(Mapping mapping)
    {
        if (CheckType != "Mapping") yield break;

        if (EvaluateCondition(mapping))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = CustomSeverity,
                Message = ViolationMessage,
                Recommendation = RecommendationText,
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            };
        }
    }

    public override IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask)
    {
        if (CheckType != "MappingTask") yield break;

        if (EvaluateCondition(mappingTask))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = CustomSeverity,
                Message = ViolationMessage,
                Recommendation = RecommendationText,
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            };
        }
    }

    public override IEnumerable<RuleResult> CheckTransformation(Transformation transformation)
    {
        if (CheckType != "Transformation") yield break;

        if (EvaluateCondition(transformation))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = CustomSeverity,
                Message = ViolationMessage,
                Recommendation = RecommendationText,
                ObjectType = "Transformation",
                TransformationId = transformation.Id,
                ObjectName = transformation.Name
            };
        }
    }

    private bool EvaluateCondition(object obj)
    {
        try
        {
            // Simple condition evaluation based on common patterns
            if (string.IsNullOrEmpty(ConditionExpression))
                return false;

            var condition = ConditionExpression.ToLower();

            // Check for name-based conditions
            if (condition.Contains("name.contains"))
            {
                var searchTerm = ExtractQuotedValue(condition);
                var name = GetObjectName(obj);
                return name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
            }

            if (condition.Contains("name.startswith"))
            {
                var searchTerm = ExtractQuotedValue(condition);
                var name = GetObjectName(obj);
                return name.StartsWith(searchTerm, StringComparison.OrdinalIgnoreCase);
            }

            if (condition.Contains("name.length >"))
            {
                var length = ExtractNumber(condition);
                var name = GetObjectName(obj);
                return name.Length > length;
            }

            if (condition.Contains("description.isempty"))
            {
                var description = GetObjectDescription(obj);
                return string.IsNullOrWhiteSpace(description);
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    private string GetObjectName(object obj)
    {
        return obj switch
        {
            Mapping m => m.Name,
            MappingTask mt => mt.Name,
            Transformation t => t.Name,
            _ => string.Empty
        };
    }

    private string GetObjectDescription(object obj)
    {
        return obj switch
        {
            Mapping m => m.Description ?? string.Empty,
            MappingTask mt => string.Empty,
            Transformation t => string.Empty,
            _ => string.Empty
        };
    }

    private string ExtractQuotedValue(string expression)
    {
        var start = expression.IndexOf('"');
        var end = expression.LastIndexOf('"');
        if (start >= 0 && end > start)
        {
            return expression.Substring(start + 1, end - start - 1);
        }
        return string.Empty;
    }

    private int ExtractNumber(string expression)
    {
        var parts = expression.Split('>');
        if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int number))
        {
            return number;
        }
        return 0;
    }
}
