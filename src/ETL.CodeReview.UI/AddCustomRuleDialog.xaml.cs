using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.RulesEngine;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class AddCustomRuleDialog : Window
{
    public CustomRule? NewRule { get; private set; }

    public AddCustomRuleDialog()
    {
        InitializeComponent();
        
        // Populate dropdowns
        CheckTypeComboBox.ItemsSource = new[] { "Mapping", "MappingTask", "Transformation" };
        CheckTypeComboBox.SelectedIndex = 0;
        
        SeverityComboBox.ItemsSource = Enum.GetValues(typeof(Severity));
        SeverityComboBox.SelectedItem = Severity.Warning;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Validate inputs
        if (string.IsNullOrWhiteSpace(RuleIdTextBox.Text))
        {
            MessageBox.Show("Please enter a Rule ID", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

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

        // Create the custom rule
        NewRule = new CustomRule(
            RuleIdTextBox.Text.Trim(),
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
            IsEnabled = true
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
