using ETL.CodeReview.Domain.Entities;

namespace ETL.CodeReview.RulesEngine;

/// <summary>
/// Base interface for all code review rules
/// </summary>
public interface IRule
{
    /// <summary>
    /// Unique identifier for the rule
    /// </summary>
    string RuleId { get; }
    
    /// <summary>
    /// Human-readable name for the rule
    /// </summary>
    string RuleName { get; }
    
    /// <summary>
    /// Category of the rule (e.g., "Naming", "Performance", "Error Handling")
    /// </summary>
    string Category { get; }
    
    /// <summary>
    /// Description of what the rule checks
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Whether the rule is enabled
    /// </summary>
    bool IsEnabled { get; set; }
    
    /// <summary>
    /// Check a mapping against this rule
    /// </summary>
    IEnumerable<RuleResult> CheckMapping(Mapping mapping);
    
    /// <summary>
    /// Check a mapping task against this rule
    /// </summary>
    IEnumerable<RuleResult> CheckMappingTask(MappingTask mappingTask);
    
    /// <summary>
    /// Check a taskflow against this rule
    /// </summary>
    IEnumerable<RuleResult> CheckTaskflow(Taskflow taskflow);
    
    /// <summary>
    /// Check a transformation against this rule
    /// </summary>
    IEnumerable<RuleResult> CheckTransformation(Transformation transformation);
}
