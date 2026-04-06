using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysLogRepository
{
    Task<List<SysLog>> GetAllAsync();
    Task<bool> DeleteAsync(int id);
    Task<int> DeleteOlderThanAsync(DateTime cutoffDate);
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

    public async Task<int> DeleteOlderThanAsync(DateTime cutoffDate)
    {
        return await _fsql.Delete<SysLog>().Where(l => l.CreateTime < cutoffDate).ExecuteAffrowsAsync();
    }
}