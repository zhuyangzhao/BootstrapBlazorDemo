using BootstrapBlazorDemo.Server.Services;
using BootstrapBlazorDemo.Server.Models;
using FreeSql;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BootstrapBlazorDemo.Server.Components;

[Route("api/auth")]
[ApiController]
[IgnoreAntiforgeryToken]
public class AuthController : ControllerBase
{
    private readonly IFreeSql _fsql;

    public AuthController(IFreeSql fsql)
    {
        _fsql = fsql;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] string userName, [FromForm] string password)
    {
        var user = _fsql.Select<SysUser>()
            .Where(u => u.UserName == userName && u.Password == password)
            .First();

        if (user == null)
        {
            return BadRequest(new { message = "用户名或密码错误" });
        }

        if (user.Status != "启用")
        {
            return BadRequest(new { message = "用户已被禁用" });
        }

        var role = _fsql.Select<SysRole>()
            .Where(r => r.Id == user.RoleId)
            .First();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.GivenName, user.RealName ?? ""),
            new("RoleName", role?.RoleName ?? "")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.Now.AddDays(7)
            });

        return Ok(new { success = true, message = "登录成功" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { success = true });
    }
}