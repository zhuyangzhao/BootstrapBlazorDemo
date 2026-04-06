using BootstrapBlazorDemo.Server.Models;
using Longbow;
using Longbow.Tasks;

namespace BootstrapBlazorDemo.Server.Services;

public class LogCleanupService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<LogCleanupService> _logger;
    private CancellationTokenSource? _cts;

    public LogCleanupService(IServiceScopeFactory scopeFactory, ILogger<LogCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        TaskServicesManager.GetOrAdd("LogCleanup", async (serviceProvider, token) =>
        {
            await CleanupLogsAsync();
        }, TriggerBuilder.Build("0 2 * * *"));

        _logger.LogInformation("Log cleanup service started with cron: 0 2 * * *");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Log cleanup service stopped");
        return Task.CompletedTask;
    }

    private async Task CleanupLogsAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var fsql = scope.ServiceProvider.GetRequiredService<IFreeSql>();
            
            var config = await fsql.Select<SysConfig>()
                .Where(c => c.Name == "LogRetentionDays")
                .FirstAsync();
            
            var retentionDays = config != null ? int.Parse(config.Value) : 30;
            var cutoffDate = DateTime.Now.AddDays(-retentionDays);

            var deleted = await fsql.Delete<SysLog>()
                .Where(l => l.CreateTime < cutoffDate)
                .ExecuteAffrowsAsync();

            _logger.LogInformation("Cleaned up {Count} logs older than {Date}", deleted, cutoffDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during log cleanup");
        }
    }
}
