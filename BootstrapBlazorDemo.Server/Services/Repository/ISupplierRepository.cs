using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllAsync();
    Task<QueryData<Supplier>> GetPagedAsync(QueryPageOptions options);
    Task<Supplier> InsertAsync(Supplier entity);
    Task<bool> UpdateAsync(Supplier entity);
    Task<bool> DeleteAsync(int id);
}

public class SupplierRepository : Repository<Supplier>, ISupplierRepository
{
    public SupplierRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<Supplier>> GetAllAsync()
    {
        return _fsql.Select<Supplier>().ToListAsync();
    }

    public override Task<QueryData<Supplier>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<Supplier>();
        return Task.FromResult(new QueryData<Supplier>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<Supplier> InsertAsync(Supplier entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(Supplier entity)
    {
        return Task.FromResult(_fsql.Update<Supplier>().SetSource(entity).ExecuteAffrows() > 0);
    }
}