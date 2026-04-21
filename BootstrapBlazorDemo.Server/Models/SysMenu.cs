using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysMenu
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    [DisplayName("父级ID")]
    public int ParentId { get; set; }
    [DisplayName("菜单文本")]
    public string Text { get; set; } = string.Empty;
    [DisplayName("图标")]
    public string Icon { get; set; } = string.Empty;
    [DisplayName("路由")]
    public string Url { get; set; } = string.Empty;
    [DisplayName("排序")]
    public int Sort { get; set; }
    [DisplayName("是否显示")]
    public bool IsVisible { get; set; } = true;
    [DisplayName("创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    [Navigate(nameof(ParentId))]
    public List<SysMenu> Children { get; set; } = new();
}