using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();
    Task<QueryData<Customer>> GetPagedAsync(QueryPageOptions options);
    Task<Customer> InsertAsync(Customer entity);
    Task<bool> UpdateAsync(Customer entity);
    Task<bool> DeleteAsync(int id);
}

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<Customer>> GetAllAsync()
    {
        return _fsql.Select<Customer>().ToListAsync();
    }

    public override Task<QueryData<Customer>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<Customer>();
        return Task.FromResult(new QueryData<Customer>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<Customer> InsertAsync(Customer entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(Customer entity)
    {
        return Task.FromResult(_fsql.Update<Customer>().SetSource(entity).ExecuteAffrows() > 0);
    }
}