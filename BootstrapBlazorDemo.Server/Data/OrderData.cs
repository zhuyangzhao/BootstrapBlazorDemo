using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class OrderData
{
    private static readonly string[] CustomerNames = 
    {
        "北京科技有限公司", "上海贸易集团", "广州电子厂", "深圳科技园", "杭州网络公司",
        "成都软件园", "武汉光谷", "南京研究院", "西安高新技术", "重庆制造企业",
        "天津进出口", "苏州工业园区", "青岛海洋科技", "大连软件", "宁波制造业",
        "厦门贸易", "长沙研发中心", "郑州供应链", "哈尔滨能源", "沈阳装备制造"
    };

    private static readonly string[] Statuses = { "待审核", "处理中", "已发货", "已完成" };
    private static readonly string[] ProductNames = { "笔记本电脑", "台式机", "显示器", "内存条", "固态硬盘", "无线鼠标", "键盘", "打印机", "复印机", "A4纸" };
    private static readonly string[] Specifications = { "i7/16G/512G", "i5/8G/1T", "27寸/4K", "16G/DDR4", "1TB/NVMe", "MX Master 3", "机械键盘", "激光/双面", "彩色/扫描", "500张/包" };
    private static readonly string[] Units = { "台", "台", "台", "条", "块", "个", "个", "台", "台", "包" };
    private static readonly decimal[] UnitPrices = { 6000m, 4500m, 2000m, 500m, 800m, 150m, 300m, 3500m, 12000m, 30m };

    private static readonly Random _random = new();

    public static List<OrderMain> GetDemoData()
    {
        var orders = new List<OrderMain>();
        var baseDate = DateTime.Parse("2024-01-01");

        for (int i = 1; i <= 100; i++)
        {
            var order = new OrderMain
            {
                Id = i,
                OrderNo = $"PO2024{i:D4}",
                OrderDate = baseDate.AddDays(_random.Next(0, 90)),
                CustomerName = CustomerNames[_random.Next(CustomerNames.Length)],
                Status = Statuses[_random.Next(Statuses.Length)],
                Remark = i % 5 == 0 ? $"订单备注{i}" : "",
                Details = new List<OrderDetail>()
            };

            var detailCount = _random.Next(1, 5);
            for (int j = 1; j <= detailCount; j++)
            {
                var productIndex = _random.Next(ProductNames.Length);
                var quantity = _random.Next(1, 10);
                var unitPrice = UnitPrices[productIndex];

                order.Details.Add(new OrderDetail
                {
                    Id = (i - 1) * 4 + j,
                    MainId = i,
                    ProductId = productIndex + 1,
                    ProductCode = $"P{productIndex + 1:D3}",
                    ProductName = ProductNames[productIndex],
                    Specification = Specifications[productIndex],
                    Unit = Units[productIndex],
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    Amount = quantity * unitPrice
                });
            }

            order.TotalAmount = order.Details.Sum(d => d.Amount);
            orders.Add(order);
        }

        return orders;
    }
}
