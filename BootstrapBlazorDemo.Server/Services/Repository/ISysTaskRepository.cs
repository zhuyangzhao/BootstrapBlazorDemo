using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazor.Components;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISysTaskRepository
{
    Task<List<SysTask>> GetAllAsync();
    
    Task<SysTask?> GetByIdAsync(int id);
    
    Task<SysTask?> GetByNameAsync(string name);
    
    Task<SysTask> InsertAsync(SysTask entity);
    
    Task<bool> UpdateAsync(SysTask entity);
    
    Task<bool> DeleteAsync(int id);
    
    Task<List<SysTask>> GetEnabledTasksAsync();

    Task<QueryData<SysTask>> GetPagedAsync(QueryPageOptions options);
}

public interface ISysTaskLogRepository
{
    Task<List<SysTaskLog>> GetByTaskIdAsync(int taskId, int limit = 20);
    
    Task<List<SysTaskLog>> QueryAsync(string? taskName, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize);
    
    Task<int> GetCountAsync(string? taskName, DateTime? startDate, DateTime? endDate);
    
    Task<int> InsertAsync(SysTaskLog entity);

    Task<int> DeleteAsync(int id);

    Task<QueryData<SysTaskLog>> GetPagedAsync(QueryPageOptions options);

    Task<QueryData<SysTaskLog>> GetPagedAsync(QueryPageOptions options, int taskId);
}