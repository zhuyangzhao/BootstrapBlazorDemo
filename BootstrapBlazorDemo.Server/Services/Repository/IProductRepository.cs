using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<QueryData<Product>> GetPagedAsync(QueryPageOptions options);
    Task<Product> InsertAsync(Product entity);
    Task<bool> UpdateAsync(Product entity);
    Task<bool> DeleteAsync(int id);
}

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<List<Product>> GetAllAsync()
    {
        return _fsql.Select<Product>().ToListAsync();
    }

    public override Task<QueryData<Product>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<Product>();
        return Task.FromResult(new QueryData<Product>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override Task<Product> InsertAsync(Product entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(Product entity)
    {
        return Task.FromResult(_fsql.Update<Product>().SetSource(entity).ExecuteAffrows() > 0);
    }
}