using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysEnumItemRepository
{
    Task<List<SysEnumItem>> GetByTypeIdAsync(int enumTypeId);
    Task<QueryData<SysEnumItem>> GetPagedByTypeIdAsync(int enumTypeId, QueryPageOptions options);
    Task<SysEnumItem> InsertAsync(SysEnumItem entity);
    Task<bool> UpdateAsync(SysEnumItem entity);
    Task<bool> DeleteAsync(int id);
}

public class SysEnumItemRepository : Repository<SysEnumItem>, ISysEnumItemRepository
{
    public SysEnumItemRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public async Task<List<SysEnumItem>> GetByTypeIdAsync(int enumTypeId)
    {
        return await _fsql.Select<SysEnumItem>()
            .Where(i => i.EnumTypeId == enumTypeId)
            .OrderBy(i => i.Sort)
            .ToListAsync();
    }

    public Task<QueryData<SysEnumItem>> GetPagedByTypeIdAsync(int enumTypeId, QueryPageOptions options)
    {
        var select = _fsql.Select<SysEnumItem>()
            .Where(i => i.EnumTypeId == enumTypeId)
            .OrderBy(i => i.Sort);

        return Task.FromResult(new QueryData<SysEnumItem>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<SysEnumItem> InsertAsync(SysEnumItem entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(SysEnumItem entity)
    {
        return Task.FromResult(_fsql.Update<SysEnumItem>().SetSource(entity).ExecuteAffrows() > 0);
    }
}