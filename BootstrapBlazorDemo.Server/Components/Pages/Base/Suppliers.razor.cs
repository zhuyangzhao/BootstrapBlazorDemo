using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Suppliers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    private List<Supplier> SupplierList { get; set; } = new();
    private Supplier SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (fsql == null) return;
        SupplierList = await fsql.Select<Supplier>().ToListAsync();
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
            await fsql!.Insert(item).ExecuteAffrowsAsync();
        }
        else
        {
            await fsql!.Update<Supplier>().SetSource(item).ExecuteAffrowsAsync();
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(Supplier item)
    {
        await fsql!.Delete<Supplier>().Where(s => s.Id == item.Id).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }
}