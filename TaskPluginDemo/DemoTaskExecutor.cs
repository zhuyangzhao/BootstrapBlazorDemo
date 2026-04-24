using System.Text.Json;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services.Tasks;
using FreeSql;
using Microsoft.Extensions.DependencyInjection;

namespace TaskPluginDemo;

public class DataStatisticsExecutor : ITaskExecutor
{
    public string Name => "DataStatistics";

    public string Description => "数据统计任务 - 统计系统各项数据指标";

    public async Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ========== 数据统计任务开始 ==========");
        Console.WriteLine($"任务名称: {task.Name}");

        var startTime = DateTime.Now;
        var stats = new StatisticsResult();

        try
        {
            using var scope = provider.CreateScope();
            var fsql = scope.ServiceProvider.GetService<IFreeSql>();

            if (fsql == null)
            {
                Console.WriteLine("无法获取数据库服务");
                return;
            }

            // 解析参数
            var param = JsonSerializer.Deserialize<StatisticsParam>(task.TaskParams ?? "{}", new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new StatisticsParam();

            Console.WriteLine($"统计参数: IncludeUsers={param.IncludeUsers}, IncludeTasks={param.IncludeTasks}, IncludeLogs={param.IncludeLogs}");

            // 统计用户数量
            if (param.IncludeUsers)
            {
                try
                {
                    var userCount = await fsql.Select<SysUser>().CountAsync(cancellationToken);
                    stats.UserCount = (int)userCount;
                    Console.WriteLine($"  用户总数: {userCount}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  统计用户失败: {ex.Message}");
                }
            }

            // 统计任务执行情况
            if (param.IncludeTasks)
            {
                try
                {
                    var totalTasks = await fsql.Select<SysTask>().CountAsync(cancellationToken);
                    var enabledTasks = await fsql.Select<SysTask>().Where(a => a.IsEnabled).CountAsync(cancellationToken);
                    var runningTasks = await fsql.Select<SysTask>().Where(a => a.Status == SchedulerStatus.Running).CountAsync(cancellationToken);
                    stats.TotalTaskCount = (int)totalTasks;
                    stats.EnabledTaskCount = (int)enabledTasks;
                    stats.RunningTaskCount = (int)runningTasks;
                    Console.WriteLine($"  任务总数: {totalTasks}, 已启用: {enabledTasks}, 运行中: {runningTasks}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  统计任务失败: {ex.Message}");
                }
            }

            // 统计日志数量
            if (param.IncludeLogs)
            {
                try
                {
                    var today = DateTime.Today;
                    var logCount = await fsql.Select<SysTaskLog>().Where(a => a.StartTime >= today).CountAsync(cancellationToken);
                    stats.TodayLogCount = (int)logCount;
                    Console.WriteLine($"  今日日志: {logCount}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  统计日志失败: {ex.Message}");
                }
            }

            stats.Success = true;
            var duration = (DateTime.Now - startTime).TotalSeconds;
            Console.WriteLine($"========== 数据统计任务完成 (耗时: {duration:F2}秒) ==========");

            // 输出汇总
            Console.WriteLine("========== 统计汇总 ==========");
            Console.WriteLine(JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            stats.Success = false;
            stats.ErrorMessage = ex.Message;
            Console.WriteLine($"统计任务执行失败: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }

        await Task.CompletedTask;
    }
}

public class StatisticsParam
{
    public bool IncludeUsers { get; set; } = true;
    public bool IncludeTasks { get; set; } = true;
    public bool IncludeLogs { get; set; } = true;
}

public class StatisticsResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }

    public int UserCount { get; set; }
    public int TotalTaskCount { get; set; }
    public int EnabledTaskCount { get; set; }
    public int RunningTaskCount { get; set; }
    public int TodayLogCount { get; set; }
}

public class HttpCallExecutor : ITaskExecutor
{
    public string Name => "HttpCall";

    public string Description => "HTTP请求任务 - 发送HTTP请求并记录响应";

    public async Task ExecuteAsync(IServiceProvider provider, SysTask task, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ========== HTTP请求任务开始 ==========");
        Console.WriteLine($"任务名称: {task.Name}");

        try
        {
            var param = JsonSerializer.Deserialize<HttpParam>(task.TaskParams ?? "{}", new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new HttpParam();

            Console.WriteLine($"请求URL: {param.Url}");
            Console.WriteLine($"请求方法: {param.Method}");

            using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(param.Timeout) };

            HttpResponseMessage response;
            var startTime = DateTime.Now;

            switch (param.Method?.ToUpper())
            {
                case "POST":
                    var content = new StringContent(param.Body ?? "", System.Text.Encoding.UTF8, param.ContentType ?? "application/json");
                    response = await httpClient.PostAsync(param.Url, content, cancellationToken);
                    break;
                case "PUT":
                    var putContent = new StringContent(param.Body ?? "", System.Text.Encoding.UTF8, param.ContentType ?? "application/json");
                    response = await httpClient.PutAsync(param.Url, putContent, cancellationToken);
                    break;
                case "DELETE":
                    response = await httpClient.DeleteAsync(param.Url, cancellationToken);
                    break;
                default:
                    response = await httpClient.GetAsync(param.Url, cancellationToken);
                    break;
            }

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var duration = (DateTime.Now - startTime).TotalMilliseconds;

            Console.WriteLine($"响应状态: {(int)response.StatusCode} {response.StatusCode}");
            Console.WriteLine($"响应时间: {duration:F0}ms");
            Console.WriteLine($"响应内容: {(responseBody.Length > 200 ? responseBody.Substring(0, 200) + "..." : responseBody)}");

            Console.WriteLine($"========== HTTP请求任务完成 ==========");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"HTTP请求任务失败: {ex.Message}");
        }

        await Task.CompletedTask;
    }
}

public class HttpParam
{
    public string Url { get; set; } = "";
    public string Method { get; set; } = "GET";
    public string? Body { get; set; }
    public string? ContentType { get; set; }
    public int Timeout { get; set; } = 30;
    public Dictionary<string, string>? Headers { get; set; }
}