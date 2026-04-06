using BootstrapBlazor.Components;

namespace BootstrapBlazorDemo.Server.Services;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<int> GetCountAsync();
    Task<QueryData<T>> GetPagedAsync(QueryPageOptions options);
    Task<T> InsertAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
    Task<bool> DeleteAsync(IEnumerable<int> ids);
}