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

    private List<SysRole> RoleList { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (RoleRepo == null) return;
        RoleList = await RoleRepo.GetAllAsync();
    }

    private void AddRole()
    {
        var newRole = new SysRole
        {
            RoleName = "新角色",
            RoleCode = "newrole",
            Permissions = "",
            IsSystem = false,
            CreateTime = DateTime.Now
        };
        RoleList.Insert(0, newRole);
    }

    private async Task OnSave(SysRole item, ItemChangedType type)
    {
        if (type == ItemChangedType.Add)
        {
            await RoleRepo!.InsertAsync(item);
        }
        else
        {
            await RoleRepo!.UpdateAsync(item);
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(SysRole item)
    {
        await RoleRepo!.DeleteAsync(item.Id);
        await LoadDataAsync();
    }
}