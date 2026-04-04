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
            new() { Id = 10, Code = "P010", Name = "路由器", Specification = "WiFi6/双频", UnitPrice = 299, Unit = "台", StockQty = 45, Remark = "" }
        };
    }
}