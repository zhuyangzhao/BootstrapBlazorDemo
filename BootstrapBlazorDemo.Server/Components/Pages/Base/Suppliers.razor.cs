using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Suppliers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private ISupplierRepository? SupplierRepo { get; set; }

    private List<Supplier> SupplierList { get; set; } = new();
    private Supplier SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (SupplierRepo == null) return;
        SupplierList = await SupplierRepo.GetAllAsync();
    }

    private void AddSupplier()
    {
        var newSupplier = new Supplier
        {
            Code = $"S{DateTime.Now:HHmmss}",
            Name = "新供应商",
            Contact = "",
            Phone = "",
            Email = "",
            Address = "",
            Category = "普通供应商",
            CreditLevel = "A",
            Status = "正常",
            CreateTime = DateTime.Now
        };
        SupplierList.Insert(0, newSupplier);
    }

    private async Task OnSave(Supplier item, ItemChangedType type)
    {
        if (type == ItemChangedType.Add)
        {
            await SupplierRepo!.InsertAsync(item);
        }
        else
        {
            await SupplierRepo!.UpdateAsync(item);
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(Supplier item)
    {
        await SupplierRepo!.DeleteAsync(item.Id);
        await LoadDataAsync();
    }
}