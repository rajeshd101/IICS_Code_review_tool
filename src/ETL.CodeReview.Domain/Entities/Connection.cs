namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a connection to a data source or target
/// </summary>
public class Connection : BaseEntity
{
    public int MappingId { get; set; }
    public required string Name { get; set; }
    public string? Type { get; set; }
    public string? PropertiesJson { get; set; }
    
    // Navigation properties
    public Mapping Mapping { get; set; } = null!;
}
