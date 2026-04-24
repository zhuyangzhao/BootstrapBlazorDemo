// Copyright (c) 2024 BootstrapBlazorDemo
// Licensed under the MIT License

using System.Security.Claims;
using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Layout;

public partial class MainLayout : IDisposable
{
    private List<MenuItem>? _menus;

    [Inject]
    private AuthenticationStateProvider? AuthenticationStateProvider { get; set; }

    [Inject]
    private NavigationManager? NavigationManager { get; set; }

    [Inject]
    private IJSRuntime? JSRuntime { get; set; }

    [Inject]
    private ISysMenuRepository? MenuRepo { get; set; }

    public string UserName { get; set; } = "";
    public string DisplayName { get; set; } = "未登录";

    protected override async Task OnInitializedAsync()
    {
        if (MenuRepo != null)
        {
            var sysMenus = await MenuRepo.GetAllAsync();
            _menus = BuildMenuTree(sysMenus, 0);
        }

        try
        {
            var state = await AuthenticationStateProvider!.GetAuthenticationStateAsync();
            var user = state.User;
            if (user.Identity?.IsAuthenticated ?? false)
            {
                UserName = user.Identity.Name ?? "";
                DisplayName = user.FindFirst(ClaimTypes.GivenName)?.Value ?? UserName;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Auth Error: {ex.Message}");
        }

        NavigationManager.LocationChanged += OnLocationChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        UpdateMenuActiveState(e.Location);
    }

    private void UpdateMenuActiveState(string url)
    {
        if (_menus == null) return;

        var hasActiveUrl = !string.IsNullOrEmpty(url) && url != "/";
        foreach (var menu in _menus)
        {
            if (string.IsNullOrEmpty(menu.Url))
            {
                menu.IsActive = false;
            }
            else if (hasActiveUrl)
            {
                menu.IsActive = url.StartsWith(menu.Url, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                menu.IsActive = false;
            }
        }

        StateHasChanged();
    }

    public Task OnUpdateAsync(string key)
    {
        return Task.CompletedTask;
    }

    public async Task OnLogout()
    {
        await JSRuntime!.InvokeVoidAsync("eval", "fetch('/api/auth/logout', { method: 'POST' })");
        UserName = "";
        DisplayName = "未登录";
        NavigationManager!.NavigateTo("/login", true);
    }

    private static List<MenuItem> BuildMenuTree(List<SysMenu> allMenus, int parentId)
    {
        var result = new List<MenuItem>();
        var children = allMenus.Where(m => m.ParentId == parentId && m.IsVisible).OrderBy(m => m.Sort).ToList();

        foreach (var menu in children)
        {
            var item = new MenuItem
            {
                Text = menu.Text,
                Icon = menu.Icon,
                Url = menu.Url,
                Match = string.IsNullOrEmpty(menu.Url) ? NavLinkMatch.All : NavLinkMatch.Prefix
            };

            var subMenus = BuildMenuTree(allMenus, menu.Id);
            if (subMenus.Any())
            {
                item.Items = subMenus;
            }

            result.Add(item);
        }

        return result;
    }

    public List<MenuItem>? Menus => _menus;

    private void Dispose(bool disposing)
    {
        if (disposing)
        {
            NavigationManager.LocationChanged -= OnLocationChanged;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}