using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Roles : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 10, 20, 30 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    private List<SysRole> RoleList { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (fsql == null) return;
        RoleList = await fsql.Select<SysRole>().ToListAsync();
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
            await fsql!.Insert(item).ExecuteAffrowsAsync();
        }
        else
        {
            await fsql!.Update<SysRole>().SetSource(item).ExecuteAffrowsAsync();
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(SysRole item)
    {
        await fsql!.Delete<SysRole>().Where(r => r.Id == item.Id).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }
}