using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Customers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private ICustomerRepository? CustomerRepo { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private Table<Customer>? CustomerTable { get; set; }

    private async Task<QueryData<Customer>> OnQueryAsync(QueryPageOptions options)
    {
        if (CustomerRepo == null)
        {
            return new QueryData<Customer>();
        }

        return await CustomerRepo.GetPagedAsync(options);
    }

    private async Task OnAddClick()
    {
        await CustomerTable?.AddAsync()!;
    }

    private async Task OnEditClick()
    {
        if (CustomerTable?.SelectedRows.Any() == true)
        {
            await CustomerTable.EditAsync();
        }
    }

    private async Task OnDeleteClick()
    {
        if (CustomerTable?.SelectedRows.Any() != true) return;

        var selectedRows = CustomerTable.SelectedRows.ToList();
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {selectedRows.Count} 个客户吗？");
        if (confirmed)
        {
            await ExecuteDelete(selectedRows);
        }
    }

    private async Task OnRowEdit(Customer item)
    {
        await CustomerTable?.EditAsync()!;
    }

    private async Task OnRowDelete(Customer item)
    {
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除客户 [{item.Name}] 吗？");
        if (confirmed)
        {
            await ExecuteDelete(new List<Customer> { item });
        }
    }

    private async Task ExecuteDelete(List<Customer> items)
    {
        try
        {
            foreach (var item in items)
            {
                await CustomerRepo!.DeleteAsync(item.Id);
            }
            await CustomerTable?.QueryAsync()!;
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

    private async Task<bool> OnSaveAsync(Customer item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await CustomerRepo!.InsertAsync(item);
            }
            else
            {
                await CustomerRepo!.UpdateAsync(item);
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