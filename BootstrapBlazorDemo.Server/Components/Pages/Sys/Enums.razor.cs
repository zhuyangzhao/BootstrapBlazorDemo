using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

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
    private DialogService? Dialog { get; set; }

    private List<SysEnumType> EnumTypeList { get; set; } = new();
    private List<SysEnumItem> SelectedItems { get; set; } = new();
    private List<SysEnumType> SelectedRows { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
        await LoadDefaultEnumItemsAsync();
    }

    private async Task LoadDataAsync()
    {
        if (EnumTypeRepo == null) return;
        EnumTypeList = await EnumTypeRepo.GetAllAsync();
    }

    private async Task LoadDefaultEnumItemsAsync()
    {
        if (EnumTypeList.Count > 0 && EnumItemRepo != null)
        {
            var firstType = EnumTypeList.First();
            SelectedRows = new List<SysEnumType> { firstType };
            SelectedItems = await EnumItemRepo.GetByTypeIdAsync(firstType.Id);
        }
    }

    private bool DisableExtendDeleteButtonCallback(SysEnumType item) => item.IsSystem;

    private bool DisableExtendEditButtonCallback(SysEnumType item) => item.IsSystem;

    private bool DisableItemDeleteButtonCallback(SysEnumItem item)
    {
        if (SelectedRows.Count != 1) return false;
        var selectedType = SelectedRows.First();
        return selectedType.IsSystem;
    }

    private async Task OnRowClick(SysEnumType row)
    {
        SelectedItems = await EnumItemRepo!.GetByTypeIdAsync(row.Id);
        SelectedRows = new List<SysEnumType> { row };
        await InvokeAsync(StateHasChanged);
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
            await LoadDataAsync();
            await InvokeAsync(StateHasChanged);
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task<bool> OnDeleteType(IEnumerable<SysEnumType> items)
    {
        var itemList = items.ToList();
        if (!itemList.Any()) return false;

        if (itemList.Any(i => i.IsSystem))
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = "系统预制枚举档案不允许删除！"
            });
            return false;
        }

        foreach (var item in itemList)
        {
            var enumItems = await EnumItemRepo!.GetByTypeIdAsync(item.Id);
            if (enumItems.Any())
            {
                await Swal!.Show(new SwalOption
                {
                    Category = SwalCategory.Warning,
                    Title = "无法删除",
                    Content = $"枚举类型 [{item.Name}] 下存在 {enumItems.Count} 个枚举项，请先删除枚举项！"
                });
                return false;
            }
        }

        foreach (var item in itemList)
        {
            await EnumTypeRepo!.DeleteAsync(item.Id);
        }
        return true;
    }

    private async Task OnAfterDeleteType(IEnumerable<SysEnumType> items)
    {
        var itemList = items.ToList();
        if (SelectedRows.Any(r => itemList.Any(i => i.Id == r.Id)))
        {
            SelectedRows = new List<SysEnumType>();
            SelectedItems = new List<SysEnumItem>();
        }
        EnumCache?.Refresh();
        await LoadDataAsync();
        await InvokeAsync(StateHasChanged);
    }

    private async Task AddEnumItem()
    {
        if (SelectedRows == null || SelectedRows.Count != 1)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "提示",
                Content = "请先选择一个枚举档案！"
            });
            return;
        }
        await ShowItemDialog(null);
    }

    private async Task ShowItemDialog(SysEnumItem? item)
    {
        var selectedType = SelectedRows.First();
        var isAdd = item == null;
        var option = new DialogOption
        {
            Title = isAdd ? $"新增枚举项 - {selectedType.Name}" : "编辑枚举项",
            Size = Size.Small,
            ShowFooter = false
        };

        var newItem = item ?? new SysEnumItem
        {
            EnumTypeId = selectedType.Id,
            Sort = 0,
            CreateTime = DateTime.Now
        };

        var parameters = new Dictionary<string, object?>
        {
            [nameof(EnumItemEdit.Model)] = newItem,
            [nameof(EnumItemEdit.EnumTypeName)] = selectedType.Name,
            [nameof(EnumItemEdit.OnSave)] = new Func<SysEnumItem, Task<bool>>(async m => await OnItemSave(m, isAdd ? ItemChangedType.Add : ItemChangedType.Update))
        };

        option.Component = BootstrapDynamicComponent.CreateComponent<EnumItemEdit>(parameters);
        await Dialog!.Show(option);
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
            if (SelectedRows.Count == 1)
            {
                var typeId = SelectedRows.First().Id;
                SelectedItems = await EnumItemRepo!.GetByTypeIdAsync(typeId);
            }
            await InvokeAsync(StateHasChanged);
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task<bool> OnDeleteItem(IEnumerable<SysEnumItem> items)
    {
        var itemList = items.ToList();
        if (!itemList.Any()) return false;

        if (SelectedRows.Count == 1 && SelectedRows.First().IsSystem)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = "系统预制枚举档案下的枚举项不允许删除！"
            });
            return false;
        }

        foreach (var item in itemList)
        {
            await EnumItemRepo!.DeleteAsync(item.Id);
        }
        return true;
    }

    private async Task OnAfterDeleteItem(IEnumerable<SysEnumItem> items)
    {
        if (SelectedRows.Count == 1)
        {
            var typeId = SelectedRows.First().Id;
            SelectedItems = await EnumItemRepo!.GetByTypeIdAsync(typeId);
        }
        await InvokeAsync(StateHasChanged);
    }
}