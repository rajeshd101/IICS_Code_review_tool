using ETL.CodeReview.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETL.CodeReview.DataAccess;

/// <summary>
/// Entity Framework Core database context for ETL Code Review
/// </summary>
public class CodeReviewDbContext : DbContext
{
    public CodeReviewDbContext(DbContextOptions<CodeReviewDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Mapping> Mappings => Set<Mapping>();
    public DbSet<Transformation> Transformations => Set<Transformation>();
    public DbSet<MappingTask> MappingTasks => Set<MappingTask>();
    public DbSet<Taskflow> Taskflows => Set<Taskflow>();
    public DbSet<Connection> Connections => Set<Connection>();
    public DbSet<ReviewRun> ReviewRuns => Set<ReviewRun>();
    public DbSet<RuleViolation> RuleViolations => Set<RuleViolation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Project configuration
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasIndex(e => e.Name);
        });

        // Mapping configuration
        modelBuilder.Entity<Mapping>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.FolderPath).HasMaxLength(500);
            entity.HasIndex(e => new { e.ProjectId, e.Name });
            
            entity.HasOne(e => e.Project)
                .WithMany(p => p.Mappings)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Transformation configuration
        modelBuilder.Entity<Transformation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => new { e.MappingId, e.Name });
            
            entity.HasOne(e => e.Mapping)
                .WithMany(m => m.Transformations)
                .HasForeignKey(e => e.MappingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // MappingTask configuration
        modelBuilder.Entity<MappingTask>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasIndex(e => new { e.ProjectId, e.Name });
            
            entity.HasOne(e => e.Project)
                .WithMany(p => p.MappingTasks)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Taskflow configuration
        modelBuilder.Entity<Taskflow>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.HasIndex(e => new { e.ProjectId, e.Name });
            
            entity.HasOne(e => e.Project)
                .WithMany(p => p.Taskflows)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Connection configuration
        modelBuilder.Entity<Connection>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            
            entity.HasOne(e => e.Mapping)
                .WithMany(m => m.Connections)
                .HasForeignKey(e => e.MappingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ReviewRun configuration
        modelBuilder.Entity<ReviewRun>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ProjectId, e.StartedAt });
            
            entity.HasOne(e => e.Project)
                .WithMany(p => p.ReviewRuns)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // RuleViolation configuration
        modelBuilder.Entity<RuleViolation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RuleId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.RuleName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ObjectName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Message).IsRequired();
            entity.HasIndex(e => new { e.ReviewRunId, e.Severity });
            entity.HasIndex(e => e.RuleId);
            
            entity.HasOne(e => e.ReviewRun)
                .WithMany(r => r.RuleViolations)
                .HasForeignKey(e => e.ReviewRunId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Mapping)
                .WithMany(m => m.RuleViolations)
                .HasForeignKey(e => e.MappingId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(e => e.MappingTask)
                .WithMany(mt => mt.RuleViolations)
                .HasForeignKey(e => e.MappingTaskId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(e => e.Taskflow)
                .WithMany(t => t.RuleViolations)
                .HasForeignKey(e => e.TaskflowId)
                .OnDelete(DeleteBehavior.NoAction);
                
            entity.HasOne(e => e.Transformation)
                .WithMany(t => t.RuleViolations)
                .HasForeignKey(e => e.TransformationId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
