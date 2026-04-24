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
    private List<SelectedItem> IconItems { get; set; } = new();

    private static readonly List<(string Value, string Text)> CommonIcons = new()
    {
        ("fa-solid fa-fw fa-home", "fa-home 首页"),
        ("fa-solid fa-fw fa-cog", "fa-cog 系统"),
        ("fa-solid fa-fw fa-user", "fa-user 用户"),
        ("fa-solid fa-fw fa-users", "fa-users 角色"),
        ("fa-solid fa-fw fa-bars", "fa-bars 菜单"),
        ("fa-solid fa-fw fa-list-alt", "fa-list-alt 枚举"),
        ("fa-solid fa-fw fa-cogs", "fa-cogs 参数"),
        ("fa-solid fa-fw fa-file", "fa-file 日志"),
        ("fa-solid fa-fw fa-clock", "fa-clock 定时任务"),
        ("fa-solid fa-fw fa-list", "fa-list 列表"),
        ("fa-solid fa-fw fa-file-text", "fa-file-text 文本"),
        ("fa-solid fa-fw fa-plug", "fa-plug 插件"),
        ("fa-solid fa-fw fa-folder", "fa-folder 档案"),
        ("fa-solid fa-fw fa-box", "fa-box 商品"),
        ("fa-solid fa-fw fa-building", "fa-building 客户"),
        ("fa-solid fa-fw fa-truck", "fa-truck 供应商"),
        ("fa-solid fa-fw fa-shopping-cart", "fa-shopping-cart 销售"),
        ("fa-solid fa-fw fa-wrench", "fa-wrench 设置"),
        ("fa-solid fa-fw fa-bell", "fa-bell 通知"),
        ("fa-solid fa-fw fa-save", "fa-save 保存"),
        ("fa-solid fa-fw fa-edit", "fa-edit 编辑"),
        ("fa-solid fa-fw fa-trash", "fa-trash 删除"),
        ("fa-solid fa-fw fa-plus", "fa-plus 添加"),
        ("fa-solid fa-fw fa-search", "fa-search 搜索"),
        ("fa-solid fa-fw fa-refresh", "fa-refresh 刷新"),
        ("fa-solid fa-fw fa-upload", "fa-upload 上传"),
        ("fa-solid fa-fw fa-download", "fa-download 下载"),
        ("fa-solid fa-fw fa-print", "fa-print 打印"),
        ("fa-solid fa-fw fa-excel", "fa-excel Excel"),
        ("fa-solid fa-fw fa-table", "fa-table 表格"),
        ("fa-solid fa-fw fa-chart-bar", "fa-chart-bar 图表"),
        ("fa-solid fa-fw fa-database", "fa-database 数据库"),
        ("fa-solid fa-fw fa-server", "fa-server 服务器"),
        ("fa-solid fa-fw fa-cloud", "fa-cloud 云"),
        ("fa-solid fa-fw fa-link", "fa-link 链接"),
        ("fa-solid fa-fw fa-power-off", "fa-power-off 开关"),
        ("fa-solid fa-fw fa-check", "fa-check 正确"),
        ("fa-solid fa-fw fa-times", "fa-times 关闭"),
        ("fa-solid fa-fw fa-question-circle", "fa-question-circle 帮助"),
    };

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (MenuRepo == null) return;

        AllMenus = await MenuRepo.GetAllAsync();
        BuildParentMenuItems();
        BuildIconItems();
    }

    private void BuildIconItems()
    {
        IconItems = CommonIcons.Select(i => new SelectedItem(i.Value, i.Text)).ToList();
    }

    private Task OnIconChanged(SelectedItem item)
    {
        return Task.CompletedTask;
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