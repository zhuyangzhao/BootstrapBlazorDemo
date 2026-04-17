using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace BootstrapBlazorDemo.Server.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";

        if (path.StartsWith("/_bl") || 
            path.StartsWith("/css") || 
            path.StartsWith("/js") || 
            path.StartsWith("/images") ||
            path.StartsWith("/_content") ||
            path.StartsWith("/api") ||
            path.Contains(".ico") || 
            path.Contains(".png") || 
            path.Contains(".jpg") ||
            path.Contains(".js") ||
            path.Contains(".css") ||
            path == "/" ||
            path == "/login" ||
            path == "/error")
        {
            await _next(context);
            return;
        }

        await _next(context);
    }
}