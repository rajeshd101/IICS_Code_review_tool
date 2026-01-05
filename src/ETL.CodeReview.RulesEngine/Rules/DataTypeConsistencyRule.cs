using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;

namespace ETL.CodeReview.RulesEngine.Rules;

/// <summary>
/// Checks for datatype mismatches between connected ports
/// </summary>
public class DataTypeConsistencyRule : RuleBase
{
    public override string RuleId => "DESIGN-001";
    public override string RuleName => "Data Type Consistency";
    public override string Category => "Design";
    public override string Description => "Connected ports should have compatible data types to avoid implicit conversions and potential data loss";

    public override IEnumerable<RuleResult> CheckTransformation(Transformation transformation)
    {
        // This is a simplified check - in a real implementation, you would parse port connections
        // and compare datatypes between connected ports
        
        if (transformation.PortCount > 0 && !string.IsNullOrEmpty(transformation.PortsJson))
        {
            // Check for common datatype issues in port definitions
            if (transformation.PortsJson.Contains("VARCHAR", StringComparison.OrdinalIgnoreCase) &&
                transformation.PortsJson.Contains("NUMBER", StringComparison.OrdinalIgnoreCase))
            {
                yield return new RuleResult
                {
                    RuleId = RuleId,
                    RuleName = RuleName,
                    RuleCategory = Category,
                    Severity = Severity.Info,
                    Message = $"Transformation '{transformation.Name}' has mixed VARCHAR and NUMBER datatypes",
                    Recommendation = "Review port connections to ensure compatible datatypes and avoid implicit conversions",
                    ObjectType = "Transformation",
                    TransformationId = transformation.Id,
                    ObjectName = transformation.Name
                };
            }
        }
    }
}
