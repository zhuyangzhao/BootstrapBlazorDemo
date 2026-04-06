using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysConfigRepository
{
    Task<QueryData<SysConfig>> GetPagedAsync(QueryPageOptions options);
    Task<SysConfig> InsertAsync(SysConfig entity);
    Task<bool> UpdateAsync(SysConfig entity);
    Task<bool> DeleteAsync(int id);
}

public class SysConfigRepository : Repository<SysConfig>, ISysConfigRepository
{
    public SysConfigRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<QueryData<SysConfig>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<SysConfig>();
        return Task.FromResult(new QueryData<SysConfig>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<SysConfig> InsertAsync(SysConfig entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysConfig entity)
    {
        return Task.FromResult(_fsql.Update<SysConfig>().SetSource(entity).ExecuteAffrows() > 0);
    }
}