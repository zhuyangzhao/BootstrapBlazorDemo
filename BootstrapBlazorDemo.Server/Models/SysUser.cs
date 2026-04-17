using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysUser
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    [DisplayName("用户名")]
    public string UserName { get; set; } = string.Empty;
    [DisplayName("真实姓名")]
    public string RealName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    [DisplayName("角色")]
    public int RoleId { get; set; }
    public string? RoleName { get; set; }
    [DisplayName("邮箱")]
    public string Email { get; set; } = string.Empty;
    [DisplayName("电话")]
    public string Phone { get; set; } = string.Empty;
    [DisplayName("状态")]
    public string Status { get; set; } = "启用";
    [DisplayName("创建时间")]
    public DateTime CreateTime { get; set; } = DateTime.Now;

    public bool IsAdmin() => UserName?.Equals("admin", StringComparison.OrdinalIgnoreCase) == true;
}
