using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class ProductData
{
    public static List<Product> GetDemoData()
    {
        return new List<Product>
        {
            new() { Id = 1, Code = "P001", Name = "联想ThinkPad笔记本", Specification = "i5/16GB/512GB", UnitPrice = 5999, Unit = "台", StockQty = 50, Remark = "" },
            new() { Id = 2, Code = "P002", Name = "戴尔显示器", Specification = "27寸/4K", UnitPrice = 1999, Unit = "台", StockQty = 30, Remark = "" },
            new() { Id = 3, Code = "P003", Name = "罗技无线鼠标", Specification = "MX Master 3", UnitPrice = 399, Unit = "个", StockQty = 100, Remark = "" },
            new() { Id = 4, Code = "P004", Name = "机械键盘", Specification = "104键/青轴", UnitPrice = 499, Unit = "把", StockQty = 80, Remark = "" },
            new() { Id = 5, Code = "P005", Name = "移动硬盘", Specification = "2TB/USB3.0", UnitPrice = 399, Unit = "个", StockQty = 60, Remark = "" },
            new() { Id = 6, Code = "P006", Name = "U盘", Specification = "64GB/USB3.1", UnitPrice = 49, Unit = "个", StockQty = 200, Remark = "" },
            new() { Id = 7, Code = "P007", Name = "无线耳机", Specification = "降噪/蓝牙", UnitPrice = 899, Unit = "副", StockQty = 40, Remark = "" },
            new() { Id = 8, Code = "P008", Name = "摄像头", Specification = "1080P/带麦克风", UnitPrice = 199, Unit = "个", StockQty = 70, Remark = "" },
            new() { Id = 9, Code = "P009", Name = "HDMI线", Specification = "2米/4K", UnitPrice = 29, Unit = "根", StockQty = 150, Remark = "" },
            new() { Id = 10, Code = "P010", Name = "路由器", Specification = "WiFi6/双频", UnitPrice = 299, Unit = "台", StockQty = 45, Remark = "" },
            new() { Id = 11, Code = "P011", Name = "台式机主机", Specification = "i7/32GB/1TB", UnitPrice = 6999, Unit = "台", StockQty = 25, Remark = "" },
            new() { Id = 12, Code = "P012", Name = "固态硬盘", Specification = "1TB/NVMe", UnitPrice = 699, Unit = "个", StockQty = 80, Remark = "" },
            new() { Id = 13, Code = "P013", Name = "内存条", Specification = "16GB/DDR5", UnitPrice = 499, Unit = "条", StockQty = 90, Remark = "" },
            new() { Id = 14, Code = "P014", Name = "显卡", Specification = "RTX 4080", UnitPrice = 8999, Unit = "块", StockQty = 15, Remark = "" },
            new() { Id = 15, Code = "P015", Name = "主板", Specification = "Z790芯片组", UnitPrice = 1999, Unit = "块", StockQty = 30, Remark = "" },
            new() { Id = 16, Code = "P016", Name = "电源", Specification = "850W/全模组", UnitPrice = 799, Unit = "个", StockQty = 40, Remark = "" },
            new() { Id = 17, Code = "P017", Name = "机箱", Specification = "中塔式", UnitPrice = 299, Unit = "个", StockQty = 50, Remark = "" },
            new() { Id = 18, Code = "P018", Name = "CPU散热器", Specification = "360水冷", UnitPrice = 599, Unit = "个", StockQty = 35, Remark = "" },
            new() { Id = 19, Code = "P019", Name = "无线网卡", Specification = "WiFi 6E", UnitPrice = 199, Unit = "个", StockQty = 60, Remark = "" },
            new() { Id = 20, Code = "P020", Name = "蓝牙适配器", Specification = "BT5.0", UnitPrice = 49, Unit = "个", StockQty = 120, Remark = "" },
            new() { Id = 21, Code = "P021", Name = "音箱", Specification = "2.1声道", UnitPrice = 299, Unit = "套", StockQty = 40, Remark = "" },
            new() { Id = 22, Code = "P022", Name = "UPS电源", Specification = "1000VA", UnitPrice = 599, Unit = "台", StockQty = 20, Remark = "" },
            new() { Id = 23, Code = "P023", Name = "投影仪", Specification = "1080P/家用", UnitPrice = 2999, Unit = "台", StockQty = 15, Remark = "" },
            new() { Id = 24, Code = "P024", Name = "打印机", Specification = "黑白激光", UnitPrice = 1299, Unit = "台", StockQty = 25, Remark = "" },
            new() { Id = 25, Code = "P025", Name = "扫描仪", Specification = "A4/平板", UnitPrice = 899, Unit = "台", StockQty = 20, Remark = "" }
        };
    }
}
