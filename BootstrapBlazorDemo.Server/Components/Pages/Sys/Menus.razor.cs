using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Menus : ComponentBase
{
    [Inject]
    private ISysMenuRepository? MenuRepo { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    private List<SysMenu> AllMenus { get; set; } = new();
    private List<SelectedItem> ParentMenuItems { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (MenuRepo == null) return;

        AllMenus = await MenuRepo.GetAllAsync();
        BuildParentMenuItems();
    }

    private void BuildParentMenuItems()
    {
        var items = new List<SelectedItem> { new("0", "无（顶级菜单）") };

        foreach (var menu in AllMenus.Where(m => m.ParentId == 0).OrderBy(m => m.Sort))
        {
            items.Add(new SelectedItem(menu.Id.ToString(), $"├ {menu.Text}"));
            AddChildItems(items, menu.Id, 1);
        }

        ParentMenuItems = items;
    }

    private void AddChildItems(List<SelectedItem> items, int parentId, int level)
    {
        var prefix = new string('　', level) + "├";
        foreach (var menu in AllMenus.Where(m => m.ParentId == parentId).OrderBy(m => m.Sort))
        {
            items.Add(new SelectedItem(menu.Id.ToString(), $"{prefix} {menu.Text}"));
            AddChildItems(items, menu.Id, level + 1);
        }
    }

    private async Task<QueryData<SysMenu>> OnQueryAsync(QueryPageOptions options)
    {
        await LoadDataAsync();

        var rootMenus = AllMenus.Where(m => m.ParentId == 0).OrderBy(m => m.Sort).ToList();

        foreach (var item in rootMenus)
        {
            item.Children = AllMenus.Where(m => m.ParentId == item.Id).OrderBy(m => m.Sort).ToList();
        }

        return new QueryData<SysMenu>
        {
            Items = rootMenus,
            TotalCount = rootMenus.Count,
            IsSorted = false,
            IsFiltered = false,
            IsSearch = false
        };
    }

    private async Task<IEnumerable<TableTreeNode<SysMenu>>> OnTreeExpand(SysMenu menu)
    {
        var children = AllMenus.Where(m => m.ParentId == menu.Id).OrderBy(m => m.Sort);
        return children.Select(i => new TableTreeNode<SysMenu>(i)).AsEnumerable();
    }

    private Task<IEnumerable<TableTreeNode<SysMenu>>> TreeNodeConverter(IEnumerable<SysMenu> items)
    {
        var ret = BuildTreeNodes(items, 0);
        return Task.FromResult(ret);

        IEnumerable<TableTreeNode<SysMenu>> BuildTreeNodes(IEnumerable<SysMenu> items, int parentId)
        {
            var ret = new List<TableTreeNode<SysMenu>>();
            ret.AddRange(items.Where(i => i.ParentId == parentId).Select((menu, index) => new TableTreeNode<SysMenu>(menu)
            {
                HasChildren = AllMenus.Any(i => i.ParentId == menu.Id),
                IsExpand = AllMenus.Any(i => i.ParentId == menu.Id),
                Items = BuildTreeNodes(AllMenus, menu.Id)
            }));
            return ret;
        }
    }

    private bool ModelEqualityComparer(SysMenu x, SysMenu y) => x.Id == y.Id;

    private async Task<bool> OnSaveAsync(SysMenu item, ItemChangedType type)
    {
        try
        {
            if (type == ItemChangedType.Add)
            {
                item.CreateTime = DateTime.Now;
                item.IsVisible = true;
                await MenuRepo!.InsertAsync(item);
            }
            else
            {
                if (!item.IsVisible)
                {
                    await HideChildMenusAsync(item.Id);
                }
                await MenuRepo!.UpdateAsync(item);
            }
            await LoadDataAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            return false;
        }
    }

    private async Task HideChildMenusAsync(int parentId)
    {
        var childMenus = AllMenus.Where(m => m.ParentId == parentId).ToList();
        foreach (var child in childMenus)
        {
            child.IsVisible = false;
            await MenuRepo!.UpdateAsync(child);
            await HideChildMenusAsync(child.Id);
        }
    }

    private async Task<bool> OnDelete(IEnumerable<SysMenu> items)
    {
        foreach (var item in items)
        {
            await MenuRepo!.DeleteAsync(item.Id);
        }
        await LoadDataAsync();
        return true;
    }
}