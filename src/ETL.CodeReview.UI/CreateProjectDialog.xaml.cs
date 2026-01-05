using ETL.CodeReview.Domain.Enums;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class CreateProjectDialog : Window
{
    public string ProjectName { get; private set; } = string.Empty;
    public string ProjectDescription { get; private set; } = string.Empty;
    public PlatformType SelectedPlatform { get; private set; }

    public CreateProjectDialog()
    {
        InitializeComponent();
        PlatformComboBox.ItemsSource = Enum.GetValues(typeof(PlatformType));
        PlatformComboBox.SelectedIndex = 0;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Please enter a project name", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ProjectName = NameTextBox.Text.Trim();
        ProjectDescription = DescriptionTextBox.Text.Trim();
        SelectedPlatform = (PlatformType)PlatformComboBox.SelectedItem;

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
