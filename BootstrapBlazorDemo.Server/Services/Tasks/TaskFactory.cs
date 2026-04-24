using BootstrapBlazorDemo.Server.Models;
using Microsoft.Extensions.Logging;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public class TaskExecutorFactory : ITaskExecutorFactory
{
    private readonly Dictionary<string, ITaskExecutor> _executors = new();
    private readonly ILoggerFactory _loggerFactory;
    private readonly IServiceProvider _provider;
    private readonly IPluginLoader _pluginLoader;
    
    public TaskExecutorFactory(ILoggerFactory loggerFactory, IServiceProvider provider, IPluginLoader pluginLoader)
    {
        _loggerFactory = loggerFactory;
        _provider = provider;
        _pluginLoader = pluginLoader;
        RegisterBuiltInExecutors();
        RegisterPluginExecutors();
    }
    
    public ITaskExecutor? GetExecutor(TaskType type, string name)
    {
        return type switch
        {
            TaskType.LogCleanup => GetOrCreateExecutor<LogCleanupExecutor>(),
            TaskType.DatabaseBackup => GetOrCreateExecutor<DatabaseBackupExecutor>(),
            TaskType.Http => GetOrCreateExecutor<HttpRequestExecutor>(),
            TaskType.Sql => GetOrCreateExecutor<SqlExecutor>(),
            TaskType.Email => GetOrCreateExecutor<EmailSenderExecutor>(),
            _ => null
        };
    }

    public ITaskExecutor? GetPluginExecutor(string methodName)
    {
        return _executors.TryGetValue(methodName, out var executor) ? executor : null;
    }
    
    public IEnumerable<ITaskExecutor> GetAllExecutors()
    {
        return _executors.Values;
    }
    
    public void RegisterExecutor(string name, ITaskExecutor executor)
    {
        _executors[name] = executor;
    }
    
    public void RegisterBuiltInExecutors()
    {
        var builtInExecutors = new ITaskExecutor[]
        {
            new LogCleanupExecutor(_loggerFactory.CreateLogger<LogCleanupExecutor>(), _provider),
            new DatabaseBackupExecutor(_loggerFactory.CreateLogger<DatabaseBackupExecutor>(), _provider),
            new EmailSenderExecutor(_loggerFactory.CreateLogger<EmailSenderExecutor>()),
            new HttpRequestExecutor(_loggerFactory.CreateLogger<HttpRequestExecutor>(), _provider),
            new SqlExecutor(_loggerFactory.CreateLogger<SqlExecutor>())
        };
        
        foreach (var executor in builtInExecutors)
        {
            _executors[executor.Name] = executor;
        }
    }
    
    private void RegisterPluginExecutors()
    {
        var plugins = _pluginLoader.GetAllExecutors().ToList();
        _loggerFactory.CreateLogger<TaskExecutorFactory>().LogInformation("开始注册插件执行器，共 {Count} 个", plugins.Count);
        
        foreach (var executor in plugins)
        {
            var key = executor.Name;
            _executors[key] = executor;
            _loggerFactory.CreateLogger<TaskExecutorFactory>().LogInformation("已注册插件执行器: Key={Key}, Name={Name}", key, executor.Name);
        }
        
        _loggerFactory.CreateLogger<TaskExecutorFactory>().LogInformation("当前所有执行器: {Keys}", string.Join(", ", _executors.Keys));
    }
    
    private ITaskExecutor GetOrCreateExecutor<T>() where T : ITaskExecutor
    {
        return _executors.Values.FirstOrDefault(e => e.GetType() == typeof(T))!;
    }
}

public class TaskLogger : ITaskLogger
{
    private readonly ISysTaskLogRepository _logRepository;
    
    public TaskLogger(ISysTaskLogRepository logRepository)
    {
        _logRepository = logRepository;
    }
    
    public async Task LogAsync(int taskId, string taskName, string result, string? message, int retryAttempt, DateTime startTime, DateTime? endTime)
    {
        await _logRepository.InsertAsync(new SysTaskLog
        {
            TaskId = taskId,
            TaskName = taskName,
            Result = result,
            Message = message,
            RetryAttempt = retryAttempt,
            StartTime = startTime,
            EndTime = endTime
        });
    }
    
    public Task<List<SysTaskLog>> GetLogsAsync(int taskId, int limit = 20)
    {
        return _logRepository.GetByTaskIdAsync(taskId, limit);
    }
    
    public Task<List<SysTaskLog>> GetLogsAsync(string? taskName, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
    {
        return _logRepository.QueryAsync(taskName, startDate, endDate, pageIndex, pageSize);
    }
}