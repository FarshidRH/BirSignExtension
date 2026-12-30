using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace MapIdeaHub.BirSign.NetCoreExtension;

public class BackChannelLogoutStartupFilter : IStartupFilter
{
    private readonly string? _clientId;

    public BackChannelLogoutStartupFilter(string? clientId = null)
    {
        _clientId = clientId;
    }

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return builder =>
        {
            builder.UseMiddleware<BackChannelLogoutMiddleware>(_clientId);
            next(builder);
        };
    }
}
