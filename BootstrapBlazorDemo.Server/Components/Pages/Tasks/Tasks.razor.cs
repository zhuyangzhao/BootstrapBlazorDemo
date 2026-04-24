using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using BootstrapBlazorDemo.Server.Services.Tasks;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Tasks;

public partial class Tasks
{
    private Table<SysTask>? TaskTable { get; set; }

    [Inject]
    private ISysTaskRepository? TaskRepo { get; set; }

    [Inject]
    private ISchedulerService? Scheduler { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    [Inject]
    private DialogService? Dialog { get; set; }

    [Inject]
    private IPluginLoader? PluginLoader { get; set; }

    private IEnumerable<SelectedItem> TaskTypeItems { get; set; } = new[]
    {
        new SelectedItem("LogCleanup", "日志清理"),
        new SelectedItem("DatabaseBackup", "数据库备份"),
        new SelectedItem("Http", "HTTP请求"),
        new SelectedItem("Sql", "SQL执行"),
        new SelectedItem("Email", "邮件发送"),
        new SelectedItem("Plugin", "插件任务")
    };

    private IEnumerable<SelectedItem> TriggerTypeItems { get; set; } = new[]
    {
        new SelectedItem("Cron", "Cron表达式"),
        new SelectedItem("Interval", "间隔执行"),
        new SelectedItem("Once", "单次执行"),
        new SelectedItem("Startup", "启动时执行")
    };

    private IEnumerable<SelectedItem> GetPluginItems()
    {
        if (PluginLoader == null) return Enumerable.Empty<SelectedItem>();
        
        return PluginLoader.GetPluginFiles()
            .Where(p => p.IsEnabled && p.ExecutorNames.Any())
            .Select(p => new SelectedItem(p.FileName, p.FileName))
            .ToList();
    }

    private IEnumerable<SelectedItem> GetMethodItems(string? pluginFileName)
    {
        if (PluginLoader == null || string.IsNullOrEmpty(pluginFileName))
            return Enumerable.Empty<SelectedItem>();

        var plugin = PluginLoader.GetPluginFiles()
            .FirstOrDefault(p => p.FileName == pluginFileName);
        
        if (plugin == null) return Enumerable.Empty<SelectedItem>();

        return plugin.ExecutorNames
            .Select(m => new SelectedItem(m, m))
            .ToList();
    }

    private async Task<QueryData<SysTask>> OnQuery(QueryPageOptions options)
    {
        if (TaskRepo == null) return new QueryData<SysTask>();
        return await TaskRepo.GetPagedAsync(options);
    }

    private async Task<SysTask> OnAdd()
    {
        return new SysTask
        {
            TriggerType = TriggerType.Cron,
            TaskType = TaskType.LogCleanup,
            TaskParams = GetDefaultParams(TaskType.LogCleanup),
            RetryCount = 3,
            RetryInterval = 300,
            Timeout = 1800,
            IsEnabled = true
        };
    }

    private Task OnTaskTypeChanged(SysTask task, SelectedItem item)
    {
        task.TaskType = item.Value switch
        {
            "LogCleanup" => TaskType.LogCleanup,
            "DatabaseBackup" => TaskType.DatabaseBackup,
            "Http" => TaskType.Http,
            "Sql" => TaskType.Sql,
            "Email" => TaskType.Email,
            "Plugin" => TaskType.Plugin,
            _ => TaskType.LogCleanup
        };
        
        if (task.TaskType == TaskType.Plugin)
        {
            var plugins = GetPluginItems().ToList();
            if (plugins.Any())
            {
                task.PluginName = plugins.First().Value;
                var methods = GetMethodItems(task.PluginName).ToList();
                if (methods.Any())
                {
                    task.Method = methods.First().Value;
                }
            }
        }
        
        task.TaskParams = GetDefaultParams(task.TaskType);
        return Task.CompletedTask;
    }

    private Task OnPluginChanged(SysTask task, SelectedItem item)
    {
        task.PluginName = item.Value;
        var methods = GetMethodItems(item.Value).ToList();
        if (methods.Any())
        {
            task.Method = methods.First().Value;
        }
        else
        {
            task.Method = null;
        }
        return Task.CompletedTask;
    }

    private string GetDefaultParams(TaskType taskType) => taskType switch
    {
        TaskType.LogCleanup => "{\n  \"LogRetentionDays\": 30\n}",
        TaskType.DatabaseBackup => "{\n  \"BackupPath\": \"Backup\",\n  \"DatabasePath\": \"\",\n  \"FileName\": \"app_{date}.db\",\n  \"RetentionCount\": 7\n}",
        TaskType.Http => "{\n  \"Url\": \"\",\n  \"Method\": \"GET\",\n  \"Headers\": {},\n  \"Body\": \"\",\n  \"Timeout\": 30\n}",
        TaskType.Sql => "{\n  \"Sql\": \"\",\n  \"ConnectionString\": \"\"\n}",
        TaskType.Email => "{\n  \"To\": \"\",\n  \"Cc\": \"\",\n  \"Subject\": \"\",\n  \"Body\": \"\",\n  \"IsHtml\": true\n}",
        TaskType.Plugin => "{\n  \"IncludeUsers\": true,\n  \"IncludeTasks\": true,\n  \"IncludeLogs\": true\n}",
        _ => "{}"
    };

    private async Task<bool> OnSave(SysTask task, ItemChangedType type)
    {
        if (TaskRepo == null) return false;

        if (string.IsNullOrEmpty(task.Name))
        {
            await Toast!.Show(new ToastOption { Category = ToastCategory.Warning, Title = "请输入任务名称" });
            return false;
        }

        try
        {
            if (type == ItemChangedType.Add)
            {
                await TaskRepo.InsertAsync(task);
            }
            else
            {
                await TaskRepo.UpdateAsync(task);
            }
            return true;
        }
        catch (Exception ex)
        {
            await Toast!.Show(new ToastOption { Category = ToastCategory.Error, Title = "保存失败", Content = ex.Message });
            return false;
        }
    }

    private async Task<bool> OnDelete(IEnumerable<SysTask> items)
    {
        if (TaskRepo == null) return false;
        foreach (var task in items)
        {
            await TaskRepo.DeleteAsync(task.Id);
        }
        return true;
    }

    private async Task RunNow(SysTask task)
    {
        if (Scheduler != null)
        {
            await Scheduler.RunTaskNow(task.Name);
            await Toast!.Show(new ToastOption { Category = ToastCategory.Success, Title = "任务已触发执行" });
        }
    }

    private async Task ShowLogs(SysTask task)
    {
        var option = new DialogOption
        {
            Title = $"日志 - {task.Name}",
            Size = Size.Large
        };

        var parameters = new Dictionary<string, object?>
        {
            [nameof(TaskLogsDialog.TaskId)] = task.Id,
            [nameof(TaskLogsDialog.TaskName)] = task.Name
        };

        option.Component = BootstrapDynamicComponent.CreateComponent<TaskLogsDialog>(parameters);
        await Dialog!.Show(option);
    }
}