using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a transformation within a mapping
/// </summary>
public class Transformation : BaseEntity
{
    public int MappingId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public TransformationType Type { get; set; }
    
    // Transformation-specific properties stored as JSON
    public string? PropertiesJson { get; set; }
    public string? ExpressionsJson { get; set; }
    public string? PortsJson { get; set; }
    
    // Flags for quick analysis
    public bool IsConnected { get; set; } = true;
    public int PortCount { get; set; }
    public int ExpressionCount { get; set; }
    
    // Navigation properties
    public Mapping Mapping { get; set; } = null!;
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}
