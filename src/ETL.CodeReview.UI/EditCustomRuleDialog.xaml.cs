using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.RulesEngine;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class EditCustomRuleDialog : Window
{
    private readonly CustomRule _originalRule;
    public CustomRule? UpdatedRule { get; private set; }

    public EditCustomRuleDialog(CustomRule rule)
    {
        InitializeComponent();
        _originalRule = rule;
        
        // Populate dropdowns
        CheckTypeComboBox.ItemsSource = new[] { "Mapping", "MappingTask", "Transformation" };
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
        
        CheckTypeComboBox.SelectedItem = _originalRule.CheckType;
        SeverityComboBox.SelectedItem = _originalRule.CustomSeverity;
        
        ConditionTextBox.Text = _originalRule.ConditionExpression;
        MessageTextBox.Text = _originalRule.ViolationMessage;
        RecommendationTextBox.Text = _originalRule.RecommendationText;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Validate inputs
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

        // Create updated rule with same ID
        UpdatedRule = new CustomRule(
            _originalRule.RuleId, // Keep same ID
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
            IsEnabled = _originalRule.IsEnabled // Preserve enabled state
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
