namespace BootstrapBlazorDemo.Server.Services;

public class UserContext
{
    public string AppId { get; set; } = "BootstrapBlazorDemo";
    public string? UserName { get; set; }
    public string? DisplayName { get; set; }
    public string? Icon { get; set; } = "images/Argo-C.png";
}