using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks for task naming conventions
/// </summary>
public class TaskNamingConventionRule : RuleBase
{
    public override string RuleId => "NAMING-002";
    public override string RuleName => "Task Naming Convention";
    public override string Category => "Naming";
    public override string Description => "Mapping tasks should follow standard naming conventions";

    public string? RequiredPrefix { get; set; }
    public string? RequiredSuffix { get; set; } = "_Task";
    public bool AllowSpaces { get; set; } = false;

    public override IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask)
    {
        var violations = new List<RuleResult>();

        // Check for spaces
        if (!AllowSpaces && mappingTask.Name.Contains(' '))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Task name contains spaces: '{mappingTask.Name}'",
                Recommendation = "Use underscores or camelCase instead of spaces",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            });
        }

        // Check suffix
        if (!string.IsNullOrEmpty(RequiredSuffix) && !mappingTask.Name.EndsWith(RequiredSuffix, StringComparison.OrdinalIgnoreCase))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Task name does not end with required suffix '{RequiredSuffix}': '{mappingTask.Name}'",
                Recommendation = $"Rename to end with '{RequiredSuffix}'",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            });
        }

        return violations;
    }
}
