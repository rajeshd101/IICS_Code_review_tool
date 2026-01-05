using ETL.CodeReview.DataAccess;
using ETL.CodeReview.Parsers.IICS;
using ETL.CodeReview.RulesEngine;
using ETL.CodeReview.RulesEngine.Rules;
using ETL.CodeReview.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;

namespace ETL.CodeReview.UI;

public partial class App : Application
{
    public static ServiceProvider ServiceProvider { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        // Initialize database
        using (var scope = ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<CodeReviewDbContext>();
            context.Database.EnsureCreated();
        }
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Database
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ETL_CodeReview",
            "codereview.db");
        
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        services.AddDbContext<CodeReviewDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // Parsers
        services.AddTransient<IICSZipExtractor>();
        services.AddTransient<IICSMappingParser>();
        services.AddTransient<IICSMappingTaskParser>();

        // Services
        services.AddTransient<MetadataIngestionService>();
        services.AddTransient<ReviewService>();
        services.AddTransient<ExportService>();

        // Rules Engine
        services.AddSingleton<RuleExecutor>(sp =>
        {
            var rules = new List<IRule>
            {
                // Naming rules
                new MappingNamingConventionRule(),
                new TaskNamingConventionRule(),
                
                // Documentation rules
                new MandatoryDescriptionRule(),
                
                // Error handling rules
                new ErrorHandlingConfigurationRule(),
                
                // Performance rules
                new UnconnectedPortsRule(),
                new FilterPushdownRule(),
                new LookupCachingRule(),
                new ExcessiveTransformationsRule(),
                
                // Design rules
                new DataTypeConsistencyRule(),
                new ParameterUsageRule()
            };
            return new RuleExecutor(rules);
        });

        // Windows
        services.AddTransient<MainWindow>();
    }
}
