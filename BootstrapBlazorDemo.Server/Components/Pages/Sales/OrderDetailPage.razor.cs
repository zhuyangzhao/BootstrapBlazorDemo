using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sales;

public partial class OrderDetailPage : ComponentBase
{
    [Parameter]
    public int Id { get; set; }

    private OrderMain? CurrentOrder { get; set; }

    [Inject]
    private NavigationManager? NavManager { get; set; }

    [Inject]
    private OrderButtonService? ButtonService { get; set; }

    public bool IsProductModalOpen { get; set; }

    private bool IsEditMode { get; set; }

    private Table<Product>? ProductTable { get; set; }
    private Table<OrderDetail>? OrderDetailTable { get; set; }

    private string ProductSearchText { get; set; } = string.Empty;
    private List<Product> AllProducts { get; set; } = new();

    private int TableHeight { get; set; } = 400;
    private int RowHeight { get; set; } = 35;
    private int PageItems { get; set; } = 10;

    private List<OrderDetail> DisplayDetails
    {
        get
        {
            if (CurrentOrder == null) return new List<OrderDetail>();
            
            var details = CurrentOrder.Details.ToList();
            var emptyCount = PageItems - details.Count;
            for (int i = 0; i < emptyCount; i++)
            {
                details.Add(new OrderDetail
                {
                    Id = -(i + 1),
                    MainId = CurrentOrder.Id
                });
            }
            return details;
        }
    }

    private IEnumerable<Product> FilteredProducts => string.IsNullOrEmpty(ProductSearchText)
        ? AllProducts
        : AllProducts.Where(p => p.Name.Contains(ProductSearchText, StringComparison.OrdinalIgnoreCase) ||
                               p.Code.Contains(ProductSearchText, StringComparison.OrdinalIgnoreCase));

    private IEnumerable<SelectedItem> StatusItems => new[]
    {
        new SelectedItem("待审核", "待审核"),
        new SelectedItem("已审核", "已审核"),
        new SelectedItem("已发货", "已发货"),
        new SelectedItem("已完成", "已完成")
    };

    protected override void OnInitialized()
    {
        var allOrders = OrderData.GetDemoData();
        CurrentOrder = allOrders.FirstOrDefault(o => o.Id == Id);

        if (CurrentOrder == null)
        {
            CurrentOrder = new OrderMain
            {
                Id = Id,
                OrderNo = $"PO{DateTime.Now:yyyyMMdd}{Id:D3}",
                OrderDate = DateTime.Now,
                Status = "待审核",
                Details = new List<OrderDetail>()
            };
        }

        AllProducts = new List<Product>();
    }

    private string GetStatusBadgeClass(string status)
    {
        return status switch
        {
            "待审核" => "bg-warning text-dark",
            "已审核" => "bg-info",
            "已发货" => "bg-primary",
            "已完成" => "bg-success",
            _ => "bg-secondary"
        };
    }

    private void OnEdit()
    {
        if (ButtonService != null && CurrentOrder != null && ButtonService.CanEdit(CurrentOrder))
        {
            IsEditMode = true;
        }
    }

    private void OnDelete()
    {
        if (ButtonService != null && CurrentOrder != null && ButtonService.CanDelete(CurrentOrder))
        {
            var allOrders = OrderData.GetDemoData();
            allOrders.Remove(CurrentOrder);
            NavManager?.NavigateTo("/orders");
        }
    }

    private void OnAudit()
    {
        if (ButtonService != null && CurrentOrder != null && ButtonService.CanAudit(CurrentOrder))
        {
            CurrentOrder.Status = "已审核";
            StateHasChanged();
        }
    }

    private void OnUnaudit()
    {
        if (ButtonService != null && CurrentOrder != null && ButtonService.CanUnaudit(CurrentOrder))
        {
            CurrentOrder.Status = "待审核";
            StateHasChanged();
        }
    }

    private void OnPrint()
    {
    }

    private void OnSave()
    {
        if (CurrentOrder != null)
        {
            foreach (var detail in CurrentOrder.Details.Where(d => d.Id > 0))
            {
                detail.Amount = detail.Quantity * detail.UnitPrice;
            }
            CalculateTotalAmount();
        }
        IsEditMode = false;
    }

    private void OpenProductModal()
    {
        ProductSearchText = string.Empty;
        AllProducts = ProductData.GetDemoData();
        IsProductModalOpen = true;
    }

    private void CloseProductModal()
    {
        IsProductModalOpen = false;
        AllProducts.Clear();
    }

    private async Task OnCloseProductModal(IEnumerable<Product> items)
    {
        IsProductModalOpen = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task OnConfirmProductClick(IEnumerable<Product> items)
    {
        var selectedList = items?.ToList() ?? new List<Product>();
        
        if (CurrentOrder == null || selectedList.Count == 0)
        {
            IsProductModalOpen = false;
            await InvokeAsync(StateHasChanged);
            return;
        }

        var maxId = CurrentOrder.Details.Any() ? CurrentOrder.Details.Max(d => d.Id) : 0;
        foreach (var product in selectedList)
        {
            maxId++;
            var newDetail = new OrderDetail
            {
                Id = maxId,
                MainId = CurrentOrder.Id,
                ProductId = product.Id,
                ProductCode = product.Code,
                ProductName = product.Name,
                Specification = product.Specification,
                Unit = product.Unit,
                UnitPrice = product.UnitPrice,
                Quantity = 1,
                Amount = product.UnitPrice
            };
            CurrentOrder.Details.Add(newDetail);
        }
        
        CalculateTotalAmount();
        IsProductModalOpen = false;
        await InvokeAsync(StateHasChanged);
    }

    private void OnQuantityChanged(OrderDetail item)
    {
        item.Amount = item.Quantity * item.UnitPrice;
        CalculateTotalAmount();
    }

    private void OnUnitPriceChanged(OrderDetail item)
    {
        item.Amount = item.Quantity * item.UnitPrice;
        CalculateTotalAmount();
    }

    private void OnAmountChanged(OrderDetail item)
    {
        if (item.Quantity > 0)
        {
            item.UnitPrice = item.Amount / item.Quantity;
        }
        CalculateTotalAmount();
    }

    private async Task OnDeleteRowsClick()
    {
        if (CurrentOrder != null && OrderDetailTable != null)
        {
            var selectedRows = OrderDetailTable.SelectedRows.ToList();
            if (selectedRows.Any())
            {
                foreach (var item in selectedRows)
                {
                    CurrentOrder.Details.Remove(item);
                }
                CalculateTotalAmount();
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    private void CalculateTotalAmount()
    {
        if (CurrentOrder != null)
        {
            CurrentOrder.TotalAmount = CurrentOrder.Details.Sum(d => d.Amount);
        }
    }

    private void DeleteDetail(OrderDetail item)
    {
        CurrentOrder?.Details.Remove(item);
        CalculateTotalAmount();
    }

    private void GoBack()
    {
        NavManager?.NavigateTo("/orders");
    }
}
