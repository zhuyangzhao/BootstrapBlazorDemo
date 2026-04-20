using System.ComponentModel.DataAnnotations;
using FreeSql.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysEnumType
{
    [Column(IsPrimary = true, IsIdentity = true)]
    [Display(Name = "编号")]
    public int Id { get; set; }

    [Display(Name = "枚举类型")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "描述")]
    public string? Description { get; set; }

    [Display(Name = "系统预制")]
    public bool IsSystem { get; set; }

    [Display(Name = "创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}

[Table]
public class SysEnumItem
{
    [Column(IsPrimary = true, IsIdentity = true)]
    [Display(Name = "编号")]
    public int Id { get; set; }

    public int EnumTypeId { get; set; }

    [Display(Name = "枚举项名称")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "枚举值")]
    public string Value { get; set; } = string.Empty;

    [Display(Name = "排序")]
    public int Sort { get; set; }

    [Display(Name = "创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
