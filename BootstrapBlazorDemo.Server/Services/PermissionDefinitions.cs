namespace BootstrapBlazorDemo.Server.Services;

/// <summary>
/// 权限定义辅助类
/// </summary>
public static class PermissionDefinitions
{
    /// <summary>
    /// 所有可分配的权限项
    /// </summary>
    public static List<PermissionItem> AllPermissions => new()
    {
        new() { Code = "dashboard", Name = "工作台", Category = "首页" },
        new() { Code = "users", Name = "用户管理", Category = "系统管理" },
        new() { Code = "roles", Name = "角色管理", Category = "系统管理" },
        new() { Code = "enums", Name = "枚举档案", Category = "系统管理" },
        new() { Code = "config", Name = "系统参数", Category = "系统管理" },
        new() { Code = "logs", Name = "日志管理", Category = "系统管理" },
        new() { Code = "tasks", Name = "定时任务", Category = "系统管理" },
        new() { Code = "products", Name = "商品管理", Category = "基础档案" },
        new() { Code = "customers", Name = "客户管理", Category = "基础档案" },
        new() { Code = "suppliers", Name = "供应商管理", Category = "基础档案" },
        new() { Code = "orders", Name = "订单管理", Category = "销售管理" },
    };

    /// <summary>
    /// 根据权限代码获取名称
    /// </summary>
    public static string GetPermissionName(string code)
    {
        return AllPermissions.FirstOrDefault(p => p.Code == code)?.Name ?? code;
    }

    /// <summary>
    /// 解析权限字符串为代码列表
    /// </summary>
    public static List<string> ParsePermissions(string? permissions)
    {
        if (string.IsNullOrEmpty(permissions))
            return new List<string>();
        return permissions.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    /// <summary>
    /// 将权限代码列表合并为字符串
    /// </summary>
    public static string JoinPermissions(List<string> permissions)
    {
        return string.Join(",", permissions);
    }
}

/// <summary>
/// 权限项
/// </summary>
public class PermissionItem
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
}