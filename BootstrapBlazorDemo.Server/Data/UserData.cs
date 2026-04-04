using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class UserData
{
    public static List<SysUser> GetDemoData()
    {
        return new List<SysUser>
        {
            new() { Id = 1, UserName = "admin", RealName = "系统管理员", Password = "123456", RoleId = 1, Email = "admin@company.com", Phone = "13800000000", Status = "启用", CreateTime = DateTime.Now.AddYears(-1) },
            new() { Id = 2, UserName = "zhangsan", RealName = "张三", Password = "123456", RoleId = 2, Email = "zhangsan@company.com", Phone = "13800000001", Status = "启用", CreateTime = DateTime.Now.AddMonths(-6) },
            new() { Id = 3, UserName = "lisi", RealName = "李四", Password = "123456", RoleId = 2, Email = "lisi@company.com", Phone = "13800000002", Status = "启用", CreateTime = DateTime.Now.AddMonths(-5) },
            new() { Id = 4, UserName = "wangwu", RealName = "王五", Password = "123456", RoleId = 3, Email = "wangwu@company.com", Phone = "13800000003", Status = "启用", CreateTime = DateTime.Now.AddMonths(-4) },
            new() { Id = 5, UserName = "zhaoliu", RealName = "赵六", Password = "123456", RoleId = 4, Email = "zhaoliu@company.com", Phone = "13800000004", Status = "启用", CreateTime = DateTime.Now.AddMonths(-3) },
            new() { Id = 6, UserName = "sunqi", RealName = "孙七", Password = "123456", RoleId = 5, Email = "sunqi@company.com", Phone = "13800000005", Status = "启用", CreateTime = DateTime.Now.AddMonths(-2) },
            new() { Id = 7, UserName = "zhouba", RealName = "周八", Password = "123456", RoleId = 2, Email = "zhouba@company.com", Phone = "13800000006", Status = "启用", CreateTime = DateTime.Now.AddMonths(-2) },
            new() { Id = 8, UserName = "wujiu", RealName = "吴九", Password = "123456", RoleId = 3, Email = "wujiu@company.com", Phone = "13800000007", Status = "禁用", CreateTime = DateTime.Now.AddMonths(-1) },
            new() { Id = 9, UserName = "zhengshi", RealName = "郑十", Password = "123456", RoleId = 4, Email = "zhengshi@company.com", Phone = "13800000008", Status = "启用", CreateTime = DateTime.Now.AddDays(-20) },
            new() { Id = 10, UserName = "wangyi", RealName = "王一", Password = "123456", RoleId = 5, Email = "wangyi@company.com", Phone = "13800000009", Status = "启用", CreateTime = DateTime.Now.AddDays(-18) },
            new() { Id = 11, UserName = "zhangyi", RealName = "张一", Password = "123456", RoleId = 2, Email = "zhangyi@company.com", Phone = "13800000010", Status = "启用", CreateTime = DateTime.Now.AddDays(-15) },
            new() { Id = 12, UserName = "liuyi", RealName = "刘一", Password = "123456", RoleId = 3, Email = "liuyi@company.com", Phone = "13800000011", Status = "启用", CreateTime = DateTime.Now.AddDays(-12) },
            new() { Id = 13, UserName = "zhaoyi", RealName = "赵一", Password = "123456", RoleId = 4, Email = "zhaoyi@company.com", Phone = "13800000012", Status = "禁用", CreateTime = DateTime.Now.AddDays(-10) },
            new() { Id = 14, UserName = "wuyi", RealName = "吴一", Password = "123456", RoleId = 5, Email = "wuyi@company.com", Phone = "13800000013", Status = "启用", CreateTime = DateTime.Now.AddDays(-8) },
            new() { Id = 15, UserName = "zhengyi", RealName = "郑一", Password = "123456", RoleId = 2, Email = "zhengyi@company.com", Phone = "13800000014", Status = "启用", CreateTime = DateTime.Now.AddDays(-6) },
            new() { Id = 16, UserName = "chenyi", RealName = "陈一", Password = "123456", RoleId = 3, Email = "chenyi@company.com", Phone = "13800000015", Status = "启用", CreateTime = DateTime.Now.AddDays(-5) },
            new() { Id = 17, UserName = "yangyi", RealName = "杨一", Password = "123456", RoleId = 4, Email = "yangyi@company.com", Phone = "13800000016", Status = "启用", CreateTime = DateTime.Now.AddDays(-3) },
            new() { Id = 18, UserName = "huangyi", RealName = "黄一", Password = "123456", RoleId = 5, Email = "huangyi@company.com", Phone = "13800000017", Status = "启用", CreateTime = DateTime.Now.AddDays(-2) },
            new() { Id = 19, UserName = "zhouyi", RealName = "周一的", Password = "123456", RoleId = 2, Email = "zhouyi@company.com", Phone = "13800000018", Status = "启用", CreateTime = DateTime.Now.AddDays(-1) },
            new() { Id = 20, UserName = "wanger", RealName = "王二", Password = "123456", RoleId = 5, Email = "wanger@company.com", Phone = "13800000019", Status = "禁用", CreateTime = DateTime.Now }
        };
    }
}
