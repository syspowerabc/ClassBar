using Avalonia.Controls;
using ClassBar.Views;
using ClassBar.Shared;
using ClassBar.Actions.Models;
using ClassBar.Actions.Views;
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using ClassIsland.Core.Models.Automation;
using ClassIsland.Shared;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClassBar;

[PluginEntrance]
public class Plugin : PluginBase
{
    ILogger<Plugin>? _logger;
    //private Window? _sidebarWindow;
    public Settings? Settings;
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        Console.WriteLine("ClassBar 开始初始化");
        
        Settings = new Settings();
        
        IActionService.ActionMenuTree.Add(new ActionMenuTreeGroup("ClassBar 设置", "\uF483"));
        IActionService.ActionMenuTree["ClassBar 设置"].AddRange([
            new ActionMenuTreeItem("ClassBar.IslandSyncingSwitch", "主界面同步", "\uF48D"),
            new ActionMenuTreeItem("ClassBar.ForceResetAppBar", "强制重置", "\uE12F")
        ]);
        services.AddAction<IslandSyncingSwitchAction, IslandSyncingSwitchView>();
        services.AddAction<ForceResetAppBarAction>();
        
        AppBase.Current.AppStarted += OnAppStarted;
    }
    
    private void OnAppStarted(object? sender, EventArgs e)
    {
        _logger = IAppHost.GetService<ILogger<Plugin>>();
        _logger.LogInformation("ClassBar 开始执行启动后操作");
        GlobalConstants.MainWindow = AppBase.Current.MainWindow;
        GlobalConstants.LessonsService = IAppHost.GetService<ILessonsService>();
        GlobalConstants.SidebarWindow = new SidebarWindow();
        GlobalConstants.SidebarWindow.Show();
    }
}