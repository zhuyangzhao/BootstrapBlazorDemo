using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysEnumTypeRepository
{
    Task<QueryData<SysEnumType>> GetPagedAsync(QueryPageOptions options);
    Task<List<SysEnumType>> GetAllAsync();
    Task<SysEnumType> InsertAsync(SysEnumType entity);
    Task<bool> UpdateAsync(SysEnumType entity);
    Task<bool> DeleteAsync(int id);
}

public class SysEnumTypeRepository : Repository<SysEnumType>, ISysEnumTypeRepository
{
    public SysEnumTypeRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<QueryData<SysEnumType>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<SysEnumType>();
        return Task.FromResult(new QueryData<SysEnumType>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<List<SysEnumType>> GetAllAsync()
    {
        return _fsql.Select<SysEnumType>().ToListAsync();
    }

    public override Task<SysEnumType> InsertAsync(SysEnumType entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysEnumType entity)
    {
        return Task.FromResult(_fsql.Update<SysEnumType>().SetSource(entity).ExecuteAffrows() > 0);
    }
}