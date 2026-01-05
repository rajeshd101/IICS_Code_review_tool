using ClosedXML.Excel;
using ETL.CodeReview.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace ETL.CodeReview.Services;

/// <summary>
/// Service for exporting review results
/// </summary>
public class ExportService
{
    private readonly CodeReviewDbContext _context;

    public ExportService(CodeReviewDbContext context)
    {
        _context = context;
    }

    public async Task ExportToExcelAsync(int reviewRunId, string outputPath)
    {
        var violations = await _context.RuleViolations
            .Where(v => v.ReviewRunId == reviewRunId)
            .OrderBy(v => v.Severity)
            .ThenBy(v => v.ObjectName)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Violations");

        // Headers
        worksheet.Cell(1, 1).Value = "Severity";
        worksheet.Cell(1, 2).Value = "Object Type";
        worksheet.Cell(1, 3).Value = "Object Name";
        worksheet.Cell(1, 4).Value = "Folder Path";
        worksheet.Cell(1, 5).Value = "Rule ID";
        worksheet.Cell(1, 6).Value = "Rule Name";
        worksheet.Cell(1, 7).Value = "Category";
        worksheet.Cell(1, 8).Value = "Message";
        worksheet.Cell(1, 9).Value = "Recommendation";

        // Style headers
        var headerRange = worksheet.Range(1, 1, 1, 9);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        // Data
        int row = 2;
        foreach (var violation in violations)
        {
            worksheet.Cell(row, 1).Value = violation.Severity.ToString();
            worksheet.Cell(row, 2).Value = violation.ObjectType;
            worksheet.Cell(row, 3).Value = violation.ObjectName;
            worksheet.Cell(row, 4).Value = violation.FolderPath ?? "";
            worksheet.Cell(row, 5).Value = violation.RuleId;
            worksheet.Cell(row, 6).Value = violation.RuleName;
            worksheet.Cell(row, 7).Value = violation.RuleCategory ?? "";
            worksheet.Cell(row, 8).Value = violation.Message;
            worksheet.Cell(row, 9).Value = violation.Recommendation ?? "";

            // Color code by severity
            var severityCell = worksheet.Cell(row, 1);
            severityCell.Style.Font.Bold = true;
            severityCell.Style.Font.FontColor = violation.Severity switch
            {
                Domain.Enums.Severity.Error => XLColor.Red,
                Domain.Enums.Severity.Warning => XLColor.Orange,
                _ => XLColor.Blue
            };

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        workbook.SaveAs(outputPath);
    }

    public async Task ExportToCsvAsync(int reviewRunId, string outputPath)
    {
        var violations = await _context.RuleViolations
            .Where(v => v.ReviewRunId == reviewRunId)
            .OrderBy(v => v.Severity)
            .ThenBy(v => v.ObjectName)
            .ToListAsync();

        using var writer = new StreamWriter(outputPath);

        // Headers
        await writer.WriteLineAsync("Severity,Object Type,Object Name,Folder Path,Rule ID,Rule Name,Category,Message,Recommendation");

        // Data
        foreach (var violation in violations)
        {
            var line = $"\"{violation.Severity}\"," +
                      $"\"{violation.ObjectType}\"," +
                      $"\"{violation.ObjectName}\"," +
                      $"\"{violation.FolderPath ?? ""}\"," +
                      $"\"{violation.RuleId}\"," +
                      $"\"{violation.RuleName}\"," +
                      $"\"{violation.RuleCategory ?? ""}\"," +
                      $"\"{violation.Message.Replace("\"", "\"\"")}\"," +
                      $"\"{violation.Recommendation?.Replace("\"", "\"\"") ?? ""}\"";

            await writer.WriteLineAsync(line);
        }
    }
}
