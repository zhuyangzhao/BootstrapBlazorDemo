using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysNotification
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }

    [DisplayName("标题")]
    public string Title { get; set; } = string.Empty;

    [DisplayName("内容")]
    public string Content { get; set; } = string.Empty;

    [DisplayName("类型")]
    public string Type { get; set; } = "系统通知";

    [DisplayName("状态")]
    public string Status { get; set; } = "未读";

    [DisplayName("创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [DisplayName("读取时间")]
    public DateTime? ReadTime { get; set; }
}