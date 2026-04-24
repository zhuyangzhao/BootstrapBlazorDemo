using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Tasks;

public partial class TaskLogsDialog
{
    [Parameter]
    public int TaskId { get; set; }

    [Parameter]
    public string TaskName { get; set; } = string.Empty;

    [Inject]
    private ISysTaskLogRepository? LogRepo { get; set; }

    private async Task<QueryData<SysTaskLog>> OnQuery(QueryPageOptions options)
    {
        if (LogRepo == null) return new QueryData<SysTaskLog>();
        return await LogRepo.GetPagedAsync(options, TaskId);
    }
}