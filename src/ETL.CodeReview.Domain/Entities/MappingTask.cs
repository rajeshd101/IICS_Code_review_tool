using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a mapping task (IICS) or session (PowerCenter)
/// </summary>
public class MappingTask : BaseEntity
{
    public int ProjectId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? FolderPath { get; set; }
    public PlatformType Platform { get; set; }
    
    // Associated mapping reference
    public string? MappingName { get; set; }
    
    // Runtime configuration
    public string? ErrorLogPath { get; set; }
    public int? ErrorThreshold { get; set; }
    public bool StopOnError { get; set; }
    public string? PreSql { get; set; }
    public string? PostSql { get; set; }
    
    // Original metadata as JSON
    public string? OriginalMetadataJson { get; set; }
    
    // Navigation properties
    public Project Project { get; set; } = null!;
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}
