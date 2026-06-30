using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ClassBar.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Controls;
using ClassIsland.Shared;
using ClassIsland.Core.Services;

namespace ClassBar.ViewModels;

public class SidebarWindowViewModel : ObservableObject
{
    private int _islandHeight;
    private readonly SidebarWindow? _window;

    public int IslandHeight
    {
        get => _islandHeight;
        set
        {
            if (SetProperty(ref _islandHeight, value))
            {
                // Perform your action here
                OnIslandHeightChanged();
            }
        }
    }

    private void OnIslandHeightChanged()
    {
        if (_window != null && _window.AppBar != null)
        {
            _window.Height = _islandHeight / _window.RenderScaling;
            _window.AppBar.UpdatePosition(_islandHeight);
        }
    }
    
    public SidebarWindowViewModel(SidebarWindow window)
    {
        _window = window;
        dynamic? mainWindow = AppBase.Current.MainWindow;
        var lessonsService = IAppHost.GetService<ILessonsService>();
        if (mainWindow != null) 
            lessonsService.PreMainTimerTicked += (_, _) =>
            {
                Dispatcher.UIThread.InvokeAsync(() =>
                {
                    try 
                    {
                        if (!mainWindow.ViewModel.IsEditMode)
                            IslandHeight = GetIslandHeight(mainWindow);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"{ex}, get fail");
                    }
                });
            };
    }
    
    private void IslandHeightUpdater()
    {
        
    }

    private int GetIslandHeight(Window? mainWindow)
    {
        if (mainWindow == null) return 0;
        var workingRoot = mainWindow.FindControl<Panel>("WorkingRoot");
        if (workingRoot == null) return 0;
        mainWindow.UpdateLayout();
        var bottomRelative = new Point(0, workingRoot.Bounds.Bottom);
        var screenBottom = mainWindow.PointToScreen(bottomRelative);
        return screenBottom.Y;
    }
}