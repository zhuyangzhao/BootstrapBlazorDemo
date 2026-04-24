using FreeSql.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Models;

[Table(Name = "SysTaskLog")]
public class SysTaskLog
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }

    [Display(Name = "任务ID")]
    public int TaskId { get; set; }

    [Display(Name = "任务名称")]
    public string TaskName { get; set; } = string.Empty;

    [Display(Name = "开始时间")]
    public DateTime StartTime { get; set; }

    [Display(Name = "结束时间")]
    public DateTime? EndTime { get; set; }

    [Display(Name = "执行结果")]
    public string Result { get; set; } = string.Empty;

    [Display(Name = "执行消息")]
    public string? Message { get; set; }

    [Display(Name = "重试次数")]
    public int RetryAttempt { get; set; }

    [Display(Name = "创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}