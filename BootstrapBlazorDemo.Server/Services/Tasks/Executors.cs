using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Longbow;
using Longbow.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using System.Net.Http;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public class LogCleanupExecutor : BaseTaskExecutor
{
    private readonly IServiceProvider _provider;
    
    public LogCleanupExecutor(ILogger<LogCleanupExecutor> logger, IServiceProvider provider)
    {
        Logger = logger;
        _provider = provider;
    }
    
    public override string Name => "LogCleanup";
    
    public override string Description => "清理过期系统日志";
    
    protected override async Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        await LogInfo("开始执行日志清理任务");
        
        var fsql = provider.GetService(typeof(IFreeSql)) as IFreeSql;
        if (fsql == null)
        {
            await LogError("无法获取数据库服务");
            return;
        }
        
        var taskParams = TaskHelper.ParseParams(task.TaskParams);
        var retentionDays = taskParams.GetValue("LogRetentionDays", 30);
        
        var configRetention = await fsql.Select<SysConfig>()
            .Where(c => c.Name == "LogRetentionDays")
            .FirstAsync();
        if (configRetention != null && int.TryParse(configRetention.Value, out var days))
        {
            retentionDays = days;
        }
        
        var cutoffDate = DateTime.Now.AddDays(-retentionDays);
        
        var deleted = await fsql.Delete<SysLog>()
            .Where(l => l.CreateTime < cutoffDate)
            .ExecuteAffrowsAsync();
        
        await LogInfo($"清理完成，删除 {deleted} 条日志记录(保留{retentionDays}天)");
    }
}

public class DatabaseBackupExecutor : BaseTaskExecutor
{
    private readonly IServiceProvider _provider;
    
    public DatabaseBackupExecutor(ILogger<DatabaseBackupExecutor> logger, IServiceProvider provider)
    {
        Logger = logger;
        _provider = provider;
    }
    
    public override string Name => "DatabaseBackup";
    
    public override string Description => "数据库备份";
    
    protected override async Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        await LogInfo("开始执行数据库备份任务");
        
        var fsql = provider.GetService(typeof(IFreeSql)) as IFreeSql;
        if (fsql == null)
        {
            await LogError("无法获取数据库服务");
            return;
        }
        
        var taskParams = TaskHelper.ParseParams(task.TaskParams);
        var backupPath = taskParams.GetValue("BackupPath", "");
        var databasePath = taskParams.GetValue("DatabasePath", "");
        var fileName = taskParams.GetValue("FileName", "app_{date}.db");
        var retentionCount = taskParams.GetValue("RetentionCount", 7);
        
        var configBackup = await fsql.Select<SysConfig>()
            .Where(c => c.Name == "BackupPath")
            .FirstAsync();
        
        if (string.IsNullOrEmpty(backupPath) && configBackup != null && !string.IsNullOrEmpty(configBackup.Value))
        {
            backupPath = configBackup.Value;
        }
        
        if (string.IsNullOrEmpty(databasePath))
        {
            databasePath = Path.Combine(AppContext.BaseDirectory, "data", "demo.db");
        }
        
        if (string.IsNullOrEmpty(backupPath))
        {
            backupPath = "Backup";
        }
        
        var basePath = AppContext.BaseDirectory;
        backupPath = Path.Combine(basePath, backupPath);
        Directory.CreateDirectory(backupPath);
        
        var now = DateTime.Now;
        var actualFileName = fileName
            .Replace("{date}", now.ToString("yyyyMMdd"))
            .Replace("{time}", now.ToString("HHmmss"));
        
        var sourceDb = databasePath;
        var targetDb = Path.Combine(backupPath, actualFileName);
        
        if (File.Exists(sourceDb))
        {
            File.Copy(sourceDb, targetDb, true);
            await LogInfo($"数据库备份成功: {targetDb}");
            
            await CleanupOldBackupsAsync(backupPath, retentionCount, actualFileName);
        }
        else
        {
            await LogError($"源数据库文件不存在: {sourceDb}");
        }
    }
    
    private async Task CleanupOldBackupsAsync(string backupPath, int retentionCount, string currentFile)
    {
        try
        {
            var files = Directory.GetFiles(backupPath, "*.db")
                .Where(f => !Path.GetFileName(f).Equals(currentFile))
                .OrderByDescending(f => File.GetCreationTime(f))
                .Skip(retentionCount)
                .ToList();
            
            foreach (var file in files)
            {
                File.Delete(file);
                await LogInfo($"清理旧备份: {file}");
            }
        }
        catch (Exception ex)
        {
            await LogError("清理旧备份失败", ex);
        }
    }
}

