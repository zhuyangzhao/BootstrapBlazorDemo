using FreeSql.DataAnnotations;

namespace BootstrapBlazorDemo.Server.Models;

[Table]
public class SysLog
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public int Id { get; set; }
    
    public string Level { get; set; } = "Info";
    
    public string Category { get; set; } = string.Empty;
    
    public string Message { get; set; } = string.Empty;
    
    public string? Exception { get; set; }
    
    public string? RequestPath { get; set; }
    
    public string? RequestMethod { get; set; }
    
    public int? StatusCode { get; set; }
    
    public long? Elapsed { get; set; }
    
    public string? UserName { get; set; }
    
    public string? Ip { get; set; }
    
    public DateTime CreateTime { get; set; } = DateTime.Now;
}
