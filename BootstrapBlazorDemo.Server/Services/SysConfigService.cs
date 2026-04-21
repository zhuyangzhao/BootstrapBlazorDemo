using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Services;

public class SysConfigService
{
    private readonly IFreeSql _fsql;
    private Dictionary<string, string> _configCache = new();
    private bool _isLoaded = false;

    public SysConfigService(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    public async Task LoadCacheAsync()
    {
        var configs = await _fsql.Select<SysConfig>().ToListAsync();
        _configCache = configs.ToDictionary(c => c.Name, c => c.Value);
        _isLoaded = true;
    }

    public string GetValue(string name, string defaultValue = "")
    {
        if (!_isLoaded)
        {
            return defaultValue;
        }
        return _configCache.TryGetValue(name, out var value) ? value : defaultValue;
    }

    public void Refresh()
    {
        _ = LoadCacheAsync();
    }

    public async Task SaveConfigAsync(string name, string value)
    {
        var existing = await _fsql.Select<SysConfig>()
            .Where(c => c.Name == name)
            .FirstAsync();

        if (existing != null)
        {
            existing.Value = value;
            await _fsql.Update<SysConfig>().SetSource(existing).ExecuteAffrowsAsync();
        }
        else
        {
            await _fsql.Insert(new SysConfig { Name = name, Value = value }).ExecuteInsertedAsync();
        }

        _configCache[name] = value;
    }
}
