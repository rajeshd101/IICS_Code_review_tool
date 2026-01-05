using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Warns when a mapping has too many transformations
/// </summary>
public class ExcessiveTransformationsRule : RuleBase
{
    public override string RuleId => "PERF-004";
    public override string RuleName => "Excessive Transformations";
    public override string Category => "Performance";
    public override string Description => "Mappings with too many transformations can be difficult to maintain and may have performance issues";

    public int MaxTransformations { get; set; } = 20;

    public override IEnumerable<RuleResult> CheckMapping(Mapping mapping)
    {
        var transformationCount = mapping.Transformations.Count;

        if (transformationCount > MaxTransformations)
        {
            yield return new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping '{mapping.Name}' has {transformationCount} transformations (threshold: {MaxTransformations})",
                Recommendation = "Consider breaking this mapping into smaller, more manageable pieces using mapplets or separate mappings",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath,
                Details = new Dictionary<string, object>
                {
                    { "TransformationCount", transformationCount },
                    { "Threshold", MaxTransformations }
                }
            };
        }
    }
}
