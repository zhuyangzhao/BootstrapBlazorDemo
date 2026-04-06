using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysUserRepository
{
    Task<List<SysUser>> GetAllAsync();
    Task<SysUser> InsertAsync(SysUser entity);
    Task<bool> UpdateAsync(SysUser entity);
    Task<bool> DeleteAsync(int id);
}

public class SysUserRepository : Repository<SysUser>, ISysUserRepository
{
    public SysUserRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<SysUser>> GetAllAsync()
    {
        return _fsql.Select<SysUser>().ToListAsync();
    }

    public override Task<SysUser> InsertAsync(SysUser entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysUser entity)
    {
        return Task.FromResult(_fsql.Update<SysUser>().SetSource(entity).ExecuteAffrows() > 0);
    }
}