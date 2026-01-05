using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine;

/// <summary>
/// Result of a rule execution
/// </summary>
public class RuleResult
{
    public required string RuleId { get; set; }
    public required string RuleName { get; set; }
    public string? RuleCategory { get; set; }
    public Severity Severity { get; set; }
    public required string Message { get; set; }
    public string? Recommendation { get; set; }
    public Dictionary<string, object>? Details { get; set; }
    
    // Object reference
    public string ObjectType { get; set; } = string.Empty;
    public int? MappingId { get; set; }
    public int? MappingTaskId { get; set; }
    public int? TaskflowId { get; set; }
    public int? TransformationId { get; set; }
    public string ObjectName { get; set; } = string.Empty;
    public string? FolderPath { get; set; }
}
