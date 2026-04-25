using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

/// <summary>
/// 任务执行器接口
/// </summary>
public interface ITaskExecutor
{
    /// <summary>
    /// 执行器名称
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// 执行器描述
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// 执行任务
    /// </summary>
    /// <param name="provider">服务提供者</param>
    /// <param name="task">任务实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken);
}

/// <summary>
/// 任务执行器工厂接口
/// </summary>
public interface ITaskExecutorFactory
{
    /// <summary>
    /// 获取内置执行器
    /// </summary>
    ITaskExecutor? GetExecutor(TaskType type, string name);
    
    /// <summary>
    /// 获取插件执行器
    /// </summary>
    ITaskExecutor? GetPluginExecutor(string methodName);
    
    /// <summary>
    /// 获取所有执行器
    /// </summary>
    IEnumerable<ITaskExecutor> GetAllExecutors();
    
    /// <summary>
    /// 注册自定义执行器
    /// </summary>
    void RegisterExecutor(string name, ITaskExecutor executor);
    
    /// <summary>
    /// 注册内置执行器
    /// </summary>
    void RegisterBuiltInExecutors();
}

/// <summary>
/// 插件加载器接口
/// </summary>
public interface IPluginLoader
{
    /// <summary>
    /// 加载插件
    /// </summary>
    IEnumerable<ITaskExecutor> LoadPlugins(string pluginPath);
    
    /// <summary>
    /// 扫描并加载插件
    /// </summary>
    void ScanAndLoad(string pluginPath);

    /// <summary>
    /// 获取所有执行器
    /// </summary>
    IEnumerable<ITaskExecutor> GetAllExecutors();

    /// <summary>
    /// 获取插件路径
    /// </summary>
    string GetPluginPath();

    /// <summary>
    /// 获取插件文件列表
    /// </summary>
    List<PluginFileInfo> GetPluginFiles();

    /// <summary>
    /// 上传插件
    /// </summary>
    Task<(bool Success, string Message)> UploadPluginAsync(IBrowserFile file);

    /// <summary>
    /// 删除插件
    /// </summary>
    Task<(bool Success, string Message)> DeletePluginAsync(string fileName);

    /// <summary>
    /// 重新加载插件
    /// </summary>
    void ReloadPlugins();

    /// <summary>
    /// 启用插件
    /// </summary>
    void EnablePlugin(string fileName);

    /// <summary>
    /// 禁用插件
    /// </summary>
    void DisablePlugin(string fileName);

    /// <summary>
    /// 检查插件是否启用
    /// </summary>
    bool IsPluginEnabled(string fileName);

    /// <summary>
    /// 验证插件是否实现了 ITaskExecutor 接口
    /// </summary>
    Task<(bool IsValid, string Message, List<string> ExecutorNames)> ValidatePluginAsync(IBrowserFile file);
}

/// <summary>
/// 插件文件信息
/// </summary>
public class PluginFileInfo
{
    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; } = string.Empty;
    /// <summary>
    /// 完整路径
    /// </summary>
    public string FullPath { get; set; } = string.Empty;
    /// <summary>
    /// 文件大小
    /// </summary>
    public long Size { get; set; }
    /// <summary>
    /// 上传时间
    /// </summary>
    public DateTime UploadTime { get; set; }
    /// <summary>
    /// 是否已加载
    /// </summary>
    public bool IsLoaded { get; set; }
    /// <summary>
    /// 是否已启用
    /// </summary>
    public bool IsEnabled { get; set; }
    /// <summary>
    /// 错误消息
    /// </summary>
    public string? ErrorMessage { get; set; }
    /// <summary>
    /// 执行器名称列表
    /// </summary>
    public List<string> ExecutorNames { get; set; } = new();
}

/// <summary>
/// 调度服务接口
/// </summary>
public interface ISchedulerService
{
    /// <summary>
    /// 启动调度服务
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken);
    
    /// <summary>
    /// 停止调度服务
    /// </summary>
    Task StopAsync(CancellationToken cancellationToken);
    
    /// <summary>
    /// 注册任务
    /// </summary>
    void RegisterTask(SysTask task);
    
    /// <summary>
    /// 注销任务
    /// </summary>
    void UnregisterTask(string taskName);
    
    /// <summary>
    /// 更新任务
    /// </summary>
    void UpdateTask(SysTask task);
    
    /// <summary>
    /// 启用任务
    /// </summary>
    void EnableTask(string taskName);
    
    /// <summary>
    /// 禁用任务
    /// </summary>
    void DisableTask(string taskName);
    
    /// <summary>
    /// 立即执行任务
    /// </summary>
    Task RunTaskNow(string taskName);
    
    /// <summary>
    /// 获取所有任务
    /// </summary>
    Task<List<SysTask>> GetTasksAsync();
    
    /// <summary>
    /// 根据名称获取任务
    /// </summary>
    Task<SysTask?> GetTaskAsync(string taskName);
}

/// <summary>
/// 任务日志接口
/// </summary>
public interface ITaskLogger
{
    /// <summary>
    /// 记录日志
    /// </summary>
    Task LogAsync(int taskId, string taskName, string result, string? message, int retryAttempt, DateTime startTime, DateTime? endTime);
    
    /// <summary>
    /// 获取任务日志
    /// </summary>
    Task<List<SysTaskLog>> GetLogsAsync(int taskId, int limit = 20);
    
    /// <summary>
    /// 查询任务日志
    /// </summary>
    Task<List<SysTaskLog>> GetLogsAsync(string? taskName, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize);
}