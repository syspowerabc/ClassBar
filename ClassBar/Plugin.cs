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
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        Console.WriteLine("ClassBar 开始初始化");
        AppBase.Current.AppStarted += OnAppStarted;
        
        // 构建行动树
        //var actionService = GlobalConstants.ActionService = IAppHost.GetService<IActionService>();
        IActionService.ActionMenuTree.Add(new ActionMenuTreeGroup("ClassBar 设置", "\uF483"));
        //IActionService.ActionMenuTree["ClassBar 设置"].Add(new ActionMenuTreeItem("clb.iss", "主界面同步开关", "\uF48D"));
        //IActionService.ActionMenuTree["ClassBar 设置"].Add(new ActionMenuTreeItem("clb.reset", "强制重置", "\uE12F"));
        IActionService.ActionMenuTree["ClassBar 设置"].AddRange([
            new ActionMenuTreeItem("clb.iss", "主界面同步开关", "\uF48D"),
            new ActionMenuTreeItem("clb.reset", "强制重置", "\uE12F")
        ]);
        services.AddAction<IslandSyncingSwitchAction, IslandSyncingSwitchView>();
        services.AddAction<ForceResetAppBarAction>();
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