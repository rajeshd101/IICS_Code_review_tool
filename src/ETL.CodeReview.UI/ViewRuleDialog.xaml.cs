using ETL.CodeReview.RulesEngine;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class ViewRuleDialog : Window
{
    public ViewRuleDialog(IRule rule)
    {
        InitializeComponent();
        LoadRuleDetails(rule);
    }

    private void LoadRuleDetails(IRule rule)
    {
        // Basic rule information
        RuleIdText.Text = rule.RuleId;
        RuleNameText.Text = rule.RuleName;
        CategoryText.Text = rule.Category;
        DescriptionText.Text = string.IsNullOrEmpty(rule.Description) ? "No description provided" : rule.Description;
        EnabledText.Text = rule.IsEnabled ? "Yes" : "No";

        // For custom rules, show additional details
        if (rule is CustomRule customRule)
        {
            CustomRulePanel.Visibility = Visibility.Visible;
            
            CheckTypeText.Text = customRule.CheckType;
            SeverityText.Text = customRule.CustomSeverity.ToString();
            ConditionText.Text = customRule.ConditionExpression;
            MessageText.Text = customRule.ViolationMessage;
            RecommendationText.Text = string.IsNullOrEmpty(customRule.RecommendationText) 
                ? "No recommendation provided" 
                : customRule.RecommendationText;
        }
        else
        {
            CustomRulePanel.Visibility = Visibility.Collapsed;
            BuiltInRuleNote.Visibility = Visibility.Visible;
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
