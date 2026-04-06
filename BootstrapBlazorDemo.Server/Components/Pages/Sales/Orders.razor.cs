using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services.Document;
using FreeSql;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sales;

public partial class Orders : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30, 40, 50, 100 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    [Inject]
    private NavigationManager? NavManager { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    [Inject]
    private DocumentService? DocService { get; set; }

    private Table<OrderMain>? TableRef { get; set; }

    private async Task<QueryData<OrderMain>> OnQueryAsync(QueryPageOptions options)
    {
        if (fsql == null)
        {
            return new QueryData<OrderMain>();
        }

        var select = fsql.Select<OrderMain>();

        var total = await select.CountAsync();

        select = select.OrderByDescending(o => o.OrderDate);

        var pagedItems = await select.Page(options.PageIndex, options.PageItems).ToListAsync();

        return new QueryData<OrderMain>()
        {
            Items = pagedItems,
            TotalCount = (int)total,
            IsFiltered = false,
            IsSorted = false,
            IsSearch = true
        };
    }

    private void AddOrder()
    {
        NavManager?.NavigateTo($"/orders/0?edit=true");
    }

    private void EditOrder()
    {
        if (TableRef?.SelectedRows.Any() != true) return;

        var order = TableRef.SelectedRows.First();

        if (DocService?.CanEdit(order) != true)
        {
            _ = Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法编辑",
                Content = $"订单 {order.OrderNo} 不是待审核状态，不允许编辑"
            });
            return;
        }

        NavManager?.NavigateTo($"/orders/{order.Id}?edit=true");
    }

    private async Task DeleteOrder()
    {
        if (TableRef?.SelectedRows.Any() != true) return;

        var selectedOrders = TableRef.SelectedRows.ToList();

        var canDeleteOrders = selectedOrders.Where(o => DocService?.CanDelete(o) == true).ToList();
        var cannotDeleteOrders = selectedOrders.Where(o => DocService?.CanDelete(o) != true).ToList();

        if (cannotDeleteOrders.Any())
        {
            var orderNos = string.Join(", ", cannotDeleteOrders.Select(o => o.OrderNo));
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = $"订单 {orderNos} 不是待审核状态，不允许删除"
            });
            return;
        }

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {selectedOrders.Count} 个订单吗？");
        if (confirmed)
        {
            await OnDeleteAsync(selectedOrders);
            await TableRef.QueryAsync();
        }
    }

    private bool IsRowEditVisible(OrderMain order) => DocService?.CanEdit(order) ?? false;

    private bool IsRowDeleteVisible(OrderMain order) => DocService?.CanDelete(order) ?? false;

    private void OnRowEdit(OrderMain order)
    {
        if (DocService?.CanEdit(order) == true)
        {
            NavManager?.NavigateTo($"/orders/{order.Id}?edit=true");
        }
    }

    private async Task OnRowDelete(OrderMain order)
    {
        if (DocService?.CanDelete(order) != true)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = $"订单 {order.OrderNo} 不是待审核状态，不允许删除"
            });
            return;
        }

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除订单 {order.OrderNo} 吗？");
        if (confirmed)
        {
            await OnDeleteAsync(new[] { order });
            await TableRef!.QueryAsync();
        }
    }

    private Task<bool> OnSaveAsync(OrderMain order, ItemChangedType changedType)
    {
        return Task.FromResult(true);
    }

    private async Task<bool> OnDeleteAsync(IEnumerable<OrderMain> orders)
    {
        if (fsql == null) return false;

        var orderList = orders.ToList();
        foreach (var order in orderList)
        {
            await fsql.Delete<OrderDetail>().Where(d => d.MainId == order.Id).ExecuteAffrowsAsync();
            await fsql.Delete<OrderMain>().Where(o => o.Id == order.Id).ExecuteAffrowsAsync();
        }
        return true;
    }
}
