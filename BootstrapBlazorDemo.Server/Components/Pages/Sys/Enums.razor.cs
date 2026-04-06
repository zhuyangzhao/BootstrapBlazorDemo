using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Enums : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 10, 20, 30 };

    [Inject]
    private ISysEnumTypeRepository? EnumTypeRepo { get; set; }

    [Inject]
    private ISysEnumItemRepository? EnumItemRepo { get; set; }

    [Inject]
    private EnumCacheService? EnumCache { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    private List<SysEnumType> EnumTypeList { get; set; } = new();
    private List<SysEnumItem> SelectedItems { get; set; } = new();
    private SysEnumType? SelectedType { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (EnumTypeRepo == null) return;
        EnumTypeList = await EnumTypeRepo.GetAllAsync();
    }

    private async Task<QueryData<SysEnumType>> OnQueryEnumType(QueryPageOptions options)
    {
        if (EnumTypeRepo == null) return new QueryData<SysEnumType>();
        return await EnumTypeRepo.GetPagedAsync(options);
    }

    private async Task SelectType(SysEnumType type)
    {
        SelectedType = type;
        if (EnumItemRepo != null)
        {
            SelectedItems = await EnumItemRepo.GetByTypeIdAsync(type.Id);
        }
    }

    private async Task AddEnumType()
    {
        var newType = new SysEnumType
        {
            Name = "新枚举类型",
            Description = "",
            CreateTime = DateTime.Now
        };
        await EnumTypeRepo!.InsertAsync(newType);
        EnumCache?.Refresh();
        await LoadDataAsync();
    }

    private async Task<bool> OnSaveType(SysEnumType item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await EnumTypeRepo!.InsertAsync(item);
            }
            else
            {
                await EnumTypeRepo!.UpdateAsync(item);
            }
            EnumCache?.Refresh();
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task OnTypeRowEdit(SysEnumType item)
    {
        await Task.CompletedTask;
    }

    private async Task OnTypeRowDelete(SysEnumType item)
    {
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除枚举类型 [{item.Name}] 吗？\n这将同时删除该类型下的所有枚举项。");
        if (confirmed)
        {
            var items = await EnumItemRepo!.GetByTypeIdAsync(item.Id);
            foreach (var i in items)
            {
                await EnumItemRepo.DeleteAsync(i.Id);
            }
            await EnumTypeRepo!.DeleteAsync(item.Id);
            EnumCache?.Refresh();
            await LoadDataAsync();
        }
    }

    private async Task<bool> OnDeleteType(IEnumerable<SysEnumType> items)
    {
        var itemList = items.ToList();
        if (!itemList.Any()) return false;

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {itemList.Count} 个枚举类型吗？");
        if (!confirmed) return false;

        foreach (var item in itemList)
        {
            var enumItems = await EnumItemRepo!.GetByTypeIdAsync(item.Id);
            foreach (var ei in enumItems)
            {
                await EnumItemRepo.DeleteAsync(ei.Id);
            }
            await EnumTypeRepo!.DeleteAsync(item.Id);
        }
        EnumCache?.Refresh();
        await LoadDataAsync();
        return true;
    }

    private async Task AddEnumItem()
    {
        if (SelectedType == null) return;
        var newItem = new SysEnumItem
        {
            EnumTypeId = SelectedType.Id,
            Name = "新枚举项",
            Value = "",
            Sort = 0,
            CreateTime = DateTime.Now
        };
        await EnumItemRepo!.InsertAsync(newItem);
        await SelectType(SelectedType);
    }

    private async Task<bool> OnItemSave(SysEnumItem item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await EnumItemRepo!.InsertAsync(item);
            }
            else
            {
                await EnumItemRepo!.UpdateAsync(item);
            }
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task OnItemRowEdit(SysEnumItem item)
    {
        await Task.CompletedTask;
    }

    private async Task OnItemRowDelete(SysEnumItem item)
    {
        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除枚举项 [{item.Name}] 吗？");
        if (confirmed)
        {
            await EnumItemRepo!.DeleteAsync(item.Id);
            if (SelectedType != null)
            {
                await SelectType(SelectedType);
            }
        }
    }

    private async Task<bool> OnDeleteItem(IEnumerable<SysEnumItem> items)
    {
        var itemList = items.ToList();
        if (!itemList.Any()) return false;

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除选中的 {itemList.Count} 个枚举项吗？");
        if (!confirmed) return false;

        foreach (var item in itemList)
        {
            await EnumItemRepo!.DeleteAsync(item.Id);
        }
        if (SelectedType != null)
        {
            await SelectType(SelectedType);
        }
        return true;
    }
}