using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Users : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private ISysUserRepository? UserRepo { get; set; }

    [Inject]
    private ISysRoleRepository? RoleRepo { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    private List<SysRole> RoleList { get; set; } = new();
    private List<SysUser> AllUserList { get; set; } = new();

    private IEnumerable<SelectedItem> RoleItems => RoleList.Select(r => new SelectedItem(r.Id.ToString(), r.RoleName));

    protected override async Task OnInitializedAsync()
    {
        if (RoleRepo != null)
        {
            RoleList = await RoleRepo.GetAllAsync();
        }
    }

    private async Task<QueryData<SysUser>> OnQueryAsync(QueryPageOptions options)
    {
        if (RoleRepo != null)
        {
            RoleList = await RoleRepo.GetAllAsync();
        }

        if (UserRepo == null)
        {
            return new QueryData<SysUser>();
        }

        AllUserList = await UserRepo.GetAllAsync();

        var total = AllUserList.Count;
        var items = AllUserList.Skip(options.StartIndex).Take(options.PageItems).ToList();

        return new QueryData<SysUser>
        {
            Items = items,
            TotalCount = total,
            IsSorted = false,
            IsFiltered = false,
            IsSearch = false
        };
    }

    private async Task<bool> OnSaveAsync(SysUser item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await UserRepo!.InsertAsync(item);
            }
            else
            {
                var role = RoleList.FirstOrDefault(r => r.Id == item.RoleId);
                item.RoleName = role?.RoleName;
                await UserRepo!.UpdateAsync(item);
            }
            RoleList = await RoleRepo!.GetAllAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task<bool> OnDelete(IEnumerable<SysUser> items)
    {
        foreach (var item in items)
        {
            if (item.IsAdmin())
            {
                await Toast!.Show(new ToastOption { Category = ToastCategory.Warning, Title = "提示", Content = $"用户 '{item.UserName}' 是管理员，不能删除" });
                return false;
            }
        }
        foreach (var item in items)
        {
            await UserRepo!.DeleteAsync(item.Id);
        }
        return true;
    }
}