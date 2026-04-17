using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysRoleRepository
{
    Task<List<SysRole>> GetAllAsync();
    Task<SysRole> InsertAsync(SysRole entity);
    Task<bool> UpdateAsync(SysRole entity);
    Task<bool> DeleteAsync(int id);
    Task<List<int>> GetMenuIdsAsync(int roleId);
    Task SetMenusAsync(int roleId, List<int> menuIds);
}

public class SysRoleRepository : Repository<SysRole>, ISysRoleRepository
{
    public SysRoleRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<SysRole>> GetAllAsync()
    {
        return _fsql.Select<SysRole>().ToListAsync();
    }

    public override Task<SysRole> InsertAsync(SysRole entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysRole entity)
    {
        return Task.FromResult(_fsql.Update<SysRole>().SetSource(entity).ExecuteAffrows() > 0);
    }

    public Task<List<int>> GetMenuIdsAsync(int roleId)
    {
        return _fsql.Select<SysRoleMenu>()
            .Where(r => r.RoleId == roleId)
            .ToListAsync()
            .ContinueWith(t => t.Result.Select(r => r.MenuId).ToList());
    }

    public async Task SetMenusAsync(int roleId, List<int> menuIds)
    {
        await _fsql.Delete<SysRoleMenu>()
            .Where(r => r.RoleId == roleId)
            .ExecuteAffrowsAsync();

        if (menuIds?.Any() == true)
        {
            var roleMenus = menuIds.Select(menuId => new SysRoleMenu
            {
                RoleId = roleId,
                MenuId = menuId
            }).ToList();
            await _fsql.Insert<SysRoleMenu>().AppendData(roleMenus).ExecuteAffrowsAsync();
        }
    }
}