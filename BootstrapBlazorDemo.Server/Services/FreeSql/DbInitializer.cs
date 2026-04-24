using FreeSql;
using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Services.FreeSql;

public class DbInitializer
{
    private readonly IFreeSql _fsql;

    public DbInitializer(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    public async Task InitializeAsync()
    {
        _fsql.CodeFirst.SyncStructure<SysRole>();
        _fsql.CodeFirst.SyncStructure<SysUser>();
        _fsql.CodeFirst.SyncStructure<Customer>();
        _fsql.CodeFirst.SyncStructure<Supplier>();
        _fsql.CodeFirst.SyncStructure<Product>();
        _fsql.CodeFirst.SyncStructure<SysEnumType>();
        _fsql.CodeFirst.SyncStructure<SysEnumItem>();
        _fsql.CodeFirst.SyncStructure<SysConfig>();
        _fsql.CodeFirst.SyncStructure<SysLog>();
        _fsql.CodeFirst.SyncStructure<SysMenu>();
        _fsql.CodeFirst.SyncStructure<SysRoleMenu>();
        _fsql.CodeFirst.SyncStructure<SysNotification>();
        _fsql.CodeFirst.SyncStructure<SysTask>();
        _fsql.CodeFirst.SyncStructure<SysTaskLog>();

        await SeedDataAsync();
        await MigratePermissionsAsync();
    }

    private async Task SeedDataAsync()
    {
        var roleCount = await _fsql.Select<SysRole>().CountAsync();
        if (roleCount == 0)
        {
            var roles = new List<SysRole>
            {
                new() { RoleName = "系统管理员", RoleCode = "Admin", Permissions = "*", Remark = "系统管理员角色", CreateTime = DateTime.Now, IsSystem = true },
                new() { RoleName = "销售经理", RoleCode = "SalesManager", Permissions = "Sales,Order,Customer", Remark = "销售经理角色", CreateTime = DateTime.Now, IsSystem = false },
                new() { RoleName = "库管", RoleCode = "Warehouse", Permissions = "Product,Stock", Remark = "库管角色", CreateTime = DateTime.Now, IsSystem = false }
            };
            await _fsql.Insert<SysRole>().AppendData(roles).ExecuteAffrowsAsync();
        }

        var userCount = await _fsql.Select<SysUser>().CountAsync();
        if (userCount == 0)
        {
            var adminRole = await _fsql.Select<SysRole>().Where(r => r.RoleCode == "Admin").FirstAsync();
            var salesRole = await _fsql.Select<SysRole>().Where(r => r.RoleCode == "SalesManager").FirstAsync();
            
            var users = new List<SysUser>
            {
                new() { UserName = "admin", RealName = "管理员", Password = "123456", RoleId = adminRole?.Id ?? 1, RoleName = "系统管理员", Email = "admin@example.com", Phone = "13800138000", Status = "启用", CreateTime = DateTime.Now },
                new() { UserName = "sales", RealName = "张三", Password = "123456", RoleId = salesRole?.Id ?? 2, RoleName = "销售经理", Email = "sales@example.com", Phone = "13800138001", Status = "启用", CreateTime = DateTime.Now }
            };
            await _fsql.Insert<SysUser>().AppendData(users).ExecuteAffrowsAsync();
        }

        var customerCount = await _fsql.Select<Customer>().CountAsync();
        if (customerCount == 0)
        {
            var customers = new List<Customer>
            {
                new() { Code = "C001", Name = "测试客户A", Contact = "李四", Phone = "010-12345678", Email = "clienta@example.com", Address = "北京市朝阳区", Category = "重点客户", CreditLevel = "A级", Status = "正常", Remark = "", CreateTime = DateTime.Now },
                new() { Code = "C002", Name = "测试客户B", Contact = "王五", Phone = "010-23456789", Email = "clientb@example.com", Address = "上海市浦东新区", Category = "普通客户", CreditLevel = "B级", Status = "正常", Remark = "", CreateTime = DateTime.Now }
            };
            await _fsql.Insert<Customer>().AppendData(customers).ExecuteAffrowsAsync();
        }

        var supplierCount = await _fsql.Select<Supplier>().CountAsync();
        if (supplierCount == 0)
        {
            var suppliers = new List<Supplier>
            {
                new() { Code = "S001", Name = "测试供应商A", Contact = "赵六", Phone = "021-12345678", Email = "suppliera@example.com", Address = "广州市天河区", Category = "战略供应商", CreditLevel = "A级", Status = "正常", Remark = "", CreateTime = DateTime.Now },
                new() { Code = "S002", Name = "测试供应商B", Contact = "钱七", Phone = "021-23456789", Email = "supplierb@example.com", Address = "深圳市南山区", Category = "普通供应商", CreditLevel = "B级", Status = "正常", Remark = "", CreateTime = DateTime.Now }
            };
            await _fsql.Insert<Supplier>().AppendData(suppliers).ExecuteAffrowsAsync();
        }

        var productCount = await _fsql.Select<Product>().CountAsync();
        if (productCount == 0)
        {
            var products = new List<Product>
            {
                new() { Code = "P001", Name = "产品A", Specification = "规格A", UnitPrice = 100, Unit = "个", StockQty = 1000, Remark = "" },
                new() { Code = "P002", Name = "产品B", Specification = "规格B", UnitPrice = 200, Unit = "个", StockQty = 500, Remark = "" },
                new() { Code = "P003", Name = "产品C", Specification = "规格C", UnitPrice = 300, Unit = "个", StockQty = 200, Remark = "" }
            };
            await _fsql.Insert<Product>().AppendData(products).ExecuteAffrowsAsync();
        }

        var enumTypeCount = await _fsql.Select<SysEnumType>().CountAsync();
        if (enumTypeCount == 0)
        {
            var logCategory = new SysEnumType { Name = "日志分类", Description = "系统日志分类", IsSystem = true, CreateTime = DateTime.Now };
            var orderStatus = new SysEnumType { Name = "订单状态", Description = "销售订单状态", IsSystem = true, CreateTime = DateTime.Now };
            var creditLevel = new SysEnumType { Name = "信用等级", Description = "信用等级", IsSystem = true, CreateTime = DateTime.Now };
            var shippingMethod = new SysEnumType { Name = "运输方式", Description = "运输方式", IsSystem = true, CreateTime = DateTime.Now };
            
            var types = new[] { logCategory, orderStatus, creditLevel, shippingMethod };
            await _fsql.Insert<SysEnumType>().AppendData(types).ExecuteAffrowsAsync();

            var logItems = new List<SysEnumItem>
            {
                new() { EnumTypeId = logCategory.Id, Name = "HTTP请求", Value = "Request", Sort = 1, CreateTime = DateTime.Now },
                new() { EnumTypeId = logCategory.Id, Name = "业务操作", Value = "Business", Sort = 2, CreateTime = DateTime.Now },
                new() { EnumTypeId = logCategory.Id, Name = "系统日志", Value = "System", Sort = 3, CreateTime = DateTime.Now },
                new() { EnumTypeId = logCategory.Id, Name = "安全审计", Value = "Security", Sort = 4, CreateTime = DateTime.Now }
            };
            await _fsql.Insert<SysEnumItem>().AppendData(logItems).ExecuteAffrowsAsync();

            var items = new List<SysEnumItem>
            {
                new() { EnumTypeId = orderStatus.Id, Name = "待审核", Value = "Pending", Sort = 1, CreateTime = DateTime.Now },
                new() { EnumTypeId = orderStatus.Id, Name = "已审核", Value = "Approved", Sort = 2, CreateTime = DateTime.Now },
                new() { EnumTypeId = orderStatus.Id, Name = "已发货", Value = "Shipped", Sort = 3, CreateTime = DateTime.Now },
                new() { EnumTypeId = orderStatus.Id, Name = "已完成", Value = "Completed", Sort = 4, CreateTime = DateTime.Now },
                new() { EnumTypeId = orderStatus.Id, Name = "已取消", Value = "Cancelled", Sort = 5, CreateTime = DateTime.Now },
                
                new() { EnumTypeId = creditLevel.Id, Name = "A级", Value = "A", Sort = 1, CreateTime = DateTime.Now },
                new() { EnumTypeId = creditLevel.Id, Name = "B级", Value = "B", Sort = 2, CreateTime = DateTime.Now },
                new() { EnumTypeId = creditLevel.Id, Name = "C级", Value = "C", Sort = 3, CreateTime = DateTime.Now },
                
                new() { EnumTypeId = shippingMethod.Id, Name = "快递", Value = "Express", Sort = 1, CreateTime = DateTime.Now },
                new() { EnumTypeId = shippingMethod.Id, Name = "物流", Value = "Logistics", Sort = 2, CreateTime = DateTime.Now },
                new() { EnumTypeId = shippingMethod.Id, Name = "送货上门", Value = "Delivery", Sort = 3, CreateTime = DateTime.Now },
                new() { EnumTypeId = shippingMethod.Id, Name = "自提", Value = "SelfPickup", Sort = 4, CreateTime = DateTime.Now }
            };
            await _fsql.Insert<SysEnumItem>().AppendData(items).ExecuteAffrowsAsync();
        }

        var configCount = await _fsql.Select<SysConfig>().CountAsync();
        if (configCount == 0)
        {
            var configs = new List<SysConfig>
            {
                new() { Name = "LogRetentionDays", Value = "30", Description = "日志保留天数", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "EnableRequestLog", Value = "true", Description = "启用请求日志", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "LogLevel", Value = "Info", Description = "日志级别(Error/Warning/Info)", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "MaxUploadSize", Value = "10485760", Description = "最大上传文件大小(字节)", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "BackupPath", Value = "Backup", Description = "数据库备份存放路径", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "CompanyName", Value = "Bootstrap Blazor Demo", Description = "公司名称", Category = "系统参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "TaxRate", Value = "0.13", Description = "默认税率", Category = "业务参数", IsSystem = true, CreateTime = DateTime.Now },
                new() { Name = "Currency", Value = "CNY", Description = "默认货币", Category = "业务参数", IsSystem = true, CreateTime = DateTime.Now }
            };
            await _fsql.Insert<SysConfig>().AppendData(configs).ExecuteAffrowsAsync();
        }
        else
        {
            var logLevelConfig = await _fsql.Select<SysConfig>().Where(c => c.Name == "LogLevel").FirstAsync();
            if (logLevelConfig == null)
            {
                await _fsql.Insert(new SysConfig
                {
                    Name = "LogLevel",
                    Value = "Info",
                    Description = "日志级别(Error/Warning/Info)",
                    Category = "系统参数",
                    IsSystem = true,
                    CreateTime = DateTime.Now
                }).ExecuteAffrowsAsync();
            }
        }

        var taskCount = await _fsql.Select<SysTask>().CountAsync();
        if (taskCount == 0)
        {
            var tasks = new List<SysTask>
            {
                new()
                {
                    Name = "日志清理",
                    Description = "清理过期系统日志",
                    TriggerType = TriggerType.Cron,
                    Trigger = "0 2 * * *",
                    TaskType = TaskType.LogCleanup,
                    TaskParams = "{}",
                    RetryCount = 0,
                    RetryInterval = 300,
                    Timeout = 1800,
                    IsEnabled = false,
                    CreateTime = DateTime.Now
                },
                new()
                {
                    Name = "数据库备份",
                    Description = "备份数据库文件",
                    TriggerType = TriggerType.Cron,
                    Trigger = "0 3 * * *",
                    TaskType = TaskType.DatabaseBackup,
                    TaskParams = "{}",
                    RetryCount = 3,
                    RetryInterval = 300,
                    Timeout = 3600,
                    IsEnabled = false,
                    CreateTime = DateTime.Now
                }
            };
            await _fsql.Insert<SysTask>().AppendData(tasks).ExecuteAffrowsAsync();
        }

        var menuCount = await _fsql.Select<SysMenu>().CountAsync();
        if (menuCount == 0)
        {
            var menus = new List<SysMenu>
            {
                new() { Id = 1, ParentId = 0, Text = "工作台", Icon = "fa-solid fa-fw fa-home", Url = "/home", Sort = 1, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 2, ParentId = 0, Text = "系统管理", Icon = "fa-solid fa-fw fa-cog", Url = "", Sort = 2, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 3, ParentId = 2, Text = "用户管理", Icon = "fa-solid fa-fw fa-user", Url = "/sys/users", Sort = 1, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 4, ParentId = 2, Text = "角色管理", Icon = "fa-solid fa-fw fa-users", Url = "/sys/roles", Sort = 2, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 5, ParentId = 2, Text = "菜单管理", Icon = "fa-solid fa-fw fa-bars", Url = "/sys/menus", Sort = 3, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 6, ParentId = 2, Text = "枚举档案", Icon = "fa-solid fa-fw fa-list-alt", Url = "/sys/enums", Sort = 4, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 7, ParentId = 2, Text = "系统参数", Icon = "fa-solid fa-fw fa-cogs", Url = "/sys/config", Sort = 5, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 8, ParentId = 2, Text = "日志管理", Icon = "fa-solid fa-fw fa-file", Url = "/sys/logs", Sort = 6, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 9, ParentId = 0, Text = "定时任务", Icon = "fa-solid fa-fw fa-clock", Url = "", Sort = 3, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 10, ParentId = 9, Text = "任务管理", Icon = "fa-solid fa-fw fa-list", Url = "/tasks", Sort = 1, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 11, ParentId = 9, Text = "任务日志", Icon = "fa-solid fa-fw fa-file-text", Url = "/tasks/logs", Sort = 2, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 12, ParentId = 9, Text = "插件管理", Icon = "fa-solid fa-fw fa-plug", Url = "/tasks/plugins", Sort = 3, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 13, ParentId = 0, Text = "基础档案", Icon = "fa-solid fa-fw fa-folder", Url = "", Sort = 4, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 14, ParentId = 13, Text = "商品管理", Icon = "fa-solid fa-fw fa-box", Url = "/base/products", Sort = 1, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 15, ParentId = 13, Text = "客户管理", Icon = "fa-solid fa-fw fa-building", Url = "/base/customers", Sort = 2, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 16, ParentId = 13, Text = "供应商管理", Icon = "fa-solid fa-fw fa-truck", Url = "/base/suppliers", Sort = 3, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 17, ParentId = 0, Text = "销售管理", Icon = "fa-solid fa-fw fa-shopping-cart", Url = "", Sort = 5, IsVisible = true, CreateTime = DateTime.Now },
                new() { Id = 18, ParentId = 17, Text = "订单管理", Icon = "fa-solid fa-fw fa-file-text", Url = "/orders", Sort = 1, IsVisible = true, CreateTime = DateTime.Now }
            };
            await _fsql.Insert<SysMenu>().AppendData(menus).ExecuteAffrowsAsync();
        }
        else
        {
            var icons = new Dictionary<string, string>
            {
                { "工作台", "fa-solid fa-fw fa-home" },
                { "系统管理", "fa-solid fa-fw fa-cog" },
                { "用户管理", "fa-solid fa-fw fa-user" },
                { "角色管理", "fa-solid fa-fw fa-users" },
                { "菜单管理", "fa-solid fa-fw fa-bars" },
                { "枚举档案", "fa-solid fa-fw fa-list-alt" },
                { "系统参数", "fa-solid fa-fw fa-cogs" },
                { "日志管理", "fa-solid fa-fw fa-file" },
                { "定时任务", "fa-solid fa-fw fa-clock" },
                { "任务管理", "fa-solid fa-fw fa-list" },
                { "任务日志", "fa-solid fa-fw fa-file-text" },
                { "插件管理", "fa-solid fa-fw fa-plug" },
                { "个人中心", "fa-solid fa-fw fa-user" },
                { "系统设置", "fa-solid fa-fw fa-wrench" },
                { "通知管理", "fa-solid fa-fw fa-bell" },
                { "基础档案", "fa-solid fa-fw fa-folder" },
                { "商品管理", "fa-solid fa-fw fa-box" },
                { "客户管理", "fa-solid fa-fw fa-building" },
                { "供应商管理", "fa-solid fa-fw fa-truck" },
                { "销售管理", "fa-solid fa-fw fa-shopping-cart" },
                { "订单管理", "fa-solid fa-fw fa-file-text" }
            };

            // 添加缺失的菜单
            var newMenus = new List<SysMenu>
            {
                new() { ParentId = 2, Text = "个人中心", Icon = "fa-solid fa-fw fa-user", Url = "/sys/profile", Sort = 8, CreateTime = DateTime.Now },
                new() { ParentId = 2, Text = "系统设置", Icon = "fa-solid fa-fw fa-wrench", Url = "/sys/settings", Sort = 9, CreateTime = DateTime.Now },
                new() { ParentId = 2, Text = "通知管理", Icon = "fa-solid fa-fw fa-bell", Url = "/sys/notifications", Sort = 10, CreateTime = DateTime.Now },
                new() { Id = 100, ParentId = 0, Text = "定时任务", Icon = "fa-solid fa-fw fa-clock", Url = "", Sort = 3, CreateTime = DateTime.Now },
                new() { Id = 101, ParentId = 100, Text = "任务管理", Icon = "fa-solid fa-fw fa-list", Url = "/tasks", Sort = 1, CreateTime = DateTime.Now },
                new() { Id = 102, ParentId = 100, Text = "任务日志", Icon = "fa-solid fa-fw fa-file-text", Url = "/tasks/logs", Sort = 2, CreateTime = DateTime.Now },
                new() { Id = 103, ParentId = 100, Text = "插件管理", Icon = "fa-solid fa-fw fa-plug", Url = "/tasks/plugins", Sort = 3, CreateTime = DateTime.Now }
            };
            foreach (var menu in newMenus)
            {
                var exists = await _fsql.Select<SysMenu>().Where(m => m.Text == menu.Text).FirstAsync();
                if (exists == null)
                {
                    await _fsql.Insert(menu).ExecuteAffrowsAsync();
                }
            }

            foreach (var kvp in icons)
            {
                await _fsql.Update<SysMenu>()
                    .Where(m => m.Text == kvp.Key)
                    .Set(m => m.Icon, kvp.Value)
                    .ExecuteAffrowsAsync();
            }
        }
    }

    private async Task MigratePermissionsAsync()
    {
        var hasData = await _fsql.Select<SysRoleMenu>().AnyAsync();
        if (hasData) return;

        var roles = await _fsql.Select<SysRole>().ToListAsync();
        var menus = await _fsql.Select<SysMenu>().ToListAsync();

        foreach (var role in roles)
        {
            if (string.IsNullOrEmpty(role.Permissions) || role.Permissions == "*")
            {
                continue;
            }

            var menuCodes = role.Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var roleMenus = new List<SysRoleMenu>();

            foreach (var code in menuCodes)
            {
                var menu = menus.FirstOrDefault(m => 
                    m.Text.Contains(code, StringComparison.OrdinalIgnoreCase) ||
                    m.Url?.Contains(code, StringComparison.OrdinalIgnoreCase) == true);
                if (menu != null)
                {
                    roleMenus.Add(new SysRoleMenu { RoleId = role.Id, MenuId = menu.Id });
                }
            }

            if (roleMenus.Any())
            {
                await _fsql.Insert<SysRoleMenu>().AppendData(roleMenus).ExecuteAffrowsAsync();
            }
        }
    }
}
