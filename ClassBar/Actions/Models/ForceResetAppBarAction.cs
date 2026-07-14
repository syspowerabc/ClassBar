using ClassBar.Shared;
using ClassBar.Views;
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Attributes;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Actions.Models;

[ActionInfo("ClassBar.ForceResetAppBar", "强制重置", "\uE12F", false)]
public class ForceResetAppBarAction : ActionBase
{
    private ILogger<IslandSyncingSwitchAction>? _logger;
    protected override Task OnInvoke()
    {
        base.OnInvoke();
        _logger = IAppHost.GetService<ILogger<IslandSyncingSwitchAction>>();
        _logger.LogInformation("尝试通过行动强制重置 AppBar...");
        GlobalConstants.ResetSidebarWindow();
        return Task.CompletedTask;
    }
}