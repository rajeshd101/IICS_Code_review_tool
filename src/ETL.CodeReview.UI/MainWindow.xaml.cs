using ETL.CodeReview.DataAccess;
using ETL.CodeReview.Domain.Entities;
using ETL.CodeReview.Domain.Enums;
using ETL.CodeReview.RulesEngine;
using ETL.CodeReview.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace ETL.CodeReview.UI;

public partial class MainWindow : Window
{
    private readonly CodeReviewDbContext _context;
    private readonly MetadataIngestionService _ingestionService;
    private readonly ReviewService _reviewService;
    private readonly ExportService _exportService;
    private readonly RuleExecutor _ruleExecutor;
    private int? _selectedProjectId;
    private int? _lastReviewRunId;

    public MainWindow()
    {
        InitializeComponent();

        _context = App.ServiceProvider.GetRequiredService<CodeReviewDbContext>();
        _ingestionService = App.ServiceProvider.GetRequiredService<MetadataIngestionService>();
        _reviewService = App.ServiceProvider.GetRequiredService<ReviewService>();
        _exportService = App.ServiceProvider.GetRequiredService<ExportService>();
        _ruleExecutor = App.ServiceProvider.GetRequiredService<RuleExecutor>();

        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadProjectsAsync();
    }

    private async Task LoadProjectsAsync()
    {
        var projects = await _context.Projects.ToListAsync();
        ProjectsDataGrid.ItemsSource = projects;
        StatusText.Text = $"{projects.Count} project(s) loaded";
    }

    private async void CreateProjectButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CreateProjectDialog();
        if (dialog.ShowDialog() == true)
        {
            var project = new Project
            {
                Name = dialog.ProjectName,
                Description = dialog.ProjectDescription,
                Platform = dialog.SelectedPlatform
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            await LoadProjectsAsync();
            StatusText.Text = $"Project '{project.Name}' created successfully";
        }
    }

    private async void ImportZipButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_selectedProjectId.HasValue)
        {
            MessageBox.Show("Please select a project first", "No Project Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var dialog = new OpenFileDialog
        {
            Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
            Title = "Select IICS Export ZIP"
        };

        if (dialog.ShowDialog() == true)
        {
            StatusText.Text = "Importing ZIP file...";
            ImportZipButton.IsEnabled = false;

            try
            {
                var progress = new Progress<string>(msg =>
                {
                    StatusText.Text = msg;
                });

                var result = await _ingestionService.IngestIICSZipAsync(_selectedProjectId.Value, dialog.FileName, progress);

                if (result.IsSuccess)
                {
                    StatusText.Text = $"Import completed: {result.MappingsParsed} mappings, {result.MappingTasksParsed} tasks";
                    RunReviewButton.IsEnabled = true;
                }
                else
                {
                    var errors = string.Join("\n", result.Errors);
                    MessageBox.Show($"Import failed:\n{errors}", "Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText.Text = "Import failed";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Import error";
            }
            finally
            {
                ImportZipButton.IsEnabled = true;
            }
        }
    }

    private void ProjectsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProjectsDataGrid.SelectedItem is Project project)
        {
            _selectedProjectId = project.Id;
            ImportZipButton.IsEnabled = true;
            
            // Check if project has metadata
            var hasMetadata = _context.Mappings.Any(m => m.ProjectId == project.Id);
            RunReviewButton.IsEnabled = hasMetadata;
        }
        else
        {
            _selectedProjectId = null;
            ImportZipButton.IsEnabled = false;
            RunReviewButton.IsEnabled = false;
        }
    }

    private async void RunReviewButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_selectedProjectId.HasValue)
        {
            MessageBox.Show("Please select a project first", "No Project Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ReviewLogTextBox.Clear();
        ReviewProgressBar.Visibility = Visibility.Visible;
        RunReviewButton.IsEnabled = false;

        try
        {
            var progress = new Progress<string>(msg =>
            {
                ReviewLogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
                ReviewLogTextBox.ScrollToEnd();
            });

            var result = await _reviewService.ExecuteReviewAsync(_selectedProjectId.Value, progress);

            if (result.IsSuccess)
            {
                _lastReviewRunId = result.ReviewRunId;
                ReviewLogTextBox.AppendText($"\n=== REVIEW COMPLETED ===\n");
                ReviewLogTextBox.AppendText($"Total Violations: {result.TotalViolations}\n");
                ReviewLogTextBox.AppendText($"Errors: {result.ErrorCount}\n");
                ReviewLogTextBox.AppendText($"Warnings: {result.WarningCount}\n");
                ReviewLogTextBox.AppendText($"Info: {result.InfoCount}\n");

                // Update results tab
                await LoadViolationsAsync(result.ReviewRunId);
            }
            else
            {
                MessageBox.Show($"Review failed: {result.ErrorMessage}", "Review Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Review error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            ReviewProgressBar.Visibility = Visibility.Collapsed;
            RunReviewButton.IsEnabled = true;
        }
    }

    private async Task LoadViolationsAsync(int reviewRunId)
    {
        var violations = await _context.RuleViolations
            .Where(v => v.ReviewRunId == reviewRunId)
            .OrderBy(v => v.Severity)
            .ThenBy(v => v.ObjectName)
            .ToListAsync();

        ViolationsDataGrid.ItemsSource = violations;

        // Update summary cards
        TotalViolationsText.Text = violations.Count.ToString();
        ErrorsText.Text = violations.Count(v => v.Severity == Severity.Error).ToString();
        WarningsText.Text = violations.Count(v => v.Severity == Severity.Warning).ToString();
        InfoText.Text = violations.Count(v => v.Severity == Severity.Info).ToString();

        ExportExcelButton.IsEnabled = violations.Any();
        ExportCsvButton.IsEnabled = violations.Any();
    }

    private async void ExportExcelButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_lastReviewRunId.HasValue)
        {
            MessageBox.Show("No review results to export", "No Results", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "Excel files (*.xlsx)|*.xlsx",
            FileName = $"CodeReview_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await _exportService.ExportToExcelAsync(_lastReviewRunId.Value, dialog.FileName);
                MessageBox.Show($"Results exported to:\n{dialog.FileName}", "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void ExportCsvButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_lastReviewRunId.HasValue)
        {
            MessageBox.Show("No review results to export", "No Results", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = $"CodeReview_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await _exportService.ExportToCsvAsync(_lastReviewRunId.Value, dialog.FileName);
                MessageBox.Show($"Results exported to:\n{dialog.FileName}", "Export Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ConfigureRulesButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new RuleConfigurationWindow(_ruleExecutor);
        dialog.ShowDialog();
    }

    private void AboutButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AboutDialog();
        dialog.ShowDialog();
    }
}