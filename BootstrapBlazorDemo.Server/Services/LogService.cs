using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public class LogService
{
    private readonly IFreeSql _fsql;
    private readonly SysConfigService _configService;

    private static readonly Dictionary<string, int> LogLevelPriority = new()
    {
        { "Debug", 0 },
        { "Info", 1 },
        { "Warning", 2 },
        { "Error", 3 }
    };

    public LogService(IFreeSql fsql, SysConfigService configService)
    {
        _fsql = fsql;
        _configService = configService;
    }

    public async Task LogAsync(string level, string category, string message, string? exception = null, string? userName = null)
    {
        var logLevel = _configService.GetValue("LogLevel", "Info");
        var minLevelPriority = LogLevelPriority.GetValueOrDefault(logLevel, 1);
        var logPriority = LogLevelPriority.GetValueOrDefault(level, 1);

        if (logPriority < minLevelPriority)
        {
            return;
        }

        var log = new SysLog
        {
            Level = level,
            Category = category,
            Message = message,
            Exception = exception,
            UserName = userName ?? "System",
            CreateTime = DateTime.Now
        };

        await _fsql.Insert(log).ExecuteAffrowsAsync();
    }

    public async Task LogInfoAsync(string category, string message, string? userName = null)
    {
        await LogAsync("Info", category, message, null, userName);
    }

    public async Task LogWarningAsync(string category, string message, string? userName = null)
    {
        await LogAsync("Warning", category, message, null, userName);
    }

    public async Task LogErrorAsync(string category, string message, Exception? exception = null, string? userName = null)
    {
        await LogAsync("Error", category, message, exception?.ToString(), userName);
    }

    public async Task LogBusinessAsync(string message, string? userName = null)
    {
        await LogInfoAsync("Business", message, userName);
    }

    public async Task LogSecurityAsync(string message, string? userName = null)
    {
        await LogWarningAsync("Security", message, userName);
    }

    public async Task LogSystemAsync(string message, string? userName = "System")
    {
        await LogInfoAsync("System", message, userName);
    }
}