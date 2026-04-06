using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IFreeSql _fsql;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        IFreeSql fsql)
    {
        _next = next;
        _logger = logger;
        _fsql = fsql;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        
        if (path.StartsWith("/_bl") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/fonts"))
        {
            await _next(context);
            return;
        }

        var enableLog = await GetConfigValueAsync("EnableRequestLog", "true");
        if (enableLog != "true")
        {
            await _next(context);
            return;
        }

        var startTime = DateTime.UtcNow;
        var log = new SysLog
        {
            RequestPath = path,
            RequestMethod = context.Request.Method,
            Ip = context.Connection.RemoteIpAddress?.ToString(),
            CreateTime = DateTime.Now
        };

        try
        {
            await _next(context);
            log.StatusCode = context.Response.StatusCode;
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
            await SaveLogAsync(log);
        }
    }

    private async Task<string> GetConfigValueAsync(string name, string defaultValue)
    {
        try
        {
            var config = await _fsql.Select<SysConfig>().Where(c => c.Name == name).FirstAsync();
            return config?.Value ?? defaultValue;
        }
        catch
        {
            return defaultValue;
        }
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
