using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Users : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    private List<SysUser> UserList { get; set; } = new();
    private List<SysRole> RoleList { get; set; } = new();

    private IEnumerable<SelectedItem> RoleItems => RoleList.Select(r => new SelectedItem(r.Id.ToString(), r.RoleName));

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (fsql == null) return;
        UserList = await fsql.Select<SysUser>().ToListAsync();
        RoleList = await fsql.Select<SysRole>().ToListAsync();
    }

    private void AddUser()
    {
        var newUser = new SysUser
        {
            UserName = "newuser",
            RealName = "新用户",
            Password = "123456",
            RoleId = RoleList.FirstOrDefault()?.Id ?? 1,
            RoleName = RoleList.FirstOrDefault()?.RoleName,
            Email = "",
            Phone = "",
            Status = "启用",
            CreateTime = DateTime.Now
        };
        UserList.Insert(0, newUser);
    }

    private async Task OnSave(SysUser item, ItemChangedType type)
    {
        if (type == ItemChangedType.Add)
        {
            await fsql!.Insert(item).ExecuteAffrowsAsync();
        }
        else
        {
            var role = RoleList.FirstOrDefault(r => r.Id == item.RoleId);
            item.RoleName = role?.RoleName;
            await fsql!.Update<SysUser>().SetSource(item).ExecuteAffrowsAsync();
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(SysUser item)
    {
        await fsql!.Delete<SysUser>().Where(u => u.Id == item.Id).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }
}