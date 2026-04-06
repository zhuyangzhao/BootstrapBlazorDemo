using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllAsync();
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

    public override Task<Supplier> InsertAsync(Supplier entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(Supplier entity)
    {
        return Task.FromResult(_fsql.Update<Supplier>().SetSource(entity).ExecuteAffrows() > 0);
    }
}