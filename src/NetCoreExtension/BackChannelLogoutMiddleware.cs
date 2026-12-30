using MapIdeaHub.BirSign.NetCoreExtension.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

namespace MapIdeaHub.BirSign.NetCoreExtension;

public class BackChannelLogoutMiddleware
{
    private static readonly PathString DefaultLogoutPath = new("/BirSign/BackChannelLogout");

    private readonly RequestDelegate _next;
    private readonly string? _clientId;

    public BackChannelLogoutMiddleware(RequestDelegate next, string? clientId = null)
    {
        _next = next;
        _clientId = clientId;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!HttpMethods.IsPost(context.Request.Method) ||
            !context.Request.Path.Equals(DefaultLogoutPath, StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        try
        {
            if (!context.Request.HasFormContentType)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Logout token form payload is required.");
                return;
            }

            var form = await context.Request.ReadFormAsync(context.RequestAborted);
            var logoutToken = form["logout_token"].ToString();
            if (string.IsNullOrWhiteSpace(logoutToken))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Logout token is missing.");
                return;
            }

            var principal = await BirSignController.ValidateLogoutTokenAsync(logoutToken, _clientId, context.RequestAborted);

            var sub = principal.FindFirst("sub")?.Value
                      ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(sub))
            {
                var memoryCache = context.RequestServices.GetService<IMemoryCache>();
                memoryCache?.Set($"RevokedUser_{sub}", true, TimeSpan.FromHours(24));
            }

            context.Response.Headers.CacheControl = "no-store";
            context.Response.StatusCode = StatusCodes.Status200OK;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync($"Back-channel logout validation failed: {ex.Message}");
        }
    }
}
