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

    private static readonly string[] ContactPersons = 
    {
        "张经理", "李总", "王主管", "刘总监", "陈经理", "周总", "吴主管", "郑经理", "孙总", "黄主管",
        "林经理", "何总", "高主管", "马经理", "罗总", "梁主管", "宋经理", "唐总", "韩主管", "冯经理"
    };

    private static readonly string[] SalesDepts = { "销售一部", "销售二部", "销售三部", "大客户部", "渠道部" };
    private static readonly string[] SalesPersons = { "赵小明", "钱伟", "孙丽", "李强", "周芳", "吴磊", "郑华", "王静", "冯军", "陈亮" };
    private static readonly string[] ContactPhones = 
    {
        "13800138001", "13800138002", "13800138003", "13800138004", "13800138005",
        "13800138006", "13800138007", "13800138008", "13800138009", "13800138010",
        "13800138011", "13800138012", "13800138013", "13800138014", "13800138015",
        "13800138016", "13800138017", "13800138018", "13800138019", "13800138020"
    };

    private static readonly string[] DeliveryAddresses = 
    {
        "北京市朝阳区建国路88号", "上海市浦东新区张江高科技园区", "广州市天河区体育西路",
        "深圳市南山区科技园", "杭州市余杭区未来科技城", "成都市高新区天府大道",
        "武汉市东湖高新区光谷大道", "南京市江宁区秣周东路", "西安市高新区科技路",
        "重庆市渝北区金开大道", "天津市滨海新区开发区", "苏州市工业园区星湖街",
        "青岛市崂山区海尔路", "大连市高新园区黄浦路", "宁波市鄞州区天童南路",
        "厦门市思明区湖滨南路", "长沙市岳麓区麓谷大道", "郑州市郑东新区商务外环路",
        "哈尔滨市南岗区红军街", "沈阳市和平区青年大街"
    };

    private static readonly string[] ShippingMethods = { "快递", "物流", "专车配送", "自提", "空运" };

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
            var customerIndex = _random.Next(CustomerNames.Length);
            var order = new OrderMain
            {
                Id = i,
                OrderNo = $"PO2024{i:D4}",
                OrderDate = baseDate.AddDays(_random.Next(0, 90)),
                CustomerName = CustomerNames[customerIndex],
                SalesDept = SalesDepts[_random.Next(SalesDepts.Length)],
                SalesPerson = SalesPersons[_random.Next(SalesPersons.Length)],
                ContactPerson = ContactPersons[customerIndex],
                ContactPhone = ContactPhones[customerIndex],
                DeliveryAddress = DeliveryAddresses[customerIndex],
                ShippingMethod = ShippingMethods[_random.Next(ShippingMethods.Length)],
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
