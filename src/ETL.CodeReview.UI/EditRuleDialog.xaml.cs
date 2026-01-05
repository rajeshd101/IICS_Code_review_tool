using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.RulesEngine;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class EditRuleDialog : Window
{
    private readonly IRule _originalRule;
    public IRule? UpdatedRule { get; private set; }

    public EditRuleDialog(IRule rule)
    {
        InitializeComponent();
        _originalRule = rule;
        
        // Populate dropdowns
        SeverityComboBox.ItemsSource = Enum.GetValues(typeof(Severity));
        
        // Load existing rule values
        LoadRuleValues();
    }

    private void LoadRuleValues()
    {
        RuleIdTextBox.Text = _originalRule.RuleId;
        RuleIdTextBox.IsEnabled = false; // Can't change Rule ID
        
        RuleNameTextBox.Text = _originalRule.RuleName;
        CategoryTextBox.Text = _originalRule.Category;
        DescriptionTextBox.Text = _originalRule.Description;
        
        // For custom rules, load additional properties
        if (_originalRule is CustomRule customRule)
        {
            CheckTypePanel.Visibility = Visibility.Visible;
            ConditionPanel.Visibility = Visibility.Visible;
            MessagePanel.Visibility = Visibility.Visible;
            RecommendationPanel.Visibility = Visibility.Visible;
            
            CheckTypeComboBox.ItemsSource = new[] { "Mapping", "MappingTask", "Transformation" };
            CheckTypeComboBox.SelectedItem = customRule.CheckType;
            SeverityComboBox.SelectedItem = customRule.CustomSeverity;
            
            ConditionTextBox.Text = customRule.ConditionExpression;
            MessageTextBox.Text = customRule.ViolationMessage;
            RecommendationTextBox.Text = customRule.RecommendationText;
        }
        else
        {
            // For built-in rules, hide custom-specific fields
            CheckTypePanel.Visibility = Visibility.Collapsed;
            ConditionPanel.Visibility = Visibility.Collapsed;
            MessagePanel.Visibility = Visibility.Collapsed;
            RecommendationPanel.Visibility = Visibility.Collapsed;
            
            InfoTextBlock.Visibility = Visibility.Visible;
            InfoTextBlock.Text = "Note: You can only enable/disable built-in rules. To customize behavior, create a custom rule instead.";
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // For built-in rules, only allow enabling/disabling
        if (_originalRule is not CustomRule)
        {
            MessageBox.Show("Built-in rules cannot be modified. You can only enable or disable them.\n\nTo create a custom version, use 'Add Custom Rule' instead.", 
                          "Cannot Edit Built-in Rule", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
            DialogResult = false;
            Close();
            return;
        }

        // Validate inputs for custom rules
        if (string.IsNullOrWhiteSpace(RuleNameTextBox.Text))
        {
            MessageBox.Show("Please enter a Rule Name", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(CategoryTextBox.Text))
        {
            MessageBox.Show("Please enter a Category", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(ConditionTextBox.Text))
        {
            MessageBox.Show("Please enter a Condition", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(MessageTextBox.Text))
        {
            MessageBox.Show("Please enter a Violation Message", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Create updated custom rule
        var customRule = _originalRule as CustomRule;
        UpdatedRule = new CustomRule(
            _originalRule.RuleId,
            RuleNameTextBox.Text.Trim(),
            CategoryTextBox.Text.Trim(),
            DescriptionTextBox.Text.Trim()
        )
        {
            CheckType = CheckTypeComboBox.SelectedItem?.ToString() ?? "Mapping",
            ConditionExpression = ConditionTextBox.Text.Trim(),
            ViolationMessage = MessageTextBox.Text.Trim(),
            RecommendationText = RecommendationTextBox.Text.Trim(),
            CustomSeverity = (Severity)(SeverityComboBox.SelectedItem ?? Severity.Warning),
            IsEnabled = _originalRule.IsEnabled
        };

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void HelpButton_Click(object sender, RoutedEventArgs e)
    {
        var helpMessage = @"Custom Rule Condition Examples:

For Mappings/Tasks/Transformations:
• name.contains(""temp"") - Name contains 'temp'
• name.startswith(""test_"") - Name starts with 'test_'
• name.length > 50 - Name longer than 50 characters
• description.isempty - No description provided

Examples:
Rule: Check for temporary mappings
Condition: name.contains(""temp"")
Message: Mapping name contains 'temp' - may be temporary code

Rule: Check long names
Condition: name.length > 50
Message: Name exceeds 50 characters

Note: Use double quotes for text values.";

        MessageBox.Show(helpMessage, "Condition Help", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
