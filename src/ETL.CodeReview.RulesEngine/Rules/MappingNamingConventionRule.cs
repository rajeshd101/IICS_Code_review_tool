using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using System.Text.RegularExpressions;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks that mapping names follow naming conventions
/// </summary>
public class MappingNamingConventionRule : RuleBase
{
    public override string RuleId => "NAMING-001";
    public override string RuleName => "Mapping Naming Convention";
    public override string Category => "Naming";
    public override string Description => "Mapping names should follow standard naming conventions (alphanumeric, underscores, no spaces, proper prefix/suffix)";

    // Configurable properties
    public string? RequiredPrefix { get; set; }
    public string? RequiredSuffix { get; set; }
    public bool AllowSpaces { get; set; } = false;
    public int MinLength { get; set; } = 3;
    public int MaxLength { get; set; } = 100;

    public override IEnumerable<RuleResult> CheckMapping(Mapping mapping)
    {
        var violations = new List<RuleResult>();

        // Check for spaces
        if (!AllowSpaces && mapping.Name.Contains(' '))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping name contains spaces: '{mapping.Name}'",
                Recommendation = "Use underscores or camelCase instead of spaces",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            });
        }

        // Check length
        if (mapping.Name.Length < MinLength)
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping name is too short: '{mapping.Name}' ({mapping.Name.Length} characters, minimum {MinLength})",
                Recommendation = $"Use a more descriptive name with at least {MinLength} characters",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            });
        }

        if (mapping.Name.Length > MaxLength)
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping name is too long: '{mapping.Name}' ({mapping.Name.Length} characters, maximum {MaxLength})",
                Recommendation = $"Shorten the name to {MaxLength} characters or less",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            });
        }

        // Check prefix
        if (!string.IsNullOrEmpty(RequiredPrefix) && !mapping.Name.StartsWith(RequiredPrefix, StringComparison.OrdinalIgnoreCase))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping name does not start with required prefix '{RequiredPrefix}': '{mapping.Name}'",
                Recommendation = $"Rename to start with '{RequiredPrefix}'",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            });
        }

        // Check suffix
        if (!string.IsNullOrEmpty(RequiredSuffix) && !mapping.Name.EndsWith(RequiredSuffix, StringComparison.OrdinalIgnoreCase))
        {
            violations.Add(new RuleResult
            {
                RuleId = RuleId,
                RuleName = RuleName,
                RuleCategory = Category,
                Severity = Severity.Warning,
                Message = $"Mapping name does not end with required suffix '{RequiredSuffix}': '{mapping.Name}'",
                Recommendation = $"Rename to end with '{RequiredSuffix}'",
                ObjectType = "Mapping",
                MappingId = mapping.Id,
                ObjectName = mapping.Name,
                FolderPath = mapping.FolderPath
            });
        }

        return violations;
    }
}
