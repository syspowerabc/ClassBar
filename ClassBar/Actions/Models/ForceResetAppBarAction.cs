using ClassBar.Shared;
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Attributes;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Actions.Models;

[ActionInfo("clb.reset", "强制重置", "\uE12F")]
public class ForceResetAppBarAction : ActionBase
{
    private ILogger<IslandSyncingSwitchAction>? _logger;
    protected override Task OnInvoke()
    {
        base.OnInvoke();
        _logger = IAppHost.GetService<ILogger<IslandSyncingSwitchAction>>();
        _logger.LogInformation("尝试通过行动强制重置 AppBar...");
        GlobalConstants.SidebarWindowViewModel?.ForceResetAppBar();
        return Task.CompletedTask;
    }
}