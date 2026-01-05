namespace ETL.CodeReview.RulesEngine;

/// <summary>
/// Base class for rules providing common functionality
/// </summary>
public abstract class RuleBase : IRule
{
    public abstract string RuleId { get; }
    public abstract string RuleName { get; }
    public abstract string Category { get; }
    public abstract string Description { get; }
    public bool IsEnabled { get; set; } = true;

    public virtual IEnumerable<RuleResult> CheckMapping(Domain.Entities.Mapping mapping)
    {
        return Enumerable.Empty<RuleResult>();
    }

    public virtual IEnumerable<RuleResult> CheckMappingTask(Domain.Entities.MappingTask mappingTask)
    {
        return Enumerable.Empty<RuleResult>();
    }

    public virtual IEnumerable<RuleResult> CheckTaskflow(Domain.Entities.Taskflow taskflow)
    {
        return Enumerable.Empty<RuleResult>();
    }

    public virtual IEnumerable<RuleResult> CheckTransformation(Domain.Entities.Transformation transformation)
    {
        return Enumerable.Empty<RuleResult>();
    }
}
