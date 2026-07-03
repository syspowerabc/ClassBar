using Avalonia.Controls;
using ClassBar.ViewModels;
using ClassBar.Views;
using ClassIsland.Core.Abstractions.Services;

namespace ClassBar.Shared;

public static class GlobalConstants
{
    public static Window? MainWindow; // CI's MW
    public static SidebarWindow? SidebarWindow;
    public static SidebarWindowViewModel? SidebarWindowViewModel;
    
    public static ILessonsService? LessonsService;
    public static IActionService? ActionService;
}