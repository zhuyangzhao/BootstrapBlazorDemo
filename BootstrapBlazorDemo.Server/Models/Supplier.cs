using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class Supplier
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    [DisplayName("供应商编码")]
    public string Code { get; set; } = string.Empty;
    [DisplayName("供应商名称")]
    public string Name { get; set; } = string.Empty;
    [DisplayName("联系人")]
    public string Contact { get; set; } = string.Empty;
    [DisplayName("联系电话")]
    public string Phone { get; set; } = string.Empty;
    [DisplayName("电子邮箱")]
    public string Email { get; set; } = string.Empty;
    [DisplayName("地址")]
    public string Address { get; set; } = string.Empty;
    [DisplayName("供应商分类")]
    public string Category { get; set; } = string.Empty;
    [DisplayName("信用等级")]
    public string CreditLevel { get; set; } = string.Empty;
    [DisplayName("状态")]
    public string Status { get; set; } = "正常";
    [DisplayName("备注")]
    public string Remark { get; set; } = string.Empty;
    public DateTime CreateTime { get; set; } = DateTime.Now;
    public bool IsSelected { get; set; }
}
