using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using FreeSql;
using System.Security.Claims;

namespace BootstrapBlazorDemo.Server.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IFreeSql _fsql;
    private readonly SysConfigService _configService;

    private static readonly Dictionary<string, int> LogLevelPriority = new()
    {
        { "Debug", 0 },
        { "Info", 1 },
        { "Warning", 2 },
        { "Error", 3 }
    };

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        IFreeSql fsql,
        SysConfigService configService)
    {
        _next = next;
        _logger = logger;
        _fsql = fsql;
        _configService = configService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        
        if (path.StartsWith("/_bl") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/fonts"))
        {
            await _next(context);
            return;
        }

        var enableLog = _configService.GetValue("EnableRequestLog", "true");
        if (enableLog != "true")
        {
            await _next(context);
            return;
        }

        var logLevel = _configService.GetValue("LogLevel", "Info");
        var minLevelPriority = LogLevelPriority.GetValueOrDefault(logLevel, 1);

        var startTime = DateTime.UtcNow;
        var log = new SysLog
        {
            RequestPath = path,
            RequestMethod = context.Request.Method,
            Ip = context.Connection.RemoteIpAddress?.ToString(),
            Category = "Request",
            CreateTime = DateTime.Now,
            UserName = GetUserName(context.User)
        };

        try
        {
            await _next(context);
            log.StatusCode = context.Response.StatusCode;

            if (context.Response.StatusCode >= 500)
            {
                log.Level = "Error";
            }
            else if (context.Response.StatusCode >= 400)
            {
                log.Level = "Warning";
            }
            else
            {
                log.Level = "Info";
            }
        }
        catch (Exception ex)
        {
            log.Exception = ex.ToString();
            log.Level = "Error";
            throw;
        }
        finally
        {
            log.Elapsed = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;

            var logPriority = LogLevelPriority.GetValueOrDefault(log.Level, 1);
            if (logPriority >= minLevelPriority)
            {
                await SaveLogAsync(log);
            }
        }
    }

    private static string GetUserName(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated == true)
        {
            return user.Identity.Name ?? user.FindFirst(ClaimTypes.Name)?.Value ?? "匿名";
        }
        return "匿名";
    }

    private async Task SaveLogAsync(SysLog log)
    {
        try
        {
            await _fsql.Insert(log).ExecuteAffrowsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save request log");
        }
    }
}
