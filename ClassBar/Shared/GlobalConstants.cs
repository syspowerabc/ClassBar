using Avalonia.Controls;
using ClassBar.ViewModels;
using ClassBar.Views;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Abstractions.Services;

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
            SidebarWindow.Close();
            SidebarWindowViewModel = null;
            SidebarWindow = new SidebarWindow();
            SidebarWindow.Show();
        }
    }
    
    public static ILessonsService? LessonsService;
    public static IActionService? ActionService;
}