using FreeSql.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysEnumType
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public DateTime CreateTime { get; set; } = DateTime.Now;
}

[Table]
public class SysEnumItem
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    
    public int EnumTypeId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Value { get; set; } = string.Empty;
    
    public int Sort { get; set; }
    
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
