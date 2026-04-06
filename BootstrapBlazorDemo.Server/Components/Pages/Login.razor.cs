using BootstrapBlazorDemo.Server.Services;
using Microsoft.AspNetCore.Components;

namespace BootstrapBlazorDemo.Server.Components.Pages;

public partial class Login : ComponentBase
{
    [Inject]
    private AuthService? AuthService { get; set; }

    [Inject]
    private NavigationManager? NavManager { get; set; }

    private LoginInput Model { get; set; } = new();
    private string ErrorMessage { get; set; } = string.Empty;

    private async Task OnLogin()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrEmpty(Model.UserName))
        {
            ErrorMessage = "请输入用户名";
            return;
        }

        if (string.IsNullOrEmpty(Model.Password))
        {
            ErrorMessage = "请输入密码";
            return;
        }

        var (success, message, user) = AuthService!.Login(Model.UserName, Model.Password);

        if (success)
        {
            NavManager?.NavigateTo("/", true);
        }
        else
        {
            ErrorMessage = message;
        }
    }

    class LoginInput
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}