using MapIdeaHub.BirSign.NetCoreExtension.Models;
using MapIdeaHub.BirSign.SharedKernel.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MapIdeaHub.BirSign.NetCoreExtension.Controllers;

public class BirSignController : Controller
{
    [AllowAnonymous]
    public async Task Login(string returnUrl)
    {
        var properties = new AuthenticationProperties { RedirectUri = returnUrl ?? "/" };
        await HttpContext.ChallengeAsync(BirSignConstants.AuthenticationType, properties);
    }

    [HttpPost]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public async Task<ActionResult> BackChannelLogout([FromServices] IMemoryCache memoryCache)
    {
        try
        {
            var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
            var logoutToken = form["logout_token"].ToString();
            if (string.IsNullOrEmpty(logoutToken))
            {
                return BadRequest("Logout token is missing.");
            }

            var principal = await ValidateLogoutTokenAsync(logoutToken, cancellationToken: HttpContext.RequestAborted);

            var sub = principal.FindFirst("sub")?.Value
                      ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(sub))
            {
                // Record the revoked subject ID in memory cache for 24 hours
                memoryCache.Set($"RevokedUser_{sub}", true, TimeSpan.FromHours(24));
            }

            Response.Headers.CacheControl = "no-store";
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest($"Back-channel logout validation failed: {ex.Message}");
        }
    }

    internal static async Task<ClaimsPrincipal> ValidateLogoutTokenAsync(
        string logoutToken,
        string? clientId = null,
        CancellationToken cancellationToken = default)
    {
        var configManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            $"{BirSignSettings.Authority}/.well-known/openid-configuration",
            new OpenIdConnectConfigurationRetriever());

        var config = await configManager.GetConfigurationAsync(cancellationToken);
        var tokenHandler = new JwtSecurityTokenHandler { MapInboundClaims = false };

        var validationParams = new TokenValidationParameters
        {
            ValidIssuer = BirSignSettings.Authority,
            ValidateAudience = !string.IsNullOrWhiteSpace(clientId),
            ValidAudience = clientId,
            IssuerSigningKeys = config.SigningKeys,
            ValidateLifetime = true
        };

        var principal = tokenHandler.ValidateToken(logoutToken, validationParams, out _);
        return principal;
    }
}
