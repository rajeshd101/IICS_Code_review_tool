using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks that mapping tasks have proper error handling configuration
/// </summary>
public class ErrorHandlingConfigurationRule : RuleBase
{
    public override string RuleId => "ERROR-001";
    public override string RuleName => "Error Handling Configuration";
    public override string Category => "Error Handling";
    public override string Description => "Mapping tasks should have proper error logging and threshold configuration";

    public override IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask)
    {
        var violations = new List<RuleResult>();

        // Check for error log path
        if (string.IsNullOrWhiteSpace(mappingTask.ErrorLogPath))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Error,
                Message = $"Mapping task '{mappingTask.Name}' has no error log path configured",
                Recommendation = "Configure an error log path to capture rejected records",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            });
        }

        // Check for error threshold
        if (!mappingTask.ErrorThreshold.HasValue || mappingTask.ErrorThreshold.Value == 0)
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping task '{mappingTask.Name}' has no error threshold configured",
                Recommendation = "Set an appropriate error threshold to control when the task should fail",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            });
        }

        return violations;
    }
}
