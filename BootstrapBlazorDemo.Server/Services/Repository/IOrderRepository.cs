using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public interface IOrderRepository
{
    Task<QueryData<OrderMain>> GetPagedAsync(QueryPageOptions options);
    Task<OrderMain?> GetByIdAsync(int id);
    Task<List<OrderDetail>> GetDetailsByMainIdAsync(int mainId);
    Task<OrderMain> InsertAsync(OrderMain entity);
    Task<bool> UpdateAsync(OrderMain entity);
    Task<bool> DeleteWithDetailsAsync(IEnumerable<int> ids);
    Task<bool> DeleteWithDetailsAsync(int id);
}

public class OrderRepository : Repository<OrderMain>, IOrderRepository
{
    public OrderRepository(IFreeSql fsql) : base(fsql)
    {
    }

    public override Task<QueryData<OrderMain>> GetPagedAsync(QueryPageOptions options)
    {
        var select = _fsql.Select<OrderMain>()
            .OrderByDescending(o => o.OrderDate);

        return Task.FromResult(new QueryData<OrderMain>
        {
            Items = select.Page(options.PageIndex, options.PageItems).ToList(),
            TotalCount = (int)select.Count()
        });
    }

    public override async Task<OrderMain?> GetByIdAsync(int id)
    {
        return await _fsql.Select<OrderMain>().Where(o => o.Id == id).FirstAsync();
    }

    public async Task<List<OrderDetail>> GetDetailsByMainIdAsync(int mainId)
    {
        return await _fsql.Select<OrderDetail>().Where(d => d.MainId == mainId).ToListAsync();
    }

    public override Task<OrderMain> InsertAsync(OrderMain entity)
    {
        return Task.FromResult(_fsql.Insert(entity).ExecuteInserted().First());
    }

    public override Task<bool> UpdateAsync(OrderMain entity)
    {
        return Task.FromResult(_fsql.Update<OrderMain>().SetSource(entity).ExecuteAffrows() > 0);
    }

    public async Task<bool> DeleteWithDetailsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        if (!idList.Any()) return false;

        foreach (var id in idList)
        {
            await _fsql.Delete<OrderDetail>().Where(d => d.MainId == id).ExecuteAffrowsAsync();
        }
        return _fsql.Delete<OrderMain>().WhereDynamic(idList.ToArray()).ExecuteAffrows() > 0;
    }

    public async Task<bool> DeleteWithDetailsAsync(int id)
    {
        await _fsql.Delete<OrderDetail>().Where(d => d.MainId == id).ExecuteAffrowsAsync();
        return _fsql.Delete<OrderMain>().WhereDynamic(id).ExecuteAffrows() > 0;
    }
}