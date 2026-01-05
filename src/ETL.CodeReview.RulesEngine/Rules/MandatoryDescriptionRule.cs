using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks that mappings have proper descriptions
/// </summary>
public class MandatoryDescriptionRule : RuleBase
{
    public override string RuleId => "DOC-001";
    public override string RuleName => "Mandatory Description";
    public override string Category => "Documentation";
    public override string Description => "All mappings and tasks should have meaningful descriptions";

    public int MinDescriptionLength { get; set; } = 10;

    public override IEnumerable<RuleResult> CheckMapping(Mapping mapping)
    {
        if (string.IsNullOrWhiteSpace(mapping.Description))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping '{mapping.Name}' has no description",
                Recommendation = "Add a meaningful description explaining the purpose of this mapping",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            };
        }
        else if (mapping.Description.Length < MinDescriptionLength)
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Info,
                Message = $"Mapping '{mapping.Name}' has a very short description ({mapping.Description.Length} characters)",
                Recommendation = $"Provide a more detailed description (at least {MinDescriptionLength} characters)",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            };
        }
    }

    public override IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask)
    {
        if (string.IsNullOrWhiteSpace(mappingTask.Description))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping task '{mappingTask.Name}' has no description",
                Recommendation = "Add a meaningful description explaining the purpose of this task",
                ObjectType = "MappingTask",
                MappingTaskId = mappingTask.Id,
                ObjectName = mappingTask.Name,
                FolderPath = mappingTask.FolderPath
            };
        }
    }

    public override IEnumerable<RuleResult> CheckTaskflow(Taskflow taskflow)
    {
        if (string.IsNullOrWhiteSpace(taskflow.Description))
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Taskflow '{taskflow.Name}' has no description",
                Recommendation = "Add a meaningful description explaining the purpose of this workflow",
                ObjectType = "Taskflow",
                TaskflowId = taskflow.Id,
                ObjectName = taskflow.Name,
                FolderPath = taskflow.FolderPath
            };
        }
    }
}
