using FreeSql.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysLog
{
    [Column(IsPrimary = true, IsIdentity = true)]
    [Display(Name = "编号")]
    public int Id { get; set; }
    
    [Display(Name = "级别")]
    public string Level { get; set; } = "Info";
    
    [Display(Name = "分类")]
    public string Category { get; set; } = string.Empty;
    
    [Display(Name = "消息")]
    public string Message { get; set; } = string.Empty;
    
    [Display(Name = "异常")]
    public string? Exception { get; set; }
    
    [Display(Name = "请求路径")]
    public string? RequestPath { get; set; }
    
    [Display(Name = "请求方法")]
    public string? RequestMethod { get; set; }
    
    [Display(Name = "状态码")]
    public int? StatusCode { get; set; }
    
    [Display(Name = "耗时(ms)")]
    public long? Elapsed { get; set; }
    
    [Display(Name = "用户名")]
    public string? UserName { get; set; }
    
    [Display(Name = "IP地址")]
    public string? Ip { get; set; }
    
    [Display(Name = "创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
