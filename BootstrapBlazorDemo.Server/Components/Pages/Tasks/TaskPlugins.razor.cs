using BootstrapBlazor.Components;
using BootstrapBlazorDemo.Server.Services.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace BootstrapBlazorDemo.Server.Components.Pages.Tasks;

public partial class TaskPlugins
{
    private List<PluginFileInfo> PluginFiles { get; set; } = new();
    private string PluginPath { get; set; } = string.Empty;
    private string TempUploadPath { get; set; } = string.Empty;

    [Inject]
    private IPluginLoader? PluginLoader { get; set; }

    [Inject]
    private ToastService? ToastService { get; set; }

    private Table<PluginFileInfo>? PluginTable { get; set; }
    private bool IsUploading { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if (PluginLoader != null)
        {
            PluginPath = PluginLoader.GetPluginPath();
        }
        TempUploadPath = Path.Combine(Path.GetTempPath(), "plugin_uploads");
        if (!Directory.Exists(TempUploadPath))
        {
            Directory.CreateDirectory(TempUploadPath);
        }
    }

    private async Task<QueryData<PluginFileInfo>> OnQueryAsync(QueryPageOptions options)
    {
        await RefreshAsync();
        return new QueryData<PluginFileInfo>
        {
            Items = PluginFiles,
            TotalCount = PluginFiles.Count
        };
    }

    private async Task RefreshAsync()
    {
        if (PluginLoader != null)
        {
            PluginFiles = PluginLoader.GetPluginFiles();
        }
    }

    private async Task Refresh() => await PluginTable!.QueryAsync();

    private async Task OnUploadChange(UploadFile file)
    {
        if (PluginLoader == null) return;

        IsUploading = true;
        try
        {
            if (!file.OriginFileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "上传失败", Content = "只能上传 .dll 文件" });
                return;
            }

            var tempFileName = $"{Guid.NewGuid()}_{file.OriginFileName}";
            var tempFilePath = Path.Combine(TempUploadPath, tempFileName);

            var ret = await file.SaveToFileAsync(tempFilePath, 10 * 1024 * 1024);
            if (!ret)
            {
                await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "上传失败", Content = "文件保存失败" });
                return;
            }

            try
            {
                var validateResult = await PluginLoader.ValidatePluginAsync(new TempFileBrowserFile(tempFilePath, file.OriginFileName));
                if (!validateResult.IsValid)
                {
                    await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "插件无效", Content = validateResult.Message });
                    return;
                }

                var uploadResult = await PluginLoader.UploadPluginAsync(new TempFileBrowserFile(tempFilePath, file.OriginFileName));
                if (uploadResult.Success)
                {
                    await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "上传成功", Content = $"{uploadResult.Message} ({string.Join(", ", validateResult.ExecutorNames)})" });
                    await PluginTable!.QueryAsync();
                }
                else
                {
                    await ToastService!.Show(new ToastOption { Category = ToastCategory.Error, Title = "上传失败", Content = uploadResult.Message });
                }
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }
        finally
        {
            IsUploading = false;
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
        await PluginTable!.QueryAsync();
    }

    private async Task DeletePlugin(string fileName)
    {
        if (PluginLoader == null) return;

        var result = await PluginLoader.DeletePluginAsync(fileName);
        if (result.Success)
        {
            await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "删除成功", Content = result.Message });
            await PluginTable!.QueryAsync();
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
        await PluginTable!.QueryAsync();
        await ToastService!.Show(new ToastOption { Category = ToastCategory.Success, Title = "删除成功", Content = $"已删除 {items.Count()} 个插件" });
        return true;
    }

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F1} MB";
    }

    private class TempFileBrowserFile : IBrowserFile
    {
        private readonly string _filePath;
        private readonly string _fileName;

        public TempFileBrowserFile(string filePath, string fileName)
        {
            _filePath = filePath;
            _fileName = fileName;
        }

        public string Name => _fileName;
        public DateTimeOffset LastModified => DateTimeOffset.Now;
        public long Size => new FileInfo(_filePath).Length;
        public string ContentType => "application/octet-stream";

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            return new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
        }
    }
}