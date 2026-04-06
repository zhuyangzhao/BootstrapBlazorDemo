using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Logs : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 20, 50, 100 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    [Inject]
    private SysConfigService? ConfigService { get; set; }

    private List<SysLog> LogList { get; set; } = new();
    private SysLog SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (fsql == null) return;
        LogList = await fsql.Select<SysLog>()
            .OrderByDescending(l => l.CreateTime)
            .ToListAsync();
    }

    private string GetLevelClass(string level)
    {
        return level switch
        {
            "Error" => "bg-danger",
            "Warning" => "bg-warning",
            "Debug" => "bg-info",
            _ => "bg-secondary"
        };
    }

    private async Task OnDelete(SysLog item)
    {
        await fsql!.Delete<SysLog>().Where(l => l.Id == item.Id).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }

    private async Task CleanupLogs()
    {
        var retentionDaysStr = ConfigService?.GetValue("LogRetentionDays", "30") ?? "30";
        var retentionDays = int.TryParse(retentionDaysStr, out var days) ? days : 30;
        var cutoffDate = DateTime.Now.AddDays(-retentionDays);
        await fsql!.Delete<SysLog>().Where(l => l.CreateTime < cutoffDate).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }
}