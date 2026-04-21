using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BootstrapBlazorDemo.Server.Components.Pages.Sys;

public partial class Settings : ComponentBase
{
    [Inject]
    private SysConfigService? ConfigService { get; set; }

    [Inject]
    private ToastService? Toast { get; set; }

    public AppSettingsModel SettingsModel { get; set; } = new();

    protected override void OnInitialized()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        SettingsModel.Title = ConfigService?.GetValue("Title", "BootstrapBlazor 管理后台") ?? "BootstrapBlazor 管理后台";
        SettingsModel.EnableSidebar = ConfigService?.GetValue("EnableSidebar", "true") == "true";
        SettingsModel.EnableHeader = ConfigService?.GetValue("EnableHeader", "true") == "true";
        SettingsModel.EnableFooter = ConfigService?.GetValue("EnableFooter", "true") == "true";
        SettingsModel.IsFixedHeader = ConfigService?.GetValue("IsFixedHeader", "false") == "true";
        SettingsModel.LogRetentionDays = int.Parse(ConfigService?.GetValue("LogRetentionDays", "30") ?? "30");
        SettingsModel.MaxLogCount = int.Parse(ConfigService?.GetValue("MaxLogCount", "10000") ?? "10000");
        SettingsModel.EnableAutoLogout = ConfigService?.GetValue("EnableAutoLogout", "false") == "true";
        SettingsModel.AutoLogoutMinutes = int.Parse(ConfigService?.GetValue("AutoLogoutMinutes", "30") ?? "30");
    }

    private async Task OnSaveTitle(EditContext context)
    {
        await SaveConfigAsync("Title", SettingsModel.Title);
        await ShowToast("系统标题", true);
    }

    private async Task OnSaveConfig(EditContext context)
    {
        await SaveConfigAsync("EnableSidebar", SettingsModel.EnableSidebar.ToString().ToLower());
        await SaveConfigAsync("EnableHeader", SettingsModel.EnableHeader.ToString().ToLower());
        await SaveConfigAsync("EnableFooter", SettingsModel.EnableFooter.ToString().ToLower());
        await SaveConfigAsync("IsFixedHeader", SettingsModel.IsFixedHeader.ToString().ToLower());
        await ShowToast("系统配置", true);
    }

    private async Task OnSaveLogRetention(EditContext context)
    {
        await SaveConfigAsync("LogRetentionDays", SettingsModel.LogRetentionDays.ToString());
        await SaveConfigAsync("MaxLogCount", SettingsModel.MaxLogCount.ToString());
        await ShowToast("日志设置", true);
    }

    private async Task OnSaveSecurity(EditContext context)
    {
        await SaveConfigAsync("EnableAutoLogout", SettingsModel.EnableAutoLogout.ToString().ToLower());
        await SaveConfigAsync("AutoLogoutMinutes", SettingsModel.AutoLogoutMinutes.ToString());
        await ShowToast("安全设置", true);
    }

    private async Task SaveConfigAsync(string name, string value)
    {
        await ConfigService!.SaveConfigAsync(name, value);
    }

    private async Task ShowToast(string title, bool success)
    {
        if (success)
        {
            await Toast!.Success(title, $"{title}保存成功");
        }
        else
        {
            await Toast!.Error(title, $"{title}保存失败");
        }
    }

    public class AppSettingsModel
    {
        public string Title { get; set; } = "";
        public bool EnableSidebar { get; set; } = true;
        public bool EnableHeader { get; set; } = true;
        public bool EnableFooter { get; set; } = true;
        public bool IsFixedHeader { get; set; }
        public int LogRetentionDays { get; set; } = 30;
        public int MaxLogCount { get; set; } = 10000;
        public bool EnableAutoLogout { get; set; }
        public int AutoLogoutMinutes { get; set; } = 30;
    }
}