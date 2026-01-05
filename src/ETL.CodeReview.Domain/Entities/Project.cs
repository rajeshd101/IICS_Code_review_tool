using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a review project containing metadata and analysis results
/// </summary>
public class Project : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public PlatformType Platform { get; set; }
    
    // Connection details (encrypted in storage)
    public string? ConnectionString { get; set; }
    public string? CredentialsJson { get; set; }
    
    // Metadata snapshot info
    public DateTime? LastMetadataSync { get; set; }
    public string? MetadataChecksum { get; set; }
    
    // Navigation properties
    public ICollection<Mapping> Mappings { get; set; } = new List<Mapping>();
    public ICollection<MappingTask> MappingTasks { get; set; } = new List<MappingTask>();
    public ICollection<Taskflow> Taskflows { get; set; } = new List<Taskflow>();
    public ICollection<ReviewRun> ReviewRuns { get; set; } = new List<ReviewRun>();
}
