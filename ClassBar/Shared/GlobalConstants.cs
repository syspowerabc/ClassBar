using Avalonia.Controls;
using ClassBar.ViewModels;
using ClassBar.Views;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Shared.Helpers;

namespace ClassBar.Shared;

public static class GlobalConstants
{
    public static PluginBase? Plugin;
    public static Settings? Settings { get; set; }
    
    public static Window? MainWindow; // CI's MW
    public static SidebarWindow? SidebarWindow;
    public static SidebarWindowViewModel? SidebarWindowViewModel;

    public static void ResetSidebarWindow()
    {
        if (SidebarWindow != null)
        {
            SidebarWindow.CloseSidebar();
            SidebarWindowViewModel = null;
            SidebarWindow = new SidebarWindow();
            SidebarWindow.Show();
        }
    }

    public static void SaveSettings()
    {
        if (Settings != null && Plugin != null)
            ConfigureFileHelper.SaveConfig<Settings>(Path.Combine(Plugin.PluginConfigFolder, "Settings.json"), Settings);
    }
    
    public static ILessonsService? LessonsService;
    public static IActionService? ActionService;
}