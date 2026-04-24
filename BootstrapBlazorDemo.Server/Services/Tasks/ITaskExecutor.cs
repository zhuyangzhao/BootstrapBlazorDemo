using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public interface ITaskExecutor
{
    string Name { get; }
    
    string Description { get; }
    
    Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken);
}

public interface ITaskExecutorFactory
{
    ITaskExecutor? GetExecutor(TaskType type, string name);
    
    ITaskExecutor? GetPluginExecutor(string methodName);
    
    IEnumerable<ITaskExecutor> GetAllExecutors();
    
    void RegisterExecutor(string name, ITaskExecutor executor);
    
    void RegisterBuiltInExecutors();
}

public interface IPluginLoader
{
    IEnumerable<ITaskExecutor> LoadPlugins(string pluginPath);
    
    void ScanAndLoad(string pluginPath);

    IEnumerable<ITaskExecutor> GetAllExecutors();

    string GetPluginPath();

    List<PluginFileInfo> GetPluginFiles();

    Task<(bool Success, string Message)> UploadPluginAsync(IBrowserFile file);

    Task<(bool Success, string Message)> DeletePluginAsync(string fileName);

    void ReloadPlugins();

    void EnablePlugin(string fileName);

    void DisablePlugin(string fileName);

    bool IsPluginEnabled(string fileName);
}

public class PluginFileInfo
{
    public string FileName { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public long Size { get; set; }
    public DateTime UploadTime { get; set; }
    public bool IsLoaded { get; set; }
    public bool IsEnabled { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> ExecutorNames { get; set; } = new();
}

public interface ISchedulerService
{
    Task StartAsync(CancellationToken cancellationToken);
    
    Task StopAsync(CancellationToken cancellationToken);
    
    void RegisterTask(SysTask task);
    
    void UnregisterTask(string taskName);
    
    void UpdateTask(SysTask task);
    
    void EnableTask(string taskName);
    
    void DisableTask(string taskName);
    
    Task RunTaskNow(string taskName);
    
    Task<List<SysTask>> GetTasksAsync();
    
    Task<SysTask?> GetTaskAsync(string taskName);
}

public interface ITaskLogger
{
    Task LogAsync(int taskId, string taskName, string result, string? message, int retryAttempt, DateTime startTime, DateTime? endTime);
    
    Task<List<SysTaskLog>> GetLogsAsync(int taskId, int limit = 20);
    
    Task<List<SysTaskLog>> GetLogsAsync(string? taskName, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize);
}