public class EmailSenderExecutor : BaseTaskExecutor
{
    public EmailSenderExecutor(ILogger<EmailSenderExecutor> logger)
    {
        Logger = logger;
    }
    
    public override string Name => "EmailNotification";
    
    public override string Description => "发送邮件通知";
    
    protected override async Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        await LogInfo("开始执行邮件发送任务");
        
        await LogInfo("邮件发送任务执行完成");
    }
}

public class HttpRequestExecutor : BaseTaskExecutor
{
    private readonly IServiceProvider _provider;
    
    public HttpRequestExecutor(ILogger<HttpRequestExecutor> logger, IServiceProvider provider)
    {
        Logger = logger;
        _provider = provider;
    }
    
    public override string Name => "HttpRequest";
    
    public override string Description => "HTTP请求调用";
    
    protected override async Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        await LogInfo("开始执行HTTP请求任务");
        
        var taskParams = TaskHelper.ParseParams(task.TaskParams);
        var url = taskParams.GetValue("Url", "");
        
        if (string.IsNullOrEmpty(url))
        {
            await LogError("URL不能为空");
            return;
        }
        
        var httpClientFactory = _provider.GetService(typeof(IHttpClientFactory)) as IHttpClientFactory;
        var client = httpClientFactory?.CreateClient() ?? new HttpClient();
        
        try
        {
            HttpResponseMessage response;
            
            var method = taskParams.GetValue("Method", "GET").ToUpper();
            switch (method)
            {
                case "POST":
                    var body = taskParams.GetValue("Body", "");
                    var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
                    response = await client.PostAsync(url, content, cancellationToken);
                    break;
                case "PUT":
                    var putBody = taskParams.GetValue("Body", "");
                    var putContent = new StringContent(putBody, System.Text.Encoding.UTF8, "application/json");
                    response = await client.PutAsync(url, putContent, cancellationToken);
                    break;
                case "DELETE":
                    response = await client.DeleteAsync(url, cancellationToken);
                    break;
                default:
                    response = await client.GetAsync(url, cancellationToken);
                    break;
            }
            
            var result = await response.Content.ReadAsStringAsync(cancellationToken);
            await LogInfo($"HTTP请求完成，状态码: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            await LogError("HTTP请求失败", ex);
        }
    }
}

public class SqlExecutor : BaseTaskExecutor
{
    public SqlExecutor(ILogger<SqlExecutor> logger)
    {
        Logger = logger;
    }
    
    public override string Name => "SqlQuery";
    
    public override string Description => "执行SQL语句";
    
    protected override async Task ExecuteCoreAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        await LogInfo("开始执行SQL任务");
        
        var fsql = provider.GetService(typeof(IFreeSql)) as IFreeSql;
        if (fsql == null)
        {
            await LogError("无法获取数据库服务");
            return;
        }
        
        var taskParams = TaskHelper.ParseParams(task.TaskParams);
        var sql = taskParams.GetValue("Sql", "");
        
        if (string.IsNullOrEmpty(sql))
        {
            await LogError("SQL语句不能为空");
            return;
        }
        
        var result = await fsql.Ado.ExecuteNonQueryAsync(sql);
        await LogInfo($"SQL执行完成，影响行数: {result}");
    }
}

public static class TaskHelper
{
    public static Dictionary<string, string> ParseParams(string? taskParams)
    {
        var result = new Dictionary<string, string>();
        
        if (string.IsNullOrEmpty(taskParams))
            return result;
        
        try
        {
            var json = System.Text.Json.JsonDocument.Parse(taskParams);
            foreach (var prop in json.RootElement.EnumerateObject())
            {
                result[prop.Name] = prop.Value.ToString();
            }
        }
        catch
        {
        }
        
        return result;
    }
    
    public static T GetValue<T>(this Dictionary<string, string> dict, string key, T defaultValue)
    {
        if (!dict.TryGetValue(key, out var value))
            return defaultValue;
        
        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return defaultValue;
        }
    }
}