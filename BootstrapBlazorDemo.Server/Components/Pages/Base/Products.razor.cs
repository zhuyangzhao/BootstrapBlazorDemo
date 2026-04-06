using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Products : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private IProductRepository? ProductRepo { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private Table<Product>? ProductTable { get; set; }

    private async Task<QueryData<Product>> OnQueryAsync(QueryPageOptions options)
    {
        if (ProductRepo == null)
        {
            return new QueryData<Product>();
        }

        return await ProductRepo.GetPagedAsync(options);
    }

    private async Task OnAddClick()
    {
        await ProductTable?.AddAsync()!;
    }

    private async Task OnEditClick()
    {
        if (ProductTable?.SelectedRows.Any() == true)
        {
            await ProductTable.EditAsync();
        }
    }

    private async Task OnDeleteClick()
    {
        if (ProductTable?.SelectedRows.Any() != true) return;

        var selectedRows = ProductTable.SelectedRows.ToList();
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {selectedRows.Count} 项商品吗？");
        if (confirmed)
        {
            await ExecuteDelete(selectedRows);
        }
    }

    private async Task OnRowEdit(Product item)
    {
        await ProductTable?.EditAsync()!;
    }

    private async Task OnRowDelete(Product item)
    {
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除商品 [{item.Name}] 吗？");
        if (confirmed)
        {
            await ExecuteDelete(new List<Product> { item });
        }
    }

    private async Task ExecuteDelete(List<Product> items)
    {
        try
        {
            foreach (var item in items)
            {
                await ProductRepo!.DeleteAsync(item.Id);
            }
            await ProductTable?.QueryAsync()!;
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Success,
                Title = "删除成功",
                Content = "数据已删除"
            });
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Delete error: {ex.Message}");
        }
    }

    private async Task<bool> OnSaveAsync(Product item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await ProductRepo!.InsertAsync(item);
            }
            else
            {
                await ProductRepo!.UpdateAsync(item);
            }
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }
}