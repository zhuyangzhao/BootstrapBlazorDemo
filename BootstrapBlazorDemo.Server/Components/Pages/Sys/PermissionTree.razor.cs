using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class PermissionTree : ComponentBase
{
    [Parameter]
    public List<TreeItem> MenuItems { get; set; } = new();

    [Parameter]
    public List<int> SelectedMenuIds { get; set; } = new();

    [Parameter]
    public Func<List<int>, Task<bool>>? OnSave { get; set; }

    [CascadingParameter]
    private Func<Task>? CloseDialogAsync { get; set; }

    private List<TreeViewItem<TreeItem>> _treeItems = new();
    private List<int> _checkedMenuIds = new();

    protected override void OnInitialized()
    {
        base.OnInitialized();
        _checkedMenuIds = SelectedMenuIds.ToList();
        _treeItems = BuildTreeViewItems(MenuItems, SelectedMenuIds, true);
    }

    private List<TreeViewItem<TreeItem>> GetTreeItems() => _treeItems;

    private List<TreeViewItem<TreeItem>> BuildTreeViewItems(List<TreeItem> items, List<int> selectedIds, bool isExpanded = false)
    {
        var result = new List<TreeViewItem<TreeItem>>();
        foreach (var item in items)
        {
            var key = item.Key?.ToString();
            var isSelected = !string.IsNullOrEmpty(key) && int.TryParse(key, out var id) && selectedIds.Contains(id);
            
            var treeItem = new TreeViewItem<TreeItem>(item)
            {
                Text = item.Text,
                Icon = item.Icon,
                CheckedState = isSelected ? CheckboxState.Checked : CheckboxState.UnChecked,
                IsExpand = isExpanded
            };
            
            if (item.Items?.Any() == true)
            {
                treeItem.Items = BuildTreeViewItems(item.Items.ToList(), selectedIds, true);
            }
            
            result.Add(treeItem);
        }
        return result;
    }

    private Task OnTreeItemChecked(List<TreeViewItem<TreeItem>> checkedItems)
    {
        var checkedIds = checkedItems
            .Where(i => i.Value != null && int.TryParse(i.Value.Key?.ToString(), out var id))
            .Select(i => int.Parse(i.Value!.Key!.ToString()!))
            .ToList();
        
        _checkedMenuIds = checkedIds;
        
        CascadeSelectParents(_treeItems, checkedIds);
        
        StateHasChanged();
        return Task.CompletedTask;
    }

    private void CascadeSelectParents(List<TreeViewItem<TreeItem>> items, List<int> checkedIds)
    {
        foreach (var item in items)
        {
            if (item.Items?.Any() == true)
            {
                var childIds = GetAllChildIds(item.Items);
                var allChecked = childIds.All(id => checkedIds.Contains(id));
                var anyChecked = childIds.Any(id => checkedIds.Contains(id));
                
                if (allChecked)
                {
                    item.CheckedState = CheckboxState.Checked;
                    if (!checkedIds.Contains(GetItemId(item)))
                    {
                        checkedIds.Add(GetItemId(item));
                    }
                }
                else if (anyChecked)
                {
                    item.CheckedState = CheckboxState.Indeterminate;
                }
                else
                {
                    item.CheckedState = CheckboxState.UnChecked;
                }
                
                CascadeSelectParents(item.Items, checkedIds);
            }
        }
    }

    private int GetItemId(TreeViewItem<TreeItem> item)
    {
        if (item.Value?.Key != null && int.TryParse(item.Value.Key.ToString(), out var id))
        {
            return id;
        }
        return 0;
    }

    private List<int> GetAllChildIds(List<TreeViewItem<TreeItem>> items)
    {
        var ids = new List<int>();
        foreach (var item in items)
        {
            if (item.Value?.Key != null && int.TryParse(item.Value.Key.ToString(), out var id))
            {
                ids.Add(id);
            }
            if (item.Items?.Any() == true)
            {
                ids.AddRange(GetAllChildIds(item.Items));
            }
        }
        return ids;
    }

    private async Task Save()
    {
        if (OnSave != null)
        {
            await OnSave(_checkedMenuIds);
        }
        if (CloseDialogAsync != null)
        {
            await CloseDialogAsync();
        }
    }

    private async Task Cancel()
    {
        if (CloseDialogAsync != null)
        {
            await CloseDialogAsync();
        }
    }
}