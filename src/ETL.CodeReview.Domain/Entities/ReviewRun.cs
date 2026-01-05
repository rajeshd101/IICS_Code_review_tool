namespace ETL.CodeReview.Domain.Entities;

/// <summary>
/// Represents a single execution of code review rules
/// </summary>
public class ReviewRun : BaseEntity
{
    public int ProjectId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    
    // Statistics
    public int TotalObjectsScanned { get; set; }
    public int TotalViolations { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }
    public int InfoCount { get; set; }
    
    // Rule configuration snapshot
    public string? RuleConfigJson { get; set; }
    
    // Navigation properties
    public Project Project { get; set; } = null!;
    public ICollection<RuleViolation> RuleViolations { get; set; } = new List<RuleViolation>();
}
