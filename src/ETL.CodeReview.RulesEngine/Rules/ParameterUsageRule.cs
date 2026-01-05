using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks for consistent parameter usage across mappings and tasks
/// </summary>
public class ParameterUsageRule : RuleBase
{
    public override string RuleId => "DESIGN-002";
    public override string RuleName => "Parameter Usage Consistency";
    public override string Category => "Design";
    public override string Description => "Parameters should be used consistently and follow naming conventions";

    public override IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask)
    {
        // Check if task references a mapping but doesn't use parameters
        if (!string.IsNullOrEmpty(mappingTask.MappingName) && 
            string.IsNullOrEmpty(mappingTask.OriginalMetadataJson))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Info,
                Message = $"Mapping task '{mappingTask.Name}' may not have parameter configuration",
                Recommendation = "Ensure parameters are properly configured for runtime flexibility",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            };
        }
    }
}
