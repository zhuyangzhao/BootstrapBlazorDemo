using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Roles : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 10, 20, 30 };

    [Inject]
    private ISysRoleRepository? RoleRepo { get; set; }

    [Inject]
    private ISysMenuRepository? MenuRepo { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    [Inject]
    private DialogService? Dialog { get; set; }

    private List<SysRole> AllRoleList { get; set; } = new();

    private async Task<QueryData<SysRole>> OnQueryAsync(QueryPageOptions options)
    {
        if (RoleRepo == null)
        {
            return new QueryData<SysRole>();
        }

        AllRoleList = await RoleRepo.GetAllAsync();

        var total = AllRoleList.Count;
        var items = AllRoleList.Skip(options.StartIndex).Take(options.PageItems).ToList();

        return new QueryData<SysRole>
        {
            Items = items,
            TotalCount = total,
            IsSorted = false,
            IsFiltered = false,
            IsSearch = false
        };
    }

    private async Task<bool> OnSaveAsync(SysRole item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await RoleRepo!.InsertAsync(item);
            }
            else
            {
                await RoleRepo!.UpdateAsync(item);
            }
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task<bool> OnDelete(IEnumerable<SysRole> items)
    {
        foreach (var item in items)
        {
            if (item.IsSystem)
            {
                await Toast!.Show(new ToastOption { Category = ToastCategory.Warning, Title = "提示", Content = $"角色 '{item.RoleName}' 是系统角色，不能删除" });
                return false;
            }
        }
        foreach (var item in items)
        {
            await RoleRepo!.DeleteAsync(item.Id);
        }
        return true;
    }

    private async Task OnPermissionClick(IEnumerable<SysRole> selectedRows)
    {
        var role = selectedRows.FirstOrDefault();
        if (role == null) return;

        List<TreeItem> menuTreeItems;
        List<int> selectedMenuIds;

        if (MenuRepo != null && RoleRepo != null)
        {
            var allMenus = await MenuRepo.GetAllAsync();
            menuTreeItems = BuildTreeItems(allMenus, 0);
            selectedMenuIds = await RoleRepo.GetMenuIdsAsync(role.Id) ?? new List<int>();

            if (!selectedMenuIds.Any() && !string.IsNullOrEmpty(role.Permissions) && role.Permissions != "*")
            {
                selectedMenuIds = role.Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.TryParse(s.Trim(), out var id) ? id : 0)
                    .Where(id => id > 0)
                    .ToList();
            }
        }
        else
        {
            return;
        }

        var option = new DialogOption
        {
            Title = $"权限配置 - {role.RoleName}",
            Size = Size.Large,
            ShowFooter = false,
            ShowHeaderCloseButton = false
        };

        var parameters = new Dictionary<string, object?>
        {
            [nameof(PermissionTree.MenuItems)] = menuTreeItems,
            [nameof(PermissionTree.SelectedMenuIds)] = selectedMenuIds,
            [nameof(PermissionTree.OnSave)] = new Func<List<int>, Task<bool>>(async menuIds =>
            {
                if (RoleRepo != null)
                {
                    await RoleRepo.SetMenusAsync(role.Id, menuIds);
                }
                return true;
            })
        };

        option.Component = BootstrapDynamicComponent.CreateComponent<PermissionTree>(parameters);
        await Dialog!.Show(option);
    }

    private List<TreeItem> BuildTreeItems(List<SysMenu> allMenus, int parentId)
    {
        var result = new List<TreeItem>();
        var children = allMenus.Where(m => m.ParentId == parentId).OrderBy(m => m.Sort).ToList();

        foreach (var menu in children)
        {
            var item = new TreeItem
            {
                Text = menu.Text,
                Icon = menu.Icon,
                Key = menu.Id.ToString()
            };

            var subItems = BuildTreeItems(allMenus, menu.Id);
            if (subItems.Any())
            {
                item.Items = subItems;
            }

            result.Add(item);
        }

        return result;
    }
}