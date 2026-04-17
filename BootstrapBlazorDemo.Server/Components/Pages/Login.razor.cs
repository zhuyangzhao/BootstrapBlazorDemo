using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages;

public partial class Login : ComponentBase
{
    private LoginInput Model { get; set; } = new();
    private string ErrorMessage { get; set; } = string.Empty;

    class LoginInput
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}