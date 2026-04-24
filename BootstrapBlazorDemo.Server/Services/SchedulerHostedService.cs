using BootstrapBlazorDemo.Server.Services.Tasks;
using Microsoft.Extensions.Hosting;

namespace BootstrapBlazorDemo.Server.Services;

public class SchedulerHostedService : IHostedService
{
    private readonly ISchedulerService _schedulerService;
    private readonly ILogger<SchedulerHostedService> _logger;
    
    public SchedulerHostedService(ISchedulerService schedulerService, ILogger<SchedulerHostedService> logger)
    {
        _schedulerService = schedulerService;
        _logger = logger;
    }
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("正在启动任务调度服务...");
        await _schedulerService.StartAsync(cancellationToken);
        _logger.LogInformation("任务调度服务已启动");
    }
    
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("正在停止任务调度服务...");
        await _schedulerService.StopAsync(cancellationToken);
        _logger.LogInformation("任务调度服务已停止");
    }
}