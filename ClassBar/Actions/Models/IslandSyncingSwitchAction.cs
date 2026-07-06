using ClassBar.Actions.Settings;
using ClassBar.Shared;
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Attributes;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Actions.Models;

[ActionInfo("ClassBar.IslandSyncingSwitch", "主界面同步", "\uF48D", false)]
public class IslandSyncingSwitchAction : ActionBase<IslandSyncingSwitchSettings>
{
    private ILogger<IslandSyncingSwitchAction>? _logger;
    protected override Task OnInvoke()
    {
        base.OnInvoke();
        _logger = IAppHost.GetService<ILogger<IslandSyncingSwitchAction>>();
        if (GlobalConstants.SidebarWindowViewModel != null)
            GlobalConstants.SidebarWindowViewModel.IsSyncing = Settings.IslandSyncing;
        _logger.LogInformation("通过行动设置同步状态为: {0}", Settings.IslandSyncing);
        return Task.CompletedTask;
    }
}