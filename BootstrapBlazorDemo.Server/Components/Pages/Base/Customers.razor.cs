using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Customers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private IFreeSql? fsql { get; set; }

    private List<Customer> CustomerList { get; set; } = new();
    private Customer SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (fsql == null) return;
        CustomerList = await fsql.Select<Customer>().ToListAsync();
    }

    private void AddCustomer()
    {
        var newCustomer = new Customer
        {
            Code = $"C{DateTime.Now:HHmmss}",
            Name = "新客户",
            Contact = "",
            Phone = "",
            Email = "",
            Address = "",
            Category = "普通客户",
            CreditLevel = "A",
            Status = "正常",
            CreateTime = DateTime.Now
        };
        CustomerList.Insert(0, newCustomer);
    }

    private async Task OnSave(Customer item, ItemChangedType type)
    {
        if (type == ItemChangedType.Add)
        {
            await fsql!.Insert(item).ExecuteAffrowsAsync();
        }
        else
        {
            await fsql!.Update<Customer>().SetSource(item).ExecuteAffrowsAsync();
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(Customer item)
    {
        await fsql!.Delete<Customer>().Where(c => c.Id == item.Id).ExecuteAffrowsAsync();
        await LoadDataAsync();
    }
}