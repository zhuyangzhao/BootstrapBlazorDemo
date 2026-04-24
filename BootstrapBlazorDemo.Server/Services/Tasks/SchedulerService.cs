using BootstrapBlazorDemo.Server.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Cronos;

using SchedulerStatus = BootstrapBlazorDemo.Server.Models.SchedulerStatus;
using TriggerResult = BootstrapBlazorDemo.Server.Models.TriggerResult;
using SysTask = BootstrapBlazorDemo.Server.Models.SysTask;
using SysTaskLog = BootstrapBlazorDemo.Server.Models.SysTaskLog;
using ISysTaskRepository = BootstrapBlazorDemo.Server.Services.ISysTaskRepository;
using ISysTaskLogRepository = BootstrapBlazorDemo.Server.Services.ISysTaskLogRepository;
using ITaskExecutorFactory = BootstrapBlazorDemo.Server.Services.Tasks.ITaskExecutorFactory;
using TaskType = BootstrapBlazorDemo.Server.Models.TaskType;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public class SchedulerService : ISchedulerService, IDisposable
{
    private readonly ILogger<SchedulerService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, Timer> _timers = new();
    private readonly Dictionary<string, SysTask> _tasks = new();
    private CancellationTokenSource? _globalCts;
    private bool _isRunning;
    private bool _disposed;

    public SchedulerService(
        ILogger<SchedulerService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (_isRunning) return;

        _isRunning = true;
        _globalCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _logger.LogInformation("定时任务调度服务启动");

        using var scope = _serviceProvider.CreateScope();
        var taskRepository = scope.ServiceProvider.GetRequiredService<ISysTaskRepository>();
        var enabledTasks = await taskRepository.GetEnabledTasksAsync();
        foreach (var task in enabledTasks)
        {
            RegisterTask(task);
        }

        _logger.LogInformation("已加载 {Count} 个任务", enabledTasks.Count);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _isRunning = false;

        foreach (var timer in _timers.Values)
        {
            timer.Dispose();
        }

        _timers.Clear();
        _tasks.Clear();
        _globalCts?.Cancel();

        _logger.LogInformation("定时任务调度服务已停止");

        return Task.CompletedTask;
    }

    public void RegisterTask(SysTask task)
    {
        if (!_isRunning)
        {
            _logger.LogWarning("调度服务未启动，跳过注册任务: {TaskName}", task.Name);
            return;
        }

        try
        {
            if (_timers.ContainsKey(task.Name))
            {
                UnregisterTask(task.Name);
            }

            _tasks[task.Name] = task;

            var interval = GetNextInterval(task);
            var timer = new Timer(TimerCallback, task, interval, interval);

            _timers[task.Name] = timer;
            _logger.LogInformation("任务注册成功: {TaskName}, 间隔: {Interval}", task.Name, interval);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "注册任务失败: {TaskName}", task.Name);
        }
    }

    private void TimerCallback(object? state)
    {
        if (state is SysTask task)
        {
            _ = ExecuteTaskAsync(task);
        }
    }

    private TimeSpan GetNextInterval(SysTask task)
    {
        try
        {
            return task.TriggerType switch
            {
                TriggerType.Cron => GetCronInterval(task.Trigger),
                TriggerType.Interval => TimeSpan.FromSeconds(int.TryParse(task.Trigger, out var seconds) ? seconds : 3600),
                TriggerType.Once => TimeSpan.FromDays(1),
                TriggerType.Startup => TimeSpan.Zero,
                _ => TimeSpan.FromHours(1)
            };
        }
        catch
        {
            return TimeSpan.FromHours(1);
        }
    }

    private TimeSpan GetCronInterval(string cron)
    {
        try
        {
            var cronExpr = CronExpression.Parse(cron);
            var now = DateTime.UtcNow;
            var next = cronExpr.GetNextOccurrence(now);
            if (next.HasValue)
            {
                return next.Value - now;
            }
        }
        catch { }
        return TimeSpan.FromHours(1);
    }

    public void UnregisterTask(string taskName)
    {
        if (_timers.TryGetValue(taskName, out var timer))
        {
            timer.Dispose();
            _timers.Remove(taskName);
            _tasks.Remove(taskName);
            _logger.LogInformation("任务已移除: {TaskName}", taskName);
        }
    }

    public void UpdateTask(SysTask task)
    {
        UnregisterTask(task.Name);
        if (task.IsEnabled)
        {
            RegisterTask(task);
        }
    }

    public void EnableTask(string taskName)
    {
        if (_tasks.TryGetValue(taskName, out var task))
        {
            task.IsEnabled = true;
            RegisterTask(task);
            _logger.LogInformation("任务已启用: {TaskName}", taskName);
        }
    }

    public void DisableTask(string taskName)
    {
        UnregisterTask(taskName);
        if (_tasks.TryGetValue(taskName, out var task))
        {
            task.IsEnabled = false;
            _logger.LogInformation("任务已禁用: {TaskName}", taskName);
        }
    }

    public async Task RunTaskNow(string taskName)
    {
        if (_tasks.TryGetValue(taskName, out var task))
        {
            _ = Task.Run(() => ExecuteTaskAsync(task));
            _logger.LogInformation("任务已手动触发: {TaskName}", taskName);
        }
    }

    public async Task<List<SysTask>> GetTasksAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<ISysTaskRepository>();
        return await repo.GetAllAsync();
    }

    public async Task<SysTask?> GetTaskAsync(string taskName)
    {
        using var scope = _serviceProvider.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<ISysTaskRepository>();
        return await repo.GetByNameAsync(taskName);
    }

    private async Task ExecuteTaskAsync(SysTask task)
    {
        var startTime = DateTime.Now;
        var retryAttempt = 0;
        var success = false;
        var message = "";

        if (_globalCts == null || _globalCts.IsCancellationRequested)
        {
            return;
        }

        using var scope = _serviceProvider.CreateScope();
        var taskFactory = scope.ServiceProvider.GetRequiredService<ITaskExecutorFactory>();
        var taskRepository = scope.ServiceProvider.GetRequiredService<ISysTaskRepository>();
        var taskLogRepository = scope.ServiceProvider.GetRequiredService<ISysTaskLogRepository>();

        var executor = task.TaskType == TaskType.Plugin
            ? taskFactory.GetPluginExecutor(task.Method ?? "")
            : taskFactory.GetExecutor(task.TaskType, task.Name);
        
        _logger.LogInformation("任务执行器查找: TaskName={Name}, TaskType={Type}, Method={Method}, Executor={Executor}", 
            task.Name, task.TaskType, task.Method, executor?.Name ?? "null");
        
        if (executor == null)
        {
            _logger.LogError("未找到任务执行器: {TaskName}, Method={Method}", task.Name, task.Method);
            return;
        }

        task.Status = SchedulerStatus.Running;
        task.LastRuntime = startTime;
        await taskRepository.UpdateAsync(task);

        while (retryAttempt <= task.RetryCount && !success && !_globalCts.Token.IsCancellationRequested)
        {
            var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(task.Timeout));
            try
            {
                if (retryAttempt > 0)
                {
                    _logger.LogInformation("任务重试中 {TaskName}, 第 {Attempt} 次", task.Name, retryAttempt);
                    await Task.Delay(TimeSpan.FromSeconds(task.RetryInterval), _globalCts.Token);
                }

                var timeoutCts2 = new CancellationTokenSource(TimeSpan.FromSeconds(task.Timeout));
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_globalCts.Token, timeoutCts2.Token);

                await executor.ExecuteAsync(scope.ServiceProvider, task, linkedCts.Token);

                success = true;
                message = "任务执行成功";
                task.LastResult = TriggerResult.Success;
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                success = false;
                message = "任务执行超时";
                task.LastResult = TriggerResult.Timeout;
                _logger.LogWarning("任务执行超时: {TaskName}", task.Name);
                break;
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                success = false;
                message = $"任务执行失败: {ex.Message}";
                task.LastResult = TriggerResult.Error;
                _logger.LogError(ex, "任务执行失败: {TaskName}", task.Name);
            }

            retryAttempt++;
        }

        var endTime = DateTime.Now;

        task.Status = success ? SchedulerStatus.Ready : SchedulerStatus.Error;
        await taskRepository.UpdateAsync(task);

        await taskLogRepository.InsertAsync(new SysTaskLog
        {
            TaskId = task.Id,
            TaskName = task.Name,
            StartTime = startTime,
            EndTime = endTime,
            Result = success ? "Success" : "Error",
            Message = message,
            RetryAttempt = retryAttempt - 1
        });
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        StopAsync(CancellationToken.None).GetAwaiter().GetResult();
    }
}

public class FakeServiceProvider : IServiceProvider
{
    public object? GetService(Type serviceType) => null;
}