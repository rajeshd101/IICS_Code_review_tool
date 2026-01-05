using ETL.CodeReview.Domain.Entities;

namespace ETL.CodeReview.RulesEngine;

/// <summary>
/// Executes rules against ETL objects and collects violations
/// </summary>
public class RuleExecutor
{
    private readonly List<IRule> _rules = new();

    public RuleExecutor(IEnumerable<IRule> rules)
    {
        _rules.AddRange(rules);
    }

    public IEnumerable<RuleResult> ExecuteRules(Project project)
    {
        var results = new List<RuleResult>();

        foreach (var rule in _rules.Where(r => r.IsEnabled))
        {
            // Check mappings
            foreach (var mapping in project.Mappings)
            {
                results.AddRange(rule.CheckMapping(mapping));
                
                // Check transformations within mappings
                foreach (var transformation in mapping.Transformations)
                {
                    results.AddRange(rule.CheckTransformation(transformation));
                }
            }

            // Check mapping tasks
            foreach (var mappingTask in project.MappingTasks)
            {
                results.AddRange(rule.CheckMappingTask(mappingTask));
            }

            // Check taskflows
            foreach (var taskflow in project.Taskflows)
            {
                results.AddRange(rule.CheckTaskflow(taskflow));
            }
        }

        return results;
    }

    public void AddRule(IRule rule)
    {
        if (!_rules.Any(r => r.RuleId == rule.RuleId))
        {
            _rules.Add(rule);
        }
    }

    public void RemoveRule(string ruleId)
    {
        var rule = _rules.FirstOrDefault(r => r.RuleId == ruleId);
        if (rule != null)
        {
            _rules.Remove(rule);
        }
    }

    public IEnumerable<IRule> GetAllRules() => _rules;
    public IEnumerable<IRule> GetEnabledRules() => _rules.Where(r => r.IsEnabled);
}
