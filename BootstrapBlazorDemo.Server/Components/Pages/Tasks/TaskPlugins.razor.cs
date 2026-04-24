using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Services.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BootstrapBlazorDemo.Server.Components.Pages.Tasks;

public partial class TaskPlugins
{
    private List<PluginFileInfo> PluginFiles { get; set; } = new();
    private string PluginPath { get; set; } = string.Empty;

    [Inject]
    private IPluginLoader? PluginLoader { get; set; }

    [Inject]
    private ToastService? ToastService { get; set; }

    private Table<PluginFileInfo>? PluginTable { get; set; }
    private IBrowserFile? SelectedFile { get; set; }
    private bool IsUploading { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if (PluginLoader != null)
        {
            PluginPath = PluginLoader.GetPluginPath();
        }
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (PluginLoader != null)
        {
            PluginFiles = PluginLoader.GetPluginFiles();
        }
    }

    private void Refresh() => _ = RefreshAsync();

    private async Task UploadFile()
    {
        if (SelectedFile == null || PluginLoader == null) return;

        IsUploading = true;
        try
        {
            var result = await PluginLoader.UploadPluginAsync(SelectedFile);
            if (result.Success)
            {
                await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "上传成功", Content = result.Message });
                await RefreshAsync();
            }
            else
            {
                await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "上传失败", Content = result.Message });
            }
        }
        finally
        {
            IsUploading = false;
            SelectedFile = null;
        }
    }

    private void OpenFolder()
    {
        if (!string.IsNullOrEmpty(PluginPath))
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", PluginPath);
            }
            catch { }
        }
    }

    private async Task OnUploadChange(UploadFile file)
    {
        SelectedFile = new UploadFileBrowserFile(file);
        await UploadFile();
    }

    private async Task TogglePlugin(string fileName, bool enabled)
    {
        if (PluginLoader == null) return;

        if (enabled)
        {
            PluginLoader.EnablePlugin(fileName);
            await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "启用成功", Content = $"插件 {fileName} 已启用" });
        }
        else
        {
            PluginLoader.DisablePlugin(fileName);
            await ToastService!.Show(new ToastOption { Category = ToastCategory.Warning, Title = "禁用成功", Content = $"插件 {fileName} 已禁用" });
        }
        await RefreshAsync();
    }

    private async Task DeletePlugin(string fileName)
    {
        if (PluginLoader == null) return;

        var result = await PluginLoader.DeletePluginAsync(fileName);
        if (result.Success)
        {
            await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "删除成功", Content = result.Message });
            await RefreshAsync();
        }
        else
        {
            await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "删除失败", Content = result.Message });
        }
    }

    private async Task<bool> OnDeleteSelected(IEnumerable<PluginFileInfo> items)
    {
        if (PluginLoader == null) return false;

        foreach (var item in items)
        {
            await PluginLoader.DeletePluginAsync(item.FileName);
        }
        await RefreshAsync();
        await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "删除成功", Content = $"已删除 {items.Count()} 个插件" });
        return true;
    }

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F1} MB";
    }

    private class UploadFileBrowserFile : IBrowserFile
    {
        private readonly UploadFile _file;

        public UploadFileBrowserFile(UploadFile file) => _file = file;

        public string Name => _file.FileName ?? "";
        public DateTimeOffset LastModified => DateTimeOffset.Now;
        public long Size => _file.Size;
        public string ContentType => "application/octet-stream";

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            return new MemoryStream();
        }
    }
}