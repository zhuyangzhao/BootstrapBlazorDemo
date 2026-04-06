using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages;

public partial class Index : ComponentBase
{
    private List<OrderMain> Orders { get; set; } = new();

    private int OrderCount => Orders.Count;
    private int CompletedCount => Orders.Count(o => o.Status == "已完成");
    private int PendingCount => Orders.Count(o => o.Status == "待审核" || o.Status == "处理中");
    private decimal TotalAmount => Orders.Sum(o => o.TotalAmount);

    private List<OrderMain> RecentOrders => Orders.OrderByDescending(o => o.OrderDate).Take(5).ToList();

    protected override void OnInitialized()
    {
        Orders = OrderData.GetDemoData();
    }
}