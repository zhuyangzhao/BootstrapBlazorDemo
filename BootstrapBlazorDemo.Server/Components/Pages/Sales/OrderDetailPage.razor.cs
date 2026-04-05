using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services.Document;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sales;

public partial class OrderDetailPage
{
    [Parameter]
    public int Id { get; set; }

    [Parameter]
    [SupplyParameterFromQuery(Name = "edit")]
    public string? EditQuery { get; set; }

    public bool IsProductModalOpen { get; set; }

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
            if (Document == null) return new List<OrderDetail>();
            
            var details = Document.Details.ToList();
            var emptyCount = PageItems - details.Count;
            for (int i = 0; i < emptyCount; i++)
            {
                details.Add(new OrderDetail
                {
                    Id = -(i + 1),
                    MainId = Document.Id
                });
            }
            return details;
        }
    }

    private IEnumerable<Product> FilteredProducts => string.IsNullOrEmpty(ProductSearchText)
        ? AllProducts
        : AllProducts.Where(p => p.Name.Contains(ProductSearchText, StringComparison.OrdinalIgnoreCase) ||
                               p.Code.Contains(ProductSearchText, StringComparison.OrdinalIgnoreCase));

    protected override void OnInitialized()
    {
        var allOrders = OrderData.GetDemoData();
        var order = allOrders.FirstOrDefault(o => o.Id == Id);

        if (order == null)
        {
            order = new OrderMain
            {
                Id = Id,
                OrderNo = $"PO{DateTime.Now:yyyyMMdd}{Id:D3}",
                OrderDate = DateTime.Now,
                Status = "待审核",
                Details = new List<OrderDetail>(),
                IsNew = true
            };
            allOrders.Add(order);
        }

        Document = order;

        if (EditQuery == "true" && DocService != null && Document != null)
        {
            var buttons = DocService.GetButtons(Document, false);
            var editBtn = buttons.FirstOrDefault(b => b.Key == "Edit");
            if (editBtn != null && editBtn.VisibleCondition(Document) && editBtn.EnabledCondition(Document))
            {
                IsEditMode = true;
            }
        }

        AllProducts = new List<Product>();
    }

    private void OnButtonClick(string buttonKey)
    {
        switch (buttonKey)
        {
            case "Edit": OnEdit(); break;
            case "Delete": OnDelete(); break;
            case "Print": OnPrint(); break;
        }
    }

    protected override string GetListUrl() => "/orders";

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
        
        if (Document == null || selectedList.Count == 0)
        {
            IsProductModalOpen = false;
            await InvokeAsync(StateHasChanged);
            return;
        }

        var maxId = Document.Details.Any() ? Document.Details.Max(d => d.Id) : 0;
        foreach (var product in selectedList)
        {
            maxId++;
            var newDetail = new OrderDetail
            {
                Id = maxId,
                MainId = Document.Id,
                ProductId = product.Id,
                ProductCode = product.Code,
                ProductName = product.Name,
                Specification = product.Specification,
                Unit = product.Unit,
                UnitPrice = product.UnitPrice,
                Quantity = 1,
                Amount = product.UnitPrice
            };
            Document.Details.Add(newDetail);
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
        if (Document != null && OrderDetailTable != null)
        {
            var selectedRows = OrderDetailTable.SelectedRows.ToList();
            if (selectedRows.Any())
            {
                foreach (var item in selectedRows)
                {
                    Document.Details.Remove(item);
                }
                CalculateTotalAmount();
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    private void CalculateTotalAmount()
    {
        if (Document != null)
        {
            Document.TotalAmount = Document.Details.Sum(d => d.Amount);
        }
    }

    private void DeleteDetail(OrderDetail item)
    {
        Document?.Details.Remove(item);
        CalculateTotalAmount();
    }
}
