using PlantTracker.Model;
using PlantTracker.Services;

namespace PlantTracker.BackgroundServices;

public class DailyResetService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DailyResetService> _logger;
    private readonly TimeSpan _period = TimeSpan.FromHours(24);

    public DailyResetService(IServiceProvider serviceProvider, ILogger<DailyResetService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new PeriodicTimer(_period);

        while (await timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    // 1. Resolve your generic interface specifically for the Project class
                    var projectService = scope.ServiceProvider.GetRequiredService<IService<Project>>();

                    // 2. Fetch all your projects using your interface method
                    var projects = await projectService.GetAllAsync();

                    // 3. Loop through and change the fields
                    foreach (var project in projects)
                    {
                        project.EarnedToday = 0;
                        projectService.Update(project, project); // Marks it as modified
                    }

                    // 4. Save changes back to the MySQL database
                    await projectService.SaveChangesAsync();

                    _logger.LogInformation("Successfully reset daily earnings for all projects.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to run daily earnings reset.");
            }
        }
    }
}
