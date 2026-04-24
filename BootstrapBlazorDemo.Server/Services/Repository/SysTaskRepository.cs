using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazor.Components;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public class SysTaskRepository : ISysTaskRepository
{
    private readonly IFreeSql _fsql;
    
    public SysTaskRepository(IFreeSql fsql)
    {
        _fsql = fsql;
    }
    
    public Task<List<SysTask>> GetAllAsync()
    {
        return _fsql.Select<SysTask>().ToListAsync();
    }
    
    public Task<SysTask?> GetByIdAsync(int id)
    {
        return _fsql.Select<SysTask>().Where(t => t.Id == id).FirstAsync<SysTask?>();
    }
    
    public Task<SysTask?> GetByNameAsync(string name)
    {
        return _fsql.Select<SysTask>().Where(t => t.Name == name).FirstAsync<SysTask?>();
    }
    
    public Task<SysTask> InsertAsync(SysTask entity)
    {
        entity.CreateTime = DateTime.Now;
        entity.UpdateTime = DateTime.Now;
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }
    
    public Task<bool> UpdateAsync(SysTask entity)
    {
        entity.UpdateTime = DateTime.Now;
        return Task.FromResult(_fsql.Update<SysTask>().SetSource(entity).ExecuteAffrows() > 0);
    }
    
    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_fsql.Delete<SysTask>().Where(t => t.Id == id).ExecuteAffrows() > 0);
    }
    
    public Task<List<SysTask>> GetEnabledTasksAsync()
    {
        return _fsql.Select<SysTask>().Where(t => t.IsEnabled).ToListAsync();
    }

    public Task<QueryData<SysTask>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<SysTask>();
        return Task.FromResult(new QueryData<SysTask>
        {
            Items = select.Page(options.PageIndex, options.PageItems).OrderByDescending(t => t.CreateTime).ToList(),
            TotalCount = (int)select.Count()
        });
    }
}

public class SysTaskLogRepository : ISysTaskLogRepository
{
    private readonly IFreeSql _fsql;
    
    public SysTaskLogRepository(IFreeSql fsql)
    {
        _fsql = fsql;
    }
    
    public Task<List<SysTaskLog>> GetByTaskIdAsync(int taskId, int limit = 20)
    {
        return _fsql.Select<SysTaskLog>()
            .Where(l => l.TaskId == taskId)
            .OrderByDescending(l => l.StartTime)
            .Take(limit)
            .ToListAsync();
    }
    
    public Task<List<SysTaskLog>> QueryAsync(string? taskName, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
    {
        var select = _fsql.Select<SysTaskLog>();
        
        if (!string.IsNullOrEmpty(taskName))
        {
            select = select.Where(l => l.TaskName == taskName);
        }
        
        if (startDate.HasValue)
        {
            select = select.Where(l => l.StartTime >= startDate.Value);
        }
        
        if (endDate.HasValue)
        {
            select = select.Where(l => l.StartTime <= endDate.Value);
        }
        
        return select
            .OrderByDescending(l => l.StartTime)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
    
    public Task<int> GetCountAsync(string? taskName, DateTime? startDate, DateTime? endDate)
    {
        var select = _fsql.Select<SysTaskLog>();
        
        if (!string.IsNullOrEmpty(taskName))
        {
            select = select.Where(l => l.TaskName == taskName);
        }
        
        if (startDate.HasValue)
        {
            select = select.Where(l => l.StartTime >= startDate.Value);
        }
        
        if (endDate.HasValue)
        {
            select = select.Where(l => l.StartTime <= endDate.Value);
        }
        
        return Task.FromResult((int)select.Count());
    }
    
    public Task<int> InsertAsync(SysTaskLog entity)
    {
        entity.CreateTime = DateTime.Now;
        return _fsql.Insert(entity).ExecuteAffrowsAsync();
    }

    public Task<int> DeleteAsync(int id)
    {
        return _fsql.Delete<SysTaskLog>().Where(l => l.Id == id).ExecuteAffrowsAsync();
    }

    public Task<QueryData<SysTaskLog>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<SysTaskLog>();
        return Task.FromResult(new QueryData<SysTaskLog>
        {
            Items = select.Page(options.PageIndex, options.PageItems).OrderByDescending(l => l.StartTime).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public Task<QueryData<SysTaskLog>> GetPagedAsync(QueryPageOptions options, int taskId)
    {
        var select = _fsql.Select<SysTaskLog>().Where(l => l.TaskId == taskId);
        return Task.FromResult(new QueryData<SysTaskLog>
        {
            Items = select.Page(options.PageIndex, options.PageItems).OrderByDescending(l => l.StartTime).ToList(),
            TotalCount = (int)select.Count()
        });
    }
}