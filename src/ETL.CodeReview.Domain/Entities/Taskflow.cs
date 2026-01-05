using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a taskflow (IICS) or workflow (PowerCenter)
/// </summary>
public class Taskflow : BaseEntity
{
    public int ProjectId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? FolderPath { get; set; }
    public PlatformType Platform { get; set; }
    
    // Workflow structure stored as JSON
    public string? TasksJson { get; set; }
    public string? DependenciesJson { get; set; }
    
    // Schedule info
    public bool IsScheduled { get; set; }
    public string? ScheduleJson { get; set; }
    
    // Original metadata as JSON
    public string? OriginalMetadataJson { get; set; }
    
    // Navigation properties
    public Project Project { get; set; } = null!;
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}
