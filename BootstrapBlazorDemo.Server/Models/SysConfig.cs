using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysConfig
{
    [Column(IsPrimary = true, IsIdentity = true)]
    [DisplayName("编号")]
    public int Id { get; set; }
    
    [DisplayName("参数名称")]
    public string Name { get; set; } = string.Empty;
    
    [DisplayName("参数值")]
    public string Value { get; set; } = string.Empty;
    
    [DisplayName("描述")]
    public string? Description { get; set; }
    
    [DisplayName("分类")]
    public string Category { get; set; } = "系统参数";
    
    [DisplayName("预制参数")]
    public bool IsSystem { get; set; }
    
    [DisplayName("创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}