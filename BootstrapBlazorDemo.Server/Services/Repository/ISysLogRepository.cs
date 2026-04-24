using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysLogRepository
{
    Task<List<SysLog>> GetAllAsync();
    Task<QueryData<SysLog>> GetPagedAsync(QueryPageOptions options);
    Task<bool> DeleteAsync(int id);
    Task<int> DeleteOlderThanAsync(DateTime cutoffDate);
    Task<int> DeleteAllAsync();
}

public class SysLogRepository : Repository<SysLog>, ISysLogRepository
{
    public SysLogRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<SysLog>> GetAllAsync()
    {
        return _fsql.Select<SysLog>().OrderByDescending(l => l.CreateTime).ToListAsync();
    }

    public override Task<QueryData<SysLog>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<SysLog>();

        if (!string.IsNullOrEmpty(options.SearchText))
        {
            var searchText = options.SearchText;
            select = select.Where(l => 
                l.Level.Contains(searchText) || 
                l.Category.Contains(searchText) || 
                l.Message.Contains(searchText));
        }

        var total = (int)select.Count();

        var items = select.OrderByDescending(l => l.CreateTime)
            .Skip((options.PageIndex - 1) * options.PageItems)
            .Take(options.PageItems)
            .ToList();

        return Task.FromResult(new QueryData<SysLog>
        {
            Items = items,
            TotalCount = total
        });
    }

    public async Task<int> DeleteAllAsync()
    {
        var deleted = await _fsql.Select<SysLog>().ToDelete().ExecuteAffrowsAsync();
        return deleted;
    }

    public async Task<int> DeleteOlderThanAsync(DateTime cutoffDate)
    {
        var deleted = await _fsql.Select<SysLog>().Where(l => l.CreateTime < cutoffDate).ToDelete().ExecuteAffrowsAsync();
        return deleted;
    }
}