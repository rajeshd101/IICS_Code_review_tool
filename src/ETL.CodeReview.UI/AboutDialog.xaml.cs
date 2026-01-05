using System.Windows;

namespace ETL.CodeReview.UI;

public partial class AboutDialog : Window
{
    public AboutDialog()
    {
        InitializeComponent();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void EmailLink_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "mailto:drajesh@hotmail.com",
                UseShellExecute = true
            });
        }
        catch
        {
            MessageBox.Show("Could not open email client. Please email: drajesh@hotmail.com", 
                          "Email", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);
        }
    }
}
