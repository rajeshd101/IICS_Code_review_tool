using ETL.CodeReview.RulesEngine;
using System.Windows;
using System.Windows.Controls;

namespace ETL.CodeReview.UI;

public partial class RuleConfigurationWindow : Window
{
    private readonly RuleExecutor _ruleExecutor;

    public RuleConfigurationWindow(RuleExecutor ruleExecutor)
    {
        InitializeComponent();
        _ruleExecutor = ruleExecutor;
        LoadRules();
    }

    private void LoadRules()
    {
        var rules = _ruleExecutor.GetAllRules().Select(r => new RuleViewModel
        {
            RuleId = r.RuleId,
            RuleName = r.RuleName,
            Category = r.Category,
            Description = r.Description,
            IsEnabled = r.IsEnabled,
            Rule = r
        }).ToList();

        RulesDataGrid.ItemsSource = rules;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Save rule configurations
        var rules = RulesDataGrid.ItemsSource as List<RuleViewModel>;
        if (rules != null)
        {
            foreach (var ruleViewModel in rules)
            {
                ruleViewModel.Rule.IsEnabled = ruleViewModel.IsEnabled;
            }
        }

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void EnableAllButton_Click(object sender, RoutedEventArgs e)
    {
        var rules = RulesDataGrid.ItemsSource as List<RuleViewModel>;
        if (rules != null)
        {
            foreach (var rule in rules)
            {
                rule.IsEnabled = true;
            }
            RulesDataGrid.Items.Refresh();
        }
    }

    private void DisableAllButton_Click(object sender, RoutedEventArgs e)
    {
        var rules = RulesDataGrid.ItemsSource as List<RuleViewModel>;
        if (rules != null)
        {
            foreach (var rule in rules)
            {
                rule.IsEnabled = false;
            }
            RulesDataGrid.Items.Refresh();
        }
    }

    private void AddCustomRuleButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddCustomRuleDialog();
        if (dialog.ShowDialog() == true && dialog.NewRule != null)
        {
            // Add the new custom rule to the executor
            _ruleExecutor.AddRule(dialog.NewRule);
            
            // Reload the rules grid
            LoadRules();
            
            MessageBox.Show($"Custom rule '{dialog.NewRule.RuleName}' added successfully!", 
                          "Rule Added", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }
    }

    private void ViewRuleButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is RuleViewModel ruleViewModel)
        {
            var dialog = new ViewRuleDialog(ruleViewModel.Rule);
            dialog.ShowDialog();
        }
    }
}

public class RuleViewModel
{
    public required string RuleId { get; set; }
    public required string RuleName { get; set; }
    public required string Category { get; set; }
    public required string Description { get; set; }
    public bool IsEnabled { get; set; }
    public required IRule Rule { get; set; }
}
