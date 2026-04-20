using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Logs : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 20, 50, 100 };

    [Inject]
    private ISysLogRepository? LogRepo { get; set; }

    [Inject]
    private SysConfigService? ConfigService { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private SysLog SearchModel = new();

    private async Task<QueryData<SysLog>> OnQueryAsync(QueryPageOptions options)
    {
        if (LogRepo == null)
        {
            return new QueryData<SysLog>();
        }

        return await LogRepo.GetPagedAsync(options);
    }

    private async Task CleanupLogs()
    {
        try
        {
            var retentionDaysStr = ConfigService?.GetValue("LogRetentionDays", "30") ?? "30";
            var retentionDays = int.TryParse(retentionDaysStr, out var days) ? days : 30;
            var cutoffDate = DateTime.Now.AddDays(-retentionDays);
            System.Console.WriteLine($"[Logs] CleanupLogs: retentionDays={retentionDays}, cutoffDate={cutoffDate}");
            var deleted = await LogRepo!.DeleteOlderThanAsync(cutoffDate);
            System.Console.WriteLine($"[Logs] DeleteOlderThanAsync result: {deleted}");
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Success,
                Title = "清理完成",
                Content = $"已清理 {deleted} 条过期日志"
            });
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"[Logs] CleanupLogs Error: {ex.Message}");
        }
    }

    private async Task ClearAllLogs()
    {
        try
        {
            var result = await Swal!.ShowModal(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "确认清空",
                Content = "确定要清空所有日志吗？此操作不可恢复！",
                IsConfirm = true
            });

            System.Console.WriteLine($"[Logs] Confirm result: {result}");
            
            if (result)
            {
                var deleted = await LogRepo!.DeleteAllAsync();
                System.Console.WriteLine($"[Logs] DeleteAllAsync result: {deleted}");
                await Swal.Show(new SwalOption
                {
                    Category = SwalCategory.Success,
                    Title = "清空完成",
                    Content = $"已清空 {deleted} 条日志"
                });
            }
            else
            {
                System.Console.WriteLine("[Logs] User cancelled");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"[Logs] Error: {ex.Message}");
            await Swal.Show(new SwalOption
            {
                Category = SwalCategory.Error,
                Title = "操作失败",
                Content = ex.Message
            });
        }
    }
}