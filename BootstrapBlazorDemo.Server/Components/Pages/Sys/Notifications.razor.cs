using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Notifications
{
    private static IEnumerable<int> PageItemsSource => new int[] { 20, 50, 100 };

    private Table<SysNotification>? NotificationTable { get; set; }

    [Inject]
    private IFreeSql? Fsql { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    private SysNotification SearchModel = new();

    private Modal? ViewModal { get; set; }

    private SysNotification? CurrentNotification { get; set; }

    private async Task<QueryData<SysNotification>> OnQueryAsync(QueryPageOptions options)
    {
        if (Fsql == null)
        {
            return new QueryData<SysNotification>();
        }

        var select = Fsql.Select<SysNotification>();

        if (!string.IsNullOrEmpty(options.SearchText))
        {
            select = select.Where(n => n.Title.Contains(options.SearchText) || n.Content.Contains(options.SearchText));
        }

        var total = (int)select.Count();

        var items = select.OrderByDescending(n => n.CreateTime)
            .Skip((options.PageIndex - 1) * options.PageItems)
            .Take(options.PageItems)
            .ToList();

        return new QueryData<SysNotification>
        {
            Items = items,
            TotalCount = total
        };
    }

    private async Task OnView(SysNotification notification)
    {
        CurrentNotification = notification;
        if (notification.Status == "未读")
        {
            await MarkRead(notification);
        }
        await ViewModal!.Show();
    }

    private async Task MarkRead(SysNotification notification)
    {
        if (Fsql == null) return;

        notification.Status = "已读";
        notification.ReadTime = DateTime.Now;
        await Fsql.Update<SysNotification>().SetSource(notification).ExecuteAffrowsAsync();
        await NotificationTable!.QueryAsync();
    }

    private async Task MarkAllRead()
    {
        if (Fsql == null) return;

        await Fsql.Update<SysNotification>()
            .Set(n => n.Status == "已读")
            .Set(n => n.ReadTime == DateTime.Now)
            .Where(n => n.Status == "未读")
            .ExecuteAffrowsAsync();

        await Toast!.Success("通知", "全部已标记为已读");
        await NotificationTable!.QueryAsync();
    }
}