using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysMenuRepository
{
    Task<List<SysMenu>> GetAllAsync();
    Task<List<SysMenu>> GetTreeAsync();
    Task<SysMenu> InsertAsync(SysMenu entity);
    Task<bool> UpdateAsync(SysMenu entity);
    Task<bool> DeleteAsync(int id);
}

public class SysMenuRepository : Repository<SysMenu>, ISysMenuRepository
{
    public SysMenuRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<SysMenu>> GetAllAsync()
    {
        return _fsql.Select<SysMenu>().OrderBy(m => m.Sort).ToListAsync();
    }

    public async Task<List<SysMenu>> GetTreeAsync()
    {
        var allMenus = await GetAllAsync();
        return BuildTree(allMenus, 0);
    }

    private List<SysMenu> BuildTree(List<SysMenu> allMenus, int parentId)
    {
        return allMenus
            .Where(m => m.ParentId == parentId)
            .OrderBy(m => m.Sort)
            .ToList();
    }

    public override Task<SysMenu> InsertAsync(SysMenu entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysMenu entity)
    {
        return Task.FromResult(_fsql.Update<SysMenu>().SetSource(entity).ExecuteAffrows() > 0);
    }
}