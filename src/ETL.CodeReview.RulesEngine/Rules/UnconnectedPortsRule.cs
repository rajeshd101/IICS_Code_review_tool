using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks for unconnected ports in transformations
/// </summary>
public class UnconnectedPortsRule : RuleBase
{
    public override string RuleId => "PERF-001";
    public override string RuleName => "Unconnected Ports";
    public override string Category => "Performance";
    public override string Description => "Transformations should not have unconnected ports as they waste resources";

    public override IEnumerable<RuleResult> CheckTransformation(Transformation transformation)
    {
        if (!transformation.IsConnected)
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Transformation '{transformation.Name}' has unconnected ports",
                Recommendation = "Remove unconnected ports or connect them to improve performance",
                ObjectType = "Transformation",
                TransformationId = transformation.Id,
                ObjectName = transformation.Name,
                FolderPath = null
            };
        }
    }
}
