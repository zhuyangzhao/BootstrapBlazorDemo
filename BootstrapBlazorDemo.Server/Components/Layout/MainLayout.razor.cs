using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace BootstrapBlazorDemo.Server.Components.Layout;

public sealed partial class MainLayout
{
    private bool UseTabSet { get; set; } = true;

    private string Theme { get; set; } = "";

    private bool IsOpen { get; set; }

    private bool IsFixedHeader { get; set; } = true;

    private bool IsFixedTabHeader { get; set; } = true;

    private bool IsFixedFooter { get; set; } = false;

    private bool ShowFooter { get; set; } = false;

    private bool IsFullSide { get; set; } = true;

    private bool ShowTabInHeader { get; set; } = true;

    private List<MenuItem>? Menus { get; set; }

    [Inject]
    private AuthService? AuthService { get; set; }

    [Inject]
    private NavigationManager? NavManager { get; set; }

    [Inject]
    private Dispatcher? Dispatcher { get; set; }

    private string DisplayName => AuthService?.CurrentUser?.RealName ?? "未登录";
    private string UserName => AuthService?.CurrentUser?.UserName ?? "";
    private string? RoleName => AuthService?.CurrentUser?.RoleName;
    private bool IsLoggedIn => AuthService?.IsAuthenticated ?? false;

    protected override void OnInitialized()
    {
        base.OnInitialized();
        Menus = GetIconSideMenuItems();

        if (AuthService != null)
        {
            AuthService.OnLoginStateChanged += OnLoginStateChanged;
        }
    }

    private async void OnLoginStateChanged()
    {
        if (Dispatcher != null)
        {
            await Dispatcher.InvokeAsync(() => StateHasChanged());
        }
        else
        {
            StateHasChanged();
        }
    }

    private async Task OnLogout()
    {
        AuthService?.Logout();
        if (NavManager != null)
        {
            await Task.Delay(100);
            NavManager.NavigateTo("/login", true);
        }
    }

    private static List<MenuItem> GetIconSideMenuItems()
    {
        var menus = new List<MenuItem>
        {
            new() { Text = "工作台", Icon = "fa-solid fa-fw fa-home", Url = "/" , Match = NavLinkMatch.All},
            new() 
            { 
                Text = "系统管理", 
                Icon = "fa-solid fa-fw fa-cog",
                Items = new List<MenuItem>
                {
                    new() { Text = "用户管理", Icon = "fa-solid fa-fw fa-user", Url = "/sys/users" },
                    new() { Text = "角色管理", Icon = "fa-solid fa-fw fa-users", Url = "/sys/roles" },
                    new() { Text = "系统配置", Icon = "fa-solid fa-fw fa-cogs", Url = "/sys/config" }
                }
            },
            new() 
            { 
                Text = "基础档案", 
                Icon = "fa-solid fa-fw fa-folder",
                Items = new List<MenuItem>
                {
                    new() { Text = "商品管理", Icon = "fa-solid fa-fw fa-box", Url = "/base/products" },
                    new() { Text = "客户管理", Icon = "fa-solid fa-fw fa-building", Url = "/base/customers" },
                    new() { Text = "供应商管理", Icon = "fa-solid fa-fw fa-truck", Url = "/base/suppliers" }
                }
            },
            new() 
            { 
                Text = "销售管理", 
                Icon = "fa-solid fa-fw fa-shopping-cart",
                Items = new List<MenuItem>
                {
                    new() { Text = "订单管理", Icon = "fa-solid fa-fw fa-file-text", Url = "/orders" }
                }
            }
        };

        return menus;
    }

    private Task OnSideChanged(bool v)
    {
        IsFullSide = v;
        StateHasChanged();
        return Task.CompletedTask;
    }
}
