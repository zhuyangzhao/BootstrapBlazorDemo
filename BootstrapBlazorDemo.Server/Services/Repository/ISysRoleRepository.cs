using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysRoleRepository
{
    Task<List<SysRole>> GetAllAsync();
    Task<SysRole> InsertAsync(SysRole entity);
    Task<bool> UpdateAsync(SysRole entity);
    Task<bool> DeleteAsync(int id);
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
}