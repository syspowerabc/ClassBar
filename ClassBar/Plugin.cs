using Avalonia.Controls;
using ClassBar.Views;
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClassBar;

[PluginEntrance]
public class Plugin : PluginBase
{
    ILogger<Plugin>? _logger;
    private Window? _sidebarWindow;
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        Console.WriteLine("ClassBar 开始初始化");
        AppBase.Current.AppStarted += OnAppStarted;
    }
    private void OnAppStarted(object? sender, EventArgs e)
    {
        _logger = IAppHost.GetService<ILogger<Plugin>>();
        _logger.LogInformation("ClassBar 开始执行启动后操作");
        _sidebarWindow = new SidebarWindow();
        _sidebarWindow.Show();
    }
}