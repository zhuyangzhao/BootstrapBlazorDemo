using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages;

public partial class Index
{
    [Inject]
    private NavigationManager? Nav { get; set; }

    [Inject]
    private IFreeSql? Fsql { get; set; }

    private int TodoCount { get; set; }
    private int RunningTaskCount { get; set; }
    private int WarningCount { get; set; }
    private int UserCount { get; set; }
    private int TaskCount { get; set; }
    private int LogCount { get; set; }
    private int ProductCount { get; set; }
    private int CustomerCount { get; set; }
    private int SupplierCount { get; set; }
    private int OrderCount { get; set; }
    private int MenuCount { get; set; }
    private List<SysTaskLog> RecentTaskLogs { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (Fsql == null) return;

        UserCount = (int)Fsql.Select<SysUser>().Count();
        TaskCount = (int)Fsql.Select<SysTask>().Count();
        RunningTaskCount = (int)Fsql.Select<SysTask>().Where(t => t.IsEnabled).Count();
        LogCount = (int)Fsql.Select<SysLog>().Count();
        ProductCount = (int)Fsql.Select<Product>().Count();
        CustomerCount = (int)Fsql.Select<Customer>().Count();
        SupplierCount = (int)Fsql.Select<Supplier>().Count();
        OrderCount = (int)Fsql.Select<OrderMain>().Count();
        MenuCount = (int)Fsql.Select<SysMenu>().Count();

        TodoCount = (int)Fsql.Select<SysTask>().Where(t => !t.IsEnabled && t.TriggerType == TriggerType.Once && t.Trigger != null).Count();
        WarningCount = (int)Fsql.Select<SysLog>().Where(l => l.Category == "Error").Count();

        RecentTaskLogs = await Fsql.Select<SysTaskLog>()
            .OrderByDescending(l => l.StartTime)
            .Take(5)
            .ToListAsync();
    }

    private async Task RefreshData()
    {
        await LoadDataAsync();
    }

    private void GoToTasks() => Nav?.NavigateTo("/tasksmanager");
    private void GoToUsers() => Nav?.NavigateTo("/sys/users");
    private void GoToSettings() => Nav?.NavigateTo("/sys/settings");
}