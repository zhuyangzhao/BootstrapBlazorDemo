using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Data;

public static class RoleData
{
    private const string AllPermissions = "order_view,order_create,order_edit,order_delete,product_view,product_create,product_edit,product_delete,customer_view,customer_create,customer_edit,customer_delete,user_view,user_create,user_edit,user_delete,role_view,role_create,role_edit,role_delete";

    public static List<SysRole> GetDemoData()
    {
        return new List<SysRole>
        {
            new() 
            { 
                Id = 1, 
                RoleName = "管理员", 
                RoleCode = "admin", 
                Permissions = AllPermissions,
                Remark = "系统管理员，拥有所有权限",
                IsSystem = true,
                CreateTime = DateTime.Now.AddYears(-1)
            },
            new() 
            { 
                Id = 2, 
                RoleName = "销售员", 
                RoleCode = "sales", 
                Permissions = "order_view,order_create,order_edit,customer_view",
                Remark = "负责订单管理和客户管理",
                CreateTime = DateTime.Now.AddMonths(-6)
            },
            new() 
            { 
                Id = 3, 
                RoleName = "仓库员", 
                RoleCode = "warehouse", 
                Permissions = "product_view,product_edit",
                Remark = "负责商品库存管理",
                CreateTime = DateTime.Now.AddMonths(-3)
            },
            new() 
            { 
                Id = 4, 
                RoleName = "财务", 
                RoleCode = "finance", 
                Permissions = "order_view,order_edit",
                Remark = "负责订单审核和收款",
                CreateTime = DateTime.Now.AddMonths(-2)
            },
            new() 
            { 
                Id = 5, 
                RoleName = "普通用户", 
                RoleCode = "user", 
                Permissions = "order_view,product_view,customer_view",
                Remark = "基础查看权限",
                CreateTime = DateTime.Now.AddMonths(-1)
            }
        };
    }

    public static string[] AllPermissionItems => new[]
    {
        "order_view-订单查看",
        "order_create-订单创建",
        "order_edit-订单编辑",
        "order_delete-订单删除",
        "product_view-商品查看",
        "product_create-商品创建",
        "product_edit-商品编辑",
        "product_delete-商品删除",
        "customer_view-客户查看",
        "customer_create-客户创建",
        "customer_edit-客户编辑",
        "customer_delete-客户删除",
        "user_view-用户查看",
        "user_create-用户创建",
        "user_edit-用户编辑",
        "user_delete-用户删除",
        "role_view-角色查看",
        "role_create-角色创建",
        "role_edit-角色编辑",
        "role_delete-角色删除"
    };
}
