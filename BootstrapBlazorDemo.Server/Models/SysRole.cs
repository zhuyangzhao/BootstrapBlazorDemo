using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysRole
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    [DisplayName("角色名称")]
    public string RoleName { get; set; } = string.Empty;
    [DisplayName("角色编码")]
    public string RoleCode { get; set; } = string.Empty;
    [DisplayName("权限")]
    public string Permissions { get; set; } = string.Empty;
    [DisplayName("备注")]
    public string Remark { get; set; } = string.Empty;
    [DisplayName("创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;
    [DisplayName("系统角色")]
    public bool IsSystem { get; set; } = false;
}
