using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ClassBar.Shared;
using ClassBar.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Controls;
using ClassIsland.Shared;
using ClassIsland.Core.Services;
using Microsoft.Extensions.Logging;

namespace ClassBar.ViewModels;

public class SidebarWindowViewModel : ObservableObject
{
    private ILogger? _logger;
    private int _islandHeight;
    private readonly SidebarWindow? _window;
    private readonly dynamic? _mainWindow;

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
        _logger = IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _window = window;
        _mainWindow = GlobalConstants.MainWindow;
        var lessonsService = GlobalConstants.LessonsService;
        if (lessonsService != null)
            lessonsService.PreMainTimerTicked += IslandHeightUpdater;
    }
    
    private void IslandHeightUpdater(object? s, EventArgs e)
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            try 
            {
                if (_mainWindow != null) if (!_mainWindow.ViewModel.IsEditMode)
                    IslandHeight = GetIslandHeight(_mainWindow);
            }
            catch (Exception ex)
            {
                _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
                _logger.LogError(ex, "更新岛高度时失败");
            }
        });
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