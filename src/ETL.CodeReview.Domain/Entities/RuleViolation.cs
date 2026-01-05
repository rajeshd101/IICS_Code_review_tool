using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a single rule violation found during code review
/// </summary>
public class RuleViolation : BaseEntity
{
    public int ReviewRunId { get; set; }
    
    // Object reference
    public string ObjectType { get; set; } = string.Empty; // "Mapping", "MappingTask", "Taskflow", "Transformation"
    public int? MappingId { get; set; }
    public int? MappingTaskId { get; set; }
    public int? TaskflowId { get; set; }
    public int? TransformationId { get; set; }
    public string ObjectName { get; set; } = string.Empty;
    public string? FolderPath { get; set; }
    
    // Rule details
    public required string RuleId { get; set; }
    public required string RuleName { get; set; }
    public string? RuleCategory { get; set; }
    public Severity Severity { get; set; }
    
    // Violation details
    public required string Message { get; set; }
    public string? Recommendation { get; set; }
    public string? DetailsJson { get; set; }
    
    // Navigation properties
    public ReviewRun ReviewRun { get; set; } = null!;
    public Mapping? Mapping { get; set; }
    public MappingTask? MappingTask { get; set; }
    public Taskflow? Taskflow { get; set; }
    public Transformation? Transformation { get; set; }
}
