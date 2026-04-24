using BootstrapBlazor.Components;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly IFreeSql _fsql;

    public Repository(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    public virtual Task<List<T>> GetAllAsync()
    {
        return _fsql.Select<T>().ToListAsync();
    }

    public virtual Task<T?> GetByIdAsync(int id)
    {
        return _fsql.Select<T>().WhereDynamic(id).FirstAsync<T?>();
    }

    public virtual Task<int> GetCountAsync()
    {
        return Task.FromResult((int)_fsql.Select<T>().Count());
    }

    public virtual Task<QueryData<T>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<T>();
        return Task.FromResult(new QueryData<T>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public virtual Task<T> InsertAsync(T entity)
    {
        var inserted = _fsql.Insert(entity).ExecuteInserted().First();
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty != null && inserted != null)
        {
            var insertedId = idProperty.GetValue(inserted);
            if (insertedId != null && (int)insertedId > 0)
            {
                idProperty.SetValue(entity, insertedId);
            }
        }
        return Task.FromResult(entity);
    }

    public virtual Task<bool> UpdateAsync(T entity)
    {
        return Task.FromResult(_fsql.Update<T>().SetSource(entity).ExecuteAffrows() > 0);
    }

    public virtual Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_fsql.Delete<T>().WhereDynamic(id).ExecuteAffrows() > 0);
    }

    public virtual Task<bool> DeleteAsync(IEnumerable<int> ids)
    {
        return Task.FromResult(_fsql.Delete<T>().WhereDynamic(ids.ToArray()).ExecuteAffrows() > 0);
    }
}