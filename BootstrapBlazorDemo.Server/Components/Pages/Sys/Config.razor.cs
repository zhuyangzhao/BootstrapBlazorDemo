using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Config : ComponentBase
{
    private static IEnumerable<int> PageItemsSource => new int[] { 10, 20, 30 };

    [Inject]
    private ISysConfigRepository? ConfigRepo { get; set; }

    [Inject]
    private IJSRuntime? JsRuntime { get; set; }

    [Inject]
    private SysConfigService? ConfigService { get; set; }

    [Inject]
    private SwalService? Swal { get; set; }

    private Table<SysConfig>? ConfigTable { get; set; }

    private async Task<QueryData<SysConfig>> OnQueryAsync(QueryPageOptions options)
    {
        if (ConfigRepo == null)
        {
            return new QueryData<SysConfig>();
        }

        return await ConfigRepo.GetPagedAsync(options);
    }

    private async Task OnAddClick()
    {
        await ConfigTable?.AddAsync()!;
    }

    private async Task OnEditClick()
    {
        if (ConfigTable?.SelectedRows.Any() == true)
        {
            await ConfigTable.EditAsync();
        }
    }

    private async Task OnDeleteClick()
    {
        if (ConfigTable?.SelectedRows.Any() != true) return;

        var selectedRows = ConfigTable.SelectedRows.ToList();

        var hasSystem = selectedRows.Any(c => c.IsSystem);
        if (hasSystem)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = "预制参数不允许删除，请取消选择后再试"
            });
            return;
        }

        var confirmed = await JsRuntime.InvokeAsync<bool>("confirm", $"确定要删除选中的 {selectedRows.Count} 项参数吗？");
        if (confirmed)
        {
            await ExecuteDelete(selectedRows);
        }
    }

    private async Task OnRowEdit(SysConfig item)
    {
        await ConfigTable?.EditAsync()!;
    }

    private async Task OnRowDelete(SysConfig item)
    {
        if (item.IsSystem)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = "预制参数不允许删除"
            });
            return;
        }

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", $"确定要删除参数 [{item.Name}] 吗？");
        if (confirmed)
        {
            await ExecuteDelete(new List<SysConfig> { item });
        }
    }

    private async Task ExecuteDelete(List<SysConfig> items)
    {
        try
        {
            foreach (var item in items)
            {
                await ConfigRepo!.DeleteAsync(item.Id);
            }
            ConfigService?.Refresh();
            await ConfigTable?.QueryAsync()!;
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

    private async Task<bool> OnSaveAsync(SysConfig item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await ConfigRepo!.InsertAsync(item);
            }
            else
            {
                await ConfigRepo!.UpdateAsync(item);
            }
            ConfigService?.Refresh();
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }
}