using System.Security.Claims;
using BootstrapBlazorDemo.Server.Data;
using BootstrapBlazorDemo.Server.Models;

namespace BootstrapBlazorDemo.Server.Services;

public class AuthService
{
    private SysUser? _currentUser;

    public SysUser? CurrentUser => _currentUser;

    public bool IsAuthenticated => _currentUser != null;

    public event Action? OnLoginStateChanged;

    public (bool Success, string Message, SysUser? User) Login(string userName, string password)
    {
        var users = UserData.GetDemoData();
        var user = users.FirstOrDefault(u => u.UserName == userName && u.Password == password);

        if (user == null)
        {
            return (false, "用户名或密码错误", null);
        }

        if (user.Status != "启用")
        {
            return (false, "用户已被禁用", null);
        }

        var roles = RoleData.GetDemoData();
        var role = roles.FirstOrDefault(r => r.Id == user.RoleId);
        if (role != null)
        {
            user.RoleName = role.RoleName;
        }

        _currentUser = user;
        OnLoginStateChanged?.Invoke();

        return (true, "登录成功", _currentUser);
    }

    public void Logout()
    {
        _currentUser = null;
        OnLoginStateChanged?.Invoke();
    }
}
