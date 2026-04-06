using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services.Document;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sales;

public partial class OrderDetailPage : DocumentDetailBase<OrderMain>
{
    [Parameter]
    public int Id { get; set; }

    [Parameter]
    [SupplyParameterFromQuery(Name = "edit")]
    public string? EditQuery { get; set; }

    [Inject]
    private IFreeSql? fsql { get; set; }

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

    protected override async Task OnInitializedAsync()
    {
        if (fsql == null) return;

        if (Id > 0)
        {
            Document = await fsql.Select<OrderMain>()
                .Where(o => o.Id == Id)
                .FirstAsync();

            if (Document != null)
            {
                var details = await fsql.Select<OrderDetail>()
                    .Where(d => d.MainId == Id)
                    .ToListAsync();
                Document.Details = details;
            }
        }
        else
        {
            Document = new OrderMain
            {
                Id = 0,
                OrderNo = $"PO{DateTime.Now:yyyyMMdd}{new Random().Next(100, 999)}",
                OrderDate = DateTime.Now,
                Status = "待审核",
                Details = new List<OrderDetail>(),
                IsNew = true
            };
        }

        if (EditQuery == "true" && Document != null)
        {
            IsEditMode = true;
        }

        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        if (fsql != null)
        {
            AllProducts = await fsql.Select<Product>().ToListAsync();
        }
    }

    protected override string GetListUrl() => "/orders";

    private void OnButtonClick(string buttonKey)
    {
        switch (buttonKey)
        {
            case "Edit": OnEdit(); break;
            case "Delete": OnDelete(); break;
            case "Print": OnPrint(); break;
        }
    }

    private void OpenProductModal()
    {
        ProductSearchText = string.Empty;
        IsProductModalOpen = true;
    }

    private void CloseProductModal()
    {
        IsProductModalOpen = false;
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

    public new void OnSave()
    {
        _ = SaveToDatabaseAsync();
    }

    private async Task SaveToDatabaseAsync()
    {
        if (fsql == null || Document == null) return;

        CalculateTotalAmount();

        if (Document.IsNew || Document.Id == 0)
        {
            var newOrder = new OrderMain
            {
                OrderNo = Document.OrderNo,
                OrderDate = Document.OrderDate,
                CustomerName = Document.CustomerName,
                SalesDept = Document.SalesDept,
                SalesPerson = Document.SalesPerson,
                ContactPerson = Document.ContactPerson,
                ContactPhone = Document.ContactPhone,
                DeliveryAddress = Document.DeliveryAddress,
                ShippingMethod = Document.ShippingMethod,
                TotalAmount = Document.TotalAmount,
                Status = Document.Status,
                Remark = Document.Remark
            };
            await fsql.Insert(newOrder).ExecuteAffrowsAsync();
            Document.Id = newOrder.Id;
            Document.IsNew = false;
        }
        else
        {
            await fsql.Update<OrderMain>().SetSource(Document).ExecuteAffrowsAsync();
        }

        await fsql.Delete<OrderDetail>().Where(d => d.MainId == Document.Id).ExecuteAffrowsAsync();

        foreach (var detail in Document.Details.Where(d => d.Id > 0))
        {
            detail.MainId = Document.Id;
            await fsql.Insert(detail).ExecuteAffrowsAsync();
        }

        IsEditMode = false;
    }
}
