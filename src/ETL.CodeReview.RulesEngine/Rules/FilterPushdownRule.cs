using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.Text.Json;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Detects filters placed after expensive operations that should be pushed earlier
/// </summary>
public class FilterPushdownRule : RuleBase
{
    public override string RuleId => "PERF-002";
    public override string RuleName => "Filter Pushdown Optimization";
    public override string Category => "Performance";
    public override string Description => "Filters should be placed as early as possible in the pipeline, before expensive operations like lookups and joins";

    public override IEnumerable<RuleResult> CheckMapping(Mapping mapping)
    {
        var violations = new List<RuleResult>();
        var transformations = mapping.Transformations.OrderBy(t => t.Id).ToList();

        for (int i = 0; i < transformations.Count; i++)
        {
            var current = transformations[i];
            
            // Check if this is a filter
            if (current.Type == TransformationType.Filter)
            {
                // Look for expensive operations before this filter
                var previousExpensiveOps = transformations
                    .Take(i)
                    .Where(t => t.Type == TransformationType.Lookup || 
                               t.Type == TransformationType.Joiner ||
                               t.Type == TransformationType.Aggregator)
                    .ToList();

                if (previousExpensiveOps.Any())
                {
                    violations.Add(new RuleResult
                    {
                        RuleId = RuleId,
                        RuleName = RuleName,
                        RuleCategory = Category,
                        Severity = Severity.Warning,
                        Message = $"Filter '{current.Name}' is placed after expensive operations: {string.Join(", ", previousExpensiveOps.Select(t => $"{t.Type} '{t.Name}'"))}",
                        Recommendation = "Consider moving the filter earlier in the pipeline to reduce the number of rows processed by expensive transformations",
                        ObjectType = "Transformation",
                        TransformationId = current.Id,
                        ObjectName = current.Name,
                        MappingId = mapping.Id,
                        FolderPath = mapping.FolderPath
                    });
                }
            }
        }

        return violations;
    }
}
