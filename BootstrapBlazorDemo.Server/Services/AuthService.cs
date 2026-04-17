using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BootstrapBlazorDemo.Server.Services;

public class AuthService
{
    private readonly IFreeSql _fsql;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(IFreeSql fsql, IHttpContextAccessor httpContextAccessor)
    {
        _fsql = fsql;
        _httpContextAccessor = httpContextAccessor;
    }

    public SysUser? CurrentUser
    {
        get
        {
            var context = _httpContextAccessor.HttpContext;
            if (context?.User.Identity?.IsAuthenticated ?? false)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var userId))
                {
                    return _fsql.Select<SysUser>().Where(u => u.Id == userId).First();
                }
            }
            return null;
        }
    }

    public bool IsAuthenticated
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }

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

        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.GivenName, user.RealName ?? ""),
                new("RoleName", role?.RoleName ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.Now.AddDays(7)
                });
        }

        return (true, "登录成功", user);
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

        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.GivenName, user.RealName ?? ""),
                new("RoleName", role?.RoleName ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            context.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.Now.AddDays(7)
                }).GetAwaiter().GetResult();
        }

        return (true, "登录成功", user);
    }

    public async Task LogoutAsync()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    public void Logout()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
            context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).GetAwaiter().GetResult();
        }
    }
}