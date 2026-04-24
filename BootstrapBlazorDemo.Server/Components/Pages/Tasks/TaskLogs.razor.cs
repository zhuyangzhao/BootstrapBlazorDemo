using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Tasks;

public partial class TaskLogs
{
    private static IEnumerable<int> PageItemsSource => new int[] { 20, 50, 100 };

    private Table<SysTaskLog>? LogTable { get; set; }

    [Inject]
    private ISysTaskLogRepository? LogRepo { get; set; }

    [Inject]
    private ISysTaskRepository? TaskRepo { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private SysTaskLog SearchModel = new();

    private async Task<QueryData<SysTaskLog>> OnQueryAsync(QueryPageOptions options)
    {
        if (LogRepo == null)
        {
            return new QueryData<SysTaskLog>();
        }

        return await LogRepo.GetPagedAsync(options);
    }

    private async Task<bool> OnDeleteAsync(IEnumerable<SysTaskLog> items)
    {
        if (LogRepo == null) return false;
        
        foreach (var item in items)
        {
            await LogRepo.DeleteAsync(item.Id);
        }
        return true;
    }
}