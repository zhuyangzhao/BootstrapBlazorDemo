using BootstrapBlazorDemo.Server.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;

namespace BootstrapBlazorDemo.Server.Services.Tasks;

public class PluginLoader : IPluginLoader
{
    private readonly ILogger<PluginLoader> _logger;
    private readonly List<ITaskExecutor> _plugins = new();
    private readonly Dictionary<string, string> _loadErrors = new();
    private readonly Dictionary<string, PluginState> _pluginStates = new();
    private readonly string _pluginPath;
    private readonly string _stateFilePath;
    private readonly object _lock = new();

    public PluginLoader(ILogger<PluginLoader> logger, IConfiguration config)
    {
        _logger = logger;
        _pluginPath = config["PluginPath"] ?? Path.Combine(AppContext.BaseDirectory, "plugins");
        _stateFilePath = Path.Combine(_pluginPath, "plugins.json");
        Directory.CreateDirectory(_pluginPath);
        
        LoadPluginStates();
        LoadPlugins(_pluginPath);
    }

    public string GetPluginPath() => _pluginPath;

    private void LoadPluginStates()
    {
        try
        {
            if (File.Exists(_stateFilePath))
            {
                var json = File.ReadAllText(_stateFilePath);
                var states = JsonSerializer.Deserialize<Dictionary<string, PluginState>>(json);
                if (states != null)
                {
                    _pluginStates.Clear();
                    foreach (var kvp in states)
                    {
                        _pluginStates[kvp.Key] = kvp.Value;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载插件状态失败");
        }
    }

    private void SavePluginStates()
    {
        try
        {
            var json = JsonSerializer.Serialize(_pluginStates, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_stateFilePath, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存插件状态失败");
        }
    }

    public IEnumerable<ITaskExecutor> LoadPlugins(string pluginPath)
    {
        lock (_lock)
        {
            _plugins.Clear();
            _loadErrors.Clear();
            return LoadPluginsInternal(pluginPath);
        }
    }

    private IEnumerable<ITaskExecutor> LoadPluginsInternal(string pluginPath)
    {
        if (!Directory.Exists(pluginPath))
        {
            _logger.LogWarning("插件目录不存在: {Path}", pluginPath);
            return _plugins;
        }

        var dllFiles = Directory.GetFiles(pluginPath, "*.dll");
        foreach (var dll in dllFiles)
        {
            var fileName = Path.GetFileName(dll);
            
            if (!_pluginStates.TryGetValue(fileName, out var state) || !state.Enabled)
            {
                _logger.LogInformation("插件 {FileName} 未启用，跳过加载", fileName);
                continue;
            }

            try
            {
                var assembly = Assembly.LoadFrom(dll);
                var types = assembly.GetTypes()
                    .Where(t => typeof(ITaskExecutor).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in types)
                {
                    var executor = (ITaskExecutor?)Activator.CreateInstance(type);
                    if (executor != null)
                    {
                        _plugins.Add(executor);
                        _logger.LogInformation("已加载插件: {Name}", executor.Name);
                    }
                }

                if (_loadErrors.ContainsKey(fileName))
                {
                    _loadErrors.Remove(fileName);
                }
            }
            catch (Exception ex)
            {
                var errorMsg = ex.Message;
                if (ex is System.IO.IOException)
                {
                    errorMsg = "文件被占用";
                }
                else if (ex is BadImageFormatException)
                {
                    errorMsg = "无效的 DLL";
                }

                _loadErrors[fileName] = errorMsg;
                _logger.LogError(ex, "加载插件失败: {Path}", dll);
            }
        }

        return _plugins;
    }

    public void ScanAndLoad(string pluginPath)
    {
        LoadPlugins(pluginPath);
    }

    public IEnumerable<ITaskExecutor> GetAllExecutors()
    {
        lock (_lock)
        {
            return _plugins.ToList();
        }
    }

    public List<PluginFileInfo> GetPluginFiles()
    {
        var files = new List<PluginFileInfo>();
        if (!Directory.Exists(_pluginPath))
            return files;

        var loadedFileNames = _plugins.Select(p => p.GetType().Assembly.GetName().Name + ".dll").ToHashSet();
        var pluginExecutors = _plugins.GroupBy(p => p.GetType().Assembly.GetName().Name + ".dll")
            .ToDictionary(g => g.Key, g => g.Select(p => p.Name).ToList());

        foreach (var file in Directory.GetFiles(_pluginPath, "*.dll"))
        {
            var fileInfo = new FileInfo(file);
            var fileName = fileInfo.Name;
            
            var state = _pluginStates.GetValueOrDefault(fileName);
            var isEnabled = state?.Enabled ?? false;
            var isLoaded = loadedFileNames.Contains(fileName) || IsDllLoaded(fileName);

            files.Add(new PluginFileInfo
            {
                FileName = fileName,
                FullPath = fileInfo.FullName,
                Size = fileInfo.Length,
                UploadTime = fileInfo.CreationTime,
                IsLoaded = isEnabled && isLoaded,
                IsEnabled = isEnabled,
                ErrorMessage = _loadErrors.GetValueOrDefault(fileName),
                ExecutorNames = pluginExecutors.GetValueOrDefault(fileName, new List<string>())
            });
        }

        return files.OrderByDescending(f => f.UploadTime).ToList();
    }

    private bool IsDllLoaded(string fileName)
    {
        var dllName = Path.GetFileNameWithoutExtension(fileName);
        return _plugins.Any(p => p.GetType().Assembly.GetName().Name == dllName);
    }

    public async Task<(bool Success, string Message)> UploadPluginAsync(IBrowserFile file)
    {
        try
        {
            if (!file.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "只能上传 .dll 文件");
            }

            var filePath = Path.Combine(_pluginPath, file.Name);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024).CopyToAsync(stream);

            _pluginStates[file.Name] = new PluginState { Enabled = false };
            SavePluginStates();

            _logger.LogInformation("已上传插件: {FileName}", file.Name);

            return (true, "上传成功，插件默认为禁用状态");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "上传插件失败");
            return (false, $"上传失败: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> DeletePluginAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_pluginPath, fileName);
            if (!File.Exists(filePath))
            {
                return (false, "文件不存在");
            }

            _pluginStates.Remove(fileName);
            SavePluginStates();

            await Task.Run(() => File.Delete(filePath));

            _logger.LogInformation("已删除插件: {FileName}", fileName);

            ReloadPlugins();

            return (true, "删除成功");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除插件失败");
            return (false, $"删除失败: {ex.Message}");
        }
    }

    public void ReloadPlugins()
    {
        lock (_lock)
        {
            _loadErrors.Clear();
            _plugins.Clear();
            LoadPluginsInternal(_pluginPath);
            _logger.LogInformation("插件已重新加载");
        }
    }

    public void EnablePlugin(string fileName)
    {
        if (!_pluginStates.ContainsKey(fileName))
        {
            _pluginStates[fileName] = new PluginState();
        }
        _pluginStates[fileName].Enabled = true;
        SavePluginStates();
        ReloadPlugins();
        _logger.LogInformation("已启用插件: {FileName}", fileName);
    }

    public void DisablePlugin(string fileName)
    {
        if (_pluginStates.ContainsKey(fileName))
        {
            _pluginStates[fileName].Enabled = false;
            SavePluginStates();
        }
        ReloadPlugins();
        _logger.LogInformation("已禁用插件: {FileName}", fileName);
    }

    public bool IsPluginEnabled(string fileName)
    {
        return _pluginStates.TryGetValue(fileName, out var state) && state.Enabled;
    }

    public async Task<(bool IsValid, string Message, List<string> ExecutorNames)> ValidatePluginAsync(IBrowserFile file)
    {
        var executorNames = new List<string>();

        try
        {
            if (!file.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "只能上传 .dll 文件", executorNames);
            }

            await using var fileStream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            using var memoryStream = new MemoryStream();
            await fileStream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            var loadContext = new PluginValidationLoadContext();
            var assembly = loadContext.LoadFromStream(memoryStream);
            var types = assembly.GetTypes();
            var validTypes = types.Where(t => typeof(ITaskExecutor).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract).ToList();

            loadContext.Unload();

            if (validTypes.Count == 0)
            {
                return (false, "该 DLL 未实现 ITaskExecutor 接口，不是有效的任务插件", executorNames);
            }

            executorNames = validTypes.Select(t => t.Name).ToList();
            return (true, $"验证通过，发现 {executorNames.Count} 个任务执行器", executorNames);
        }
        catch (System.Reflection.ReflectionTypeLoadException ex)
        {
            var loaderExceptions = ex.LoaderExceptions.Select(e => e?.Message).Where(m => m != null).ToList();
            return (false, $"DLL 包含无法加载的类型: {string.Join("; ", loaderExceptions)}", executorNames);
        }
        catch (BadImageFormatException)
        {
            return (false, "无效的 DLL 格式，可能是 32 位或其他不兼容的二进制文件", executorNames);
        }
        catch (Exception ex)
        {
            return (false, $"验证失败: {ex.Message}", executorNames);
        }
    }
}

public class PluginState
{
    public bool Enabled { get; set; }
}

internal class PluginValidationLoadContext : System.Runtime.Loader.AssemblyLoadContext
{
    public PluginValidationLoadContext() : base(isCollectible: true) { }

    protected override System.Reflection.Assembly? Load(System.Reflection.AssemblyName assemblyName)
    {
        return null;
    }
}