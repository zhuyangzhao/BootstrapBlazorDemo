using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BootstrapBlazorDemo.Server.Components.Components;

public abstract class TablePageBase<TModel> : ComponentBase 
    where TModel : class, new()
{
    protected static IEnumerable<int> PageItemsSource { get; } = new int[] { 15, 20, 30 };

    protected Table<TModel>? TableRef { get; set; }

    [Inject]
    protected IJSRuntime? JsRuntime { get; set; }

    [Inject]
    protected SwalService? Swal { get; set; }

    protected abstract Task<List<TModel>> GetAllAsync();

    protected abstract Task<QueryData<TModel>> GetPagedAsync(QueryPageOptions options);

    protected abstract Task<bool> InsertAsync(TModel entity);

    protected abstract Task<bool> UpdateAsync(TModel entity);

    protected abstract Task<bool> DeleteAsync(int id);

    protected virtual Task<QueryData<TModel>> OnQueryAsync(QueryPageOptions options)
    {
        return GetPagedAsync(options);
    }

    protected virtual Task OnAddClick()
    {
        return TableRef?.AddAsync() ?? Task.CompletedTask;
    }

    protected virtual async Task OnEditClick()
    {
        if (TableRef?.SelectedRows.Any() == true)
        {
            await TableRef.EditAsync();
        }
    }

    protected virtual async Task OnDeleteClick()
    {
        if (TableRef?.SelectedRows.Any() != true) return;

        var selectedRows = TableRef.SelectedRows.ToList();
        var (canDelete, message) = await CanDeleteBatchAsync(selectedRows);

        if (!canDelete)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = message
            });
            return;
        }

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", 
            $"确定要删除选中的 {selectedRows.Count} 项吗？");
        
        if (confirmed)
        {
            await ExecuteDelete(selectedRows);
        }
    }

    protected virtual Task OnRowEdit(TModel item)
    {
        return TableRef?.EditAsync() ?? Task.CompletedTask;
    }

    protected virtual async Task OnRowDelete(TModel item)
    {
        var (canDelete, message) = CanDelete(item);
        
        if (!canDelete)
        {
            await Swal!.Show(new SwalOption
            {
                Category = SwalCategory.Warning,
                Title = "无法删除",
                Content = message
            });
            return;
        }

        var confirmed = await JsRuntime!.InvokeAsync<bool>("confirm", 
            GetDeleteConfirmMessage(item));
        
        if (confirmed)
        {
            await ExecuteDelete(new List<TModel> { item });
        }
    }

    protected virtual async Task ExecuteDelete(List<TModel> items)
    {
        try
        {
            foreach (var item in items)
            {
                var id = (int)item.GetType().GetProperty("Id")!.GetValue(item)!;
                await DeleteAsync(id);
            }
            await TableRef?.QueryAsync()!;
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

    protected virtual async Task<bool> OnSaveAsync(TModel item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                await InsertAsync(item);
            }
            else
            {
                await UpdateAsync(item);
            }
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    protected virtual string GetDeleteConfirmMessage(TModel item)
    {
        return "确定要删除吗？";
    }

    protected virtual (bool canDelete, string message) CanDelete(TModel item)
    {
        return (true, "");
    }

    protected virtual Task<(bool canDelete, string message)> CanDeleteBatchAsync(List<TModel> items)
    {
        return Task.FromResult<(bool, string)>((true, ""));
    }

    protected virtual Task BeforeSaveAsync(TModel item, ItemChangedType type)
    {
        return Task.CompletedTask;
    }
}