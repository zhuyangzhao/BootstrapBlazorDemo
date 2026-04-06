using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Products : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private IProductRepository? ProductRepo { get; set; }

    private List<Product> ProductList { get; set; } = new();
    private Product SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (ProductRepo == null) return;
        ProductList = await ProductRepo.GetAllAsync();
    }

    private void AddProduct()
    {
        var newProduct = new Product
        {
            Code = $"P{DateTime.Now:HHmmss}",
            Name = "新商品",
            Specification = "",
            UnitPrice = 0,
            Unit = "个",
            StockQty = 0
        };
        ProductList.Insert(0, newProduct);
    }

    private async Task OnSave(Product item, ItemChangedType type)
    {
        if (type == ItemChangedType.Add)
        {
            await ProductRepo!.InsertAsync(item);
        }
        else
        {
            await ProductRepo!.UpdateAsync(item);
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(Product item)
    {
        await ProductRepo!.DeleteAsync(item.Id);
        await LoadDataAsync();
    }
}