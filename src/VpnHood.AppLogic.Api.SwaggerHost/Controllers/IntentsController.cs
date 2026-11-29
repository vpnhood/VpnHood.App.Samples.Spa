using Microsoft.AspNetCore.Mvc;
using VpnHood.AppLogic.Api;
using VpnHood.AppLogic.Api.SwaggerHost.Exceptions;

namespace VpnHood.AppLogic.Api.SwaggerHost.Controllers;

[ApiController]
[Route("api/intents")]
public class IntentsController : ControllerBase, IIntentsApi
{
    [HttpPost("request-local-network")]
    public Task<bool> RequestLocalNetwork([FromQuery] bool openSettings, CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("request-quick-launch")]
    public Task<bool> RequestQuickLaunch(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("request-user-review")]
    public Task RequestUserReview(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("request-notification")]
    public Task<bool> RequestNotification(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("open-kill-switch-settings")]
    public Task OpenKillSwitchSettings(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("open-always-on-settings")]
    public Task OpenAlwaysOnSettings(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("open-settings")]
    public Task OpenSettings(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("share-log")]
    public Task ShareLog(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("open-app-settings")]
    public Task OpenAppSettings(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }

    [HttpPost("open-app-notification-settings")]
    public Task OpenAppNotificationSettings(CancellationToken cancellationToken)
    {
        throw new SwaggerOnlyException();
    }
}