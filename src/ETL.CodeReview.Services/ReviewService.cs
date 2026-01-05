using ETL.CodeReview.DataAccess;
using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.RulesEngine;
using Microsoft.EntityFrameworkCore;

namespace ETL.CodeReview.Services;

/// <summary>
/// Service for executing code reviews
/// </summary>
public class ReviewService
{
    private readonly CodeReviewDbContext _context;
    private readonly RuleExecutor _ruleExecutor;

    public ReviewService(CodeReviewDbContext context, RuleExecutor ruleExecutor)
    {
        _context = context;
        _ruleExecutor = ruleExecutor;
    }

    public async Task<ReviewRunResult> ExecuteReviewAsync(int projectId, IProgress<string>? progress = null)
    {
        var result = new ReviewRunResult();

        try
        {
            progress?.Report("Loading project data...");
            
            // Load project with all related data
            var project = await _context.Projects
                .Include(p => p.Mappings)
                    .ThenInclude(m => m.Transformations)
                .Include(p => p.MappingTasks)
                .Include(p => p.Taskflows)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
            {
                result.IsSuccess = false;
                result.ErrorMessage = $"Project with ID {projectId} not found";
                return result;
            }

            // Create review run
            var reviewRun = new ReviewRun
            {
                ProjectId = projectId,
                StartedAt = DateTime.UtcNow
            };
            _context.ReviewRuns.Add(reviewRun);
            await _context.SaveChangesAsync();

            progress?.Report($"Executing rules against {project.Mappings.Count} mappings...");

            // Execute rules
            var violations = _ruleExecutor.ExecuteRules(project).ToList();

            progress?.Report($"Found {violations.Count} violations. Saving results...");

            // Save violations
            foreach (var violation in violations)
            {
                var ruleViolation = new RuleViolation
                {
                    ReviewRunId = reviewRun.Id,
                    ObjectType = violation.ObjectType,
                    MappingId = violation.MappingId,
                    MappingTaskId = violation.MappingTaskId,
                    TaskflowId = violation.TaskflowId,
                    TransformationId = violation.TransformationId,
                    ObjectName = violation.ObjectName,
                    FolderPath = violation.FolderPath,
                    RuleId = violation.RuleId,
                    RuleName = violation.RuleName,
                    RuleCategory = violation.RuleCategory,
                    Severity = violation.Severity,
                    Message = violation.Message,
                    Recommendation = violation.Recommendation
                };
                _context.RuleViolations.Add(ruleViolation);
            }

            // Update review run statistics
            reviewRun.CompletedAt = DateTime.UtcNow;
            reviewRun.IsSuccess = true;
            reviewRun.TotalObjectsScanned = project.Mappings.Count + project.MappingTasks.Count + project.Taskflows.Count;
            reviewRun.TotalViolations = violations.Count;
            reviewRun.ErrorCount = violations.Count(v => v.Severity == Severity.Error);
            reviewRun.WarningCount = violations.Count(v => v.Severity == Severity.Warning);
            reviewRun.InfoCount = violations.Count(v => v.Severity == Severity.Info);

            await _context.SaveChangesAsync();

            result.IsSuccess = true;
            result.ReviewRunId = reviewRun.Id;
            result.TotalViolations = reviewRun.TotalViolations;
            result.ErrorCount = reviewRun.ErrorCount;
            result.WarningCount = reviewRun.WarningCount;
            result.InfoCount = reviewRun.InfoCount;

            progress?.Report("Review completed successfully");
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.ErrorMessage = $"Review failed: {ex.Message}";
        }

        return result;
    }
}

public class ReviewRunResult
{
    public bool IsSuccess { get; set; }
    public int ReviewRunId { get; set; }
    public int TotalViolations { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }
    public int InfoCount { get; set; }
    public string? ErrorMessage { get; set; }
}
