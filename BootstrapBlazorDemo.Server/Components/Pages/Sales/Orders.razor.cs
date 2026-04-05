using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sales;

public partial class Orders : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30, 40, 50, 100 };

    private List<OrderMain> OrderList { get; set; } = new();
    private Table<OrderMain>? TableRef { get; set; }

    [Inject]
    private NavigationManager? NavManager { get; set; }

    protected override void OnInitialized()
    {
        OrderList = OrderData.GetDemoData();
    }

    private void AddOrder()
    {
        var maxId = OrderList.Count > 0 ? OrderList.Max(o => o.Id) : 0;
        var newOrder = new OrderMain
        {
            Id = maxId + 1,
            OrderNo = $"PO{DateTime.Now:yyyyMMdd}{(maxId + 1):D3}",
            OrderDate = DateTime.Now,
            CustomerName = "",
            TotalAmount = 0,
            Status = "待审核",
            Details = new List<OrderDetail>()
        };
        OrderList.Add(newOrder);
        NavManager?.NavigateTo($"/orders/{newOrder.Id}?edit=true");
    }

    private void EditOrder()
    {
        if (TableRef?.SelectedRows.Any() == true)
        {
            var firstRow = TableRef.SelectedRows.First();
            NavManager?.NavigateTo($"/orders/{firstRow.Id}");
        }
    }

    private async Task DeleteOrder()
    {
        if (TableRef?.SelectedRows.Any() == true)
        {
            await OnDeleteAsync(TableRef.SelectedRows);
            await TableRef.QueryAsync();
        }
    }

    private Task<QueryData<OrderMain>> OnQueryAsync(QueryPageOptions options)
    {
        var items = OrderList.AsEnumerable();

        if (options.Searches?.Any() == true)
        {
            items = items.Where(options.ToFilterFunc<OrderMain>());
        }

        var isSorted = false;
        if (!string.IsNullOrEmpty(options.SortName))
        {
            items = items.Sort(options.SortName, options.SortOrder);
            isSorted = true;
        }

        var total = items.Count();
        var pagedItems = items.Skip((options.PageIndex - 1) * options.PageItems).Take(options.PageItems).ToList();

        return Task.FromResult(new QueryData<OrderMain>()
        {
            Items = pagedItems,
            TotalCount = total,
            IsFiltered = options.Searches?.Any() == true,
            IsSorted = isSorted,
            IsSearch = true
        });
    }

    private Task<bool> OnSaveAsync(OrderMain order, ItemChangedType changedType)
    {
        return Task.FromResult(true);
    }

    private Task<bool> OnDeleteAsync(IEnumerable<OrderMain> orders)
    {
        foreach (var order in orders)
        {
            OrderList.Remove(order);
        }
        return Task.FromResult(true);
    }
}
