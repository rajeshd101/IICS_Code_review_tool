using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Canonical representation of a mapping (IICS mapping or PowerCenter mapping)
/// </summary>
public class Mapping : BaseEntity
{
    public int ProjectId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? FolderPath { get; set; }
    public PlatformType Platform { get; set; }
    
    // Original metadata as JSON for reference
    public string? OriginalMetadataJson { get; set; }
    
    // Navigation properties
    public Project Project { get; set; } = null!;
    public ICollection<Transformation> Transformations { get; set; } = new List<Transformation>();
    public ICollection<Connection> Connections { get; set; } = new List<Connection>();
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}
