using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Suppliers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private ISupplierRepository? SupplierRepo { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private Table<Supplier>? SupplierTable { get; set; }

    private async Task<QueryData<Supplier>> OnQueryAsync(QueryPageOptions options)
    {
        if (SupplierRepo == null)
        {
            return new QueryData<Supplier>();
        }

        return await SupplierRepo.GetPagedAsync(options);
    }

    private async Task OnAddClick()
    {
        await SupplierTable?.AddAsync()!;
    }

    private async Task OnEditClick()
    {
        if (SupplierTable?.SelectedRows.Any() == true)
        {
            await SupplierTable.EditAsync();
        }
    }

    private async Task OnDeleteClick()
    {
        if (SupplierTable?.SelectedRows.Any() != true) return;

        var selectedRows = SupplierTable.SelectedRows.ToList();
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {selectedRows.Count} 个供应商吗？");
        if (confirmed)
        {
            await ExecuteDelete(selectedRows);
        }
    }

    private async Task OnRowEdit(Supplier item)
    {
        await SupplierTable?.EditAsync()!;
    }

    private async Task OnRowDelete(Supplier item)
    {
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除供应商 [{item.Name}] 吗？");
        if (confirmed)
        {
            await ExecuteDelete(new List<Supplier> { item });
        }
    }

    private async Task ExecuteDelete(List<Supplier> items)
    {
        try
        {
            foreach (var item in items)
            {
                await SupplierRepo!.DeleteAsync(item.Id);
            }
            await SupplierTable?.QueryAsync()!;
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

    private async Task<bool> OnSaveAsync(Supplier item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await SupplierRepo!.InsertAsync(item);
            }
            else
            {
                await SupplierRepo!.UpdateAsync(item);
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