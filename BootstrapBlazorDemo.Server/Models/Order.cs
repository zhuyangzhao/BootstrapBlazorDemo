using FreeSql.DataAnnotations;
using System.ComponentModel;
using BootstrapBlazorDemo.Server.Services.Document;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class OrderMain : IDocument
{
    private decimal _totalAmount;
    private bool _isNew;
    
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }

    public string DocumentType => "SalesOrder";
    public bool IsNew { get => _isNew; set => _isNew = value; }

    [DisplayName("订单编码")]
    public string OrderNo { get; set; } = string.Empty;
    [DisplayName("订单日期")]
    public DateTime OrderDate { get; set; }
    [DisplayName("客户名称")]
    public string CustomerName { get; set; } = string.Empty;
    [DisplayName("销售部门")]
    public string SalesDept { get; set; } = string.Empty;
    [DisplayName("业务员")]
    public string SalesPerson { get; set; } = string.Empty;
    [DisplayName("客户联系人")]
    public string ContactPerson { get; set; } = string.Empty;
    [DisplayName("联系电话")]
    public string ContactPhone { get; set; } = string.Empty;
    [DisplayName("收货地址")]
    public string DeliveryAddress { get; set; } = string.Empty;
    [DisplayName("运输方式")]
    public string ShippingMethod { get; set; } = string.Empty;
    [DisplayName("订单总金额")]
    public decimal TotalAmount
    {
        get => Details?.Where(d => d.Id > 0).Sum(d => d.Amount) ?? _totalAmount;
        set => _totalAmount = value;
    }
    [DisplayName("订单状态")]
    public string Status { get; set; } = string.Empty;
    [DisplayName("订单备注")]
    public string Remark { get; set; } = string.Empty;
    public List<OrderDetail> Details { get; set; } = new();
}

[Table]
public class OrderDetail
{
    private decimal _quantity;
    private decimal _unitPrice;
    private decimal _amount;

    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    public int MainId { get; set; }
    public int ProductId { get; set; }
    [DisplayName("产品编码")]
    public string ProductCode { get; set; } = string.Empty;
    [DisplayName("产品名称")]
    public string ProductName { get; set; } = string.Empty;
    [DisplayName("规格说明")]
    public string Specification { get; set; } = string.Empty;
    [DisplayName("单位")]
    public string Unit { get; set; } = string.Empty;

    [DisplayName("数量")]
    public decimal Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            _amount = _quantity * _unitPrice;
        }
    }

    [DisplayName("单价")]
    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            _unitPrice = value;
            _amount = _quantity * _unitPrice;
        }
    }

    [DisplayName("金额")]
    public decimal Amount
    {
        get => _amount;
        set
        {
            _amount = value;
            if (_quantity > 0)
            {
                _unitPrice = _amount / _quantity;
            }
        }
    }

    [DisplayName("备注")]
    public string Remark { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
