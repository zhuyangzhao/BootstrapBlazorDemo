using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class Product
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    [DisplayName("产品编码")]
    public string Code { get; set; } = string.Empty;
    [DisplayName("产品名称")]
    public string Name { get; set; } = string.Empty;
    [DisplayName("规格说明")]
    public string Specification { get; set; } = string.Empty;
    [DisplayName("单价")]
    public decimal UnitPrice { get; set; }
    [DisplayName("单位")]
    public string Unit { get; set; } = string.Empty;
    [DisplayName("库存数量")]
    public decimal StockQty { get; set; }
    [DisplayName("备注")]
    public string Remark { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}