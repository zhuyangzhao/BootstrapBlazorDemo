using FreeSql.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TableAttribute = FreeSql.DataAnnotations.TableAttribute;
using ColumnAttribute = FreeSql.DataAnnotations.ColumnAttribute;

namespace BootstrapBlazorDemo.Server.Models;

[TableAttribute(Name = "SysTask")]
public class SysTask
{
    [ColumnAttribute(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }

    [Display(Name = "任务名称"), Required]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "任务描述")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "触发方式")]
    public TriggerType TriggerType { get; set; } = TriggerType.Cron;

    [Display(Name = "触发器配置")]
    public string Trigger { get; set; } = "0 2 * * *";

    [Display(Name = "任务类型")]
    public TaskType TaskType { get; set; } = TaskType.LogCleanup;

    [Display(Name = "任务参数")]
    public string? TaskParams { get; set; }

    [Display(Name = "插件名称")]
    public string? PluginName { get; set; }

    [Display(Name = "方法名")]
    public string? Method { get; set; }

    [Display(Name = "重试次数")]
    public int RetryCount { get; set; } = 3;

    [Display(Name = "重试间隔(秒)")]
    public int RetryInterval { get; set; } = 300;

    [Display(Name = "超时时间(秒)")]
    public int Timeout { get; set; } = 1800;

    [Display(Name = "允许并发")]
    public bool EnableConcurrent { get; set; } = false;

    [Display(Name = "是否启用")]
    public bool IsEnabled { get; set; } = true;

    [ScaffoldColumn(false)]
    [Display(Name = "任务状态")]
    public SchedulerStatus Status { get; set; } = SchedulerStatus.Ready;

    [ScaffoldColumn(false)]
    [Display(Name = "上次运行时间")]
    public DateTime? LastRuntime { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "下次运行时间")]
    public DateTime? NextRuntime { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "执行结果")]
    public TriggerResult? LastResult { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [ScaffoldColumn(false)]
    [Display(Name = "更新时间")]
    public DateTime UpdateTime { get; set; } = DateTime.Now;
}

public enum TriggerType
{
    [Display(Name = "Cron表达式")]
    Cron,

    [Display(Name = "间隔执行")]
    Interval,

    [Display(Name = "单次执行")]
    Once,

    [Display(Name = "启动时执行")]
    Startup
}

public enum TaskType
{
    [Display(Name = "日志清理")]
    LogCleanup,

    [Display(Name = "数据库备份")]
    DatabaseBackup,

    [Display(Name = "插件任务")]
    Plugin,

    [Display(Name = "HTTP请求")]
    Http,

    [Display(Name = "SQL执行")]
    Sql,

    [Display(Name = "邮件发送")]
    Email
}

public enum SchedulerStatus
{
    [Display(Name = "就绪")]
    Ready,

    [Display(Name = "运行中")]
    Running,

    [Display(Name = "已禁用")]
    Disabled,

    [Display(Name = "错误")]
    Error
}

public enum TriggerResult
{
    [Display(Name = "成功")]
    Success,

    [Display(Name = "失败")]
    Error,

    [Display(Name = "超时")]
    Timeout,

    [Display(Name = "取消")]
    Cancelled
}