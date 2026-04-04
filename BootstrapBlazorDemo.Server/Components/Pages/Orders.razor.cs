using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages;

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
        var newOrder = new OrderMain
        {
            Id = OrderList.Count > 0 ? OrderList.Max(o => o.Id) + 1 : 1,
            OrderNo = $"PO{DateTime.Now:yyyyMMdd}{(OrderList.Count + 1):D3}",
            OrderDate = DateTime.Now,
            CustomerName = "",
            TotalAmount = 0,
            Status = "待审核",
            Details = new List<OrderDetail>()
        };
        OrderList.Add(newOrder);
        NavManager?.NavigateTo($"/orders/{newOrder.Id}");
    }

    private void EditSelected()
    {
        var selectedRows = TableRef?.SelectedRows;
        if (selectedRows != null && selectedRows.Any())
        {
            var firstRow = selectedRows.First();
            NavManager?.NavigateTo($"/orders/{firstRow.Id}");
        }
    }

    private async Task DeleteSelected()
    {
        var selectedRows = TableRef?.SelectedRows;
        if (selectedRows != null && selectedRows.Any())
        {
            await OnDeleteAsync(selectedRows);
            await TableRef.QueryAsync();
        }
    }

    private Task OnSelectionChanged(IEnumerable<OrderMain> items)
    {
        return Task.CompletedTask;
    }

    private void EditOrder(OrderMain order)
    {
        NavManager?.NavigateTo($"/orders/{order.Id}");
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
