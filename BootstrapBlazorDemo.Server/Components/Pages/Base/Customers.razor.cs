using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Base;

public partial class Customers : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 15, 20, 30 };

    [Inject]
    private ICustomerRepository? CustomerRepo { get; set; }

    private List<Customer> CustomerList { get; set; } = new();
    private Customer SearchModel = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (CustomerRepo == null) return;
        CustomerList = await CustomerRepo.GetAllAsync();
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
            await CustomerRepo!.InsertAsync(item);
        }
        else
        {
            await CustomerRepo!.UpdateAsync(item);
        }
        await LoadDataAsync();
    }

    private async Task OnDelete(Customer item)
    {
        await CustomerRepo!.DeleteAsync(item.Id);
        await LoadDataAsync();
    }
}