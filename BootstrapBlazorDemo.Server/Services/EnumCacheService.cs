using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Services;

public class EnumCacheService
{
    private readonly IFreeSql _fsql;
    private readonly ILogger<EnumCacheService> _logger;
    private Dictionary<string, List<SysEnumItem>> _cache = new();
    private bool _isLoaded = false;

    public EnumCacheService(IFreeSql fsql, ILogger<EnumCacheService> logger)
    {
        _fsql = fsql;
        _logger = logger;
    }

    public async Task LoadCacheAsync()
    {
        var types = await _fsql.Select<SysEnumType>().ToListAsync();
        var items = await _fsql.Select<SysEnumItem>().OrderBy(i => i.Sort).ToListAsync();

        _cache = items.GroupBy(i => i.EnumTypeId)
            .ToDictionary(
                g => types.FirstOrDefault(t => t.Id == g.Key)?.Name ?? "",
                g => g.ToList()
            );

        _isLoaded = true;
        _logger.LogInformation("Enum cache loaded with {Count} types", _cache.Count);
    }

    public List<SysEnumItem> GetEnumItems(string typeName)
    {
        if (!_isLoaded)
        {
            return new List<SysEnumItem>();
        }
        return _cache.TryGetValue(typeName, out var items) ? items : new List<SysEnumItem>();
    }

    public Dictionary<string, List<SysEnumItem>> GetAll()
    {
        return _cache;
    }

    public void Refresh()
    {
        _ = LoadCacheAsync();
    }
}
