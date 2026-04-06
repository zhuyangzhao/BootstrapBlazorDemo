using BootstrapBlazorDemo.Server.Models;
using FreeSql;

namespace BootstrapBlazorDemo.Server.Services;

public class AuthService
{
    private readonly IFreeSql _fsql;
    private SysUser? _currentUser;

    public AuthService(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    public SysUser? CurrentUser => _currentUser;

    public bool IsAuthenticated => _currentUser != null;

    public async Task<(bool Success, string Message, SysUser? User)> LoginAsync(string userName, string password)
    {
        var user = await _fsql.Select<SysUser>()
            .Where(u => u.UserName == userName && u.Password == password)
            .FirstAsync();

        if (user == null)
        {
            return (false, "用户名或密码错误", null);
        }

        if (user.Status != "启用")
        {
            return (false, "用户已被禁用", null);
        }

        var role = await _fsql.Select<SysRole>()
            .Where(r => r.Id == user.RoleId)
            .FirstAsync();
        if (role != null)
        {
            user.RoleName = role.RoleName;
        }

        _currentUser = user;

        return (true, "登录成功", _currentUser);
    }

    public (bool Success, string Message, SysUser? User) Login(string userName, string password)
    {
        var user = _fsql.Select<SysUser>()
            .Where(u => u.UserName == userName && u.Password == password)
            .First();

        if (user == null)
        {
            return (false, "用户名或密码错误", null);
        }

        if (user.Status != "启用")
        {
            return (false, "用户已被禁用", null);
        }

        var role = _fsql.Select<SysRole>()
            .Where(r => r.Id == user.RoleId)
            .First();
        if (role != null)
        {
            user.RoleName = role.RoleName;
        }

        _currentUser = user;

        return (true, "登录成功", _currentUser);
    }

    public void Logout()
    {
        _currentUser = null;
    }
}
