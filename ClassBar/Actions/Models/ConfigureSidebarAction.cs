using ClassBar.Actions.Settings;
using ClassBar.Shared;
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Attributes;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Actions.Models;

[ActionInfo("ClassBar.ConfigureSidebar", "边栏设置", "\uF4BF", false)]
public class ConfigureSidebarAction : ActionBase<ConfigureSidebarSettings>
{
    private ILogger<ConfigureSidebarAction>? _logger;
    protected override Task OnInvoke()
    {
        base.OnInvoke();
        _logger = IAppHost.GetService<ILogger<ConfigureSidebarAction>>();
        _logger.LogTrace("设置边栏属性\n" +
                         $"属性\t设置模式\t设定值\n" +
                         $"高度\t{Settings.Height.Mode}\t{Settings.Height.Value}\n" +
                         $"颜色\t{Settings.Color.Mode}\t{Settings.Color.Value}\n" +
                         $"位置\t{Settings.Position.Mode}\t{Settings.Position.Value}\n" +
                         $"材质\t{Settings.Material.Mode}\t{Settings.Material.Value}");
        if (GlobalConstants.Settings != null)
        {
            if (Settings.Height.Mode == SetterMode.Syncing && GlobalConstants.SidebarWindowViewModel != null)
            {
                GlobalConstants.Settings.Height = GlobalConstants.SidebarWindowViewModel.MainWindowHeight;
            }
            else if (Settings.Height.Mode == SetterMode.Manual)
            {
                GlobalConstants.Settings.Height = Settings.Height.Value;
            }

            if (Settings.Color.Mode == SetterMode.Manual)
            {
                GlobalConstants.Settings.Color = Settings.Color.Value;
            }
            
            if (Settings.Position.Mode == SetterMode.Manual)
            {
                GlobalConstants.Settings.Position = Settings.Position.Value;
            }
            
            if (Settings.Material.Mode == SetterMode.Manual)
            {
                GlobalConstants.Settings.Style = Settings.Material.Value;
            }
            
            GlobalConstants.SidebarWindowViewModel?.UpdateAppBarFromSettings();
            //GlobalConstants.SidebarWindow?.DebugOutput();
        }
        return Task.CompletedTask;
    }
}