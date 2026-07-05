using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using ClassBar.Helpers;
using ClassBar.Shared;
using ClassBar.Views;
using ClassIsland.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.ViewModels;

public class SidebarWindowViewModel : ObservableObject
{
    private ILogger? _logger;
    private int _islandHeight;
    private bool _islandPosition;
    private readonly SidebarWindow? _window;
    private readonly dynamic? _mainWindow;
    private bool _isSyncing;

    public int IslandHeight
    {
        get => _islandHeight;
        set
        {
            if (SetProperty(ref _islandHeight, value))
            {
                OnIslandHeightChanged();
            }
        }
    }

    public bool IslandPosition
    {
        get => _islandPosition;
        set
        {
            if (SetProperty(ref _islandPosition, value))
            {
                OnIslandPositionChanged();
            }
        }
    }

    public bool IsSyncing
    {
        get => _isSyncing;
        set
        {
            if (SetProperty(ref _isSyncing, value))
            {
                if (_isSyncing)
                {
                    StartSyncing();
                }
                else
                {
                    StopSyncing();
                }
            }
        }
    }

    private void OnIslandHeightChanged()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        //_window.Height = _islandHeight / _window.RenderScaling;
        _logger.LogInformation($"正在将边栏高度设为 {_islandHeight}");
        //_window?.AppBar?.UpdatePosition(_islandHeight);
        if (_window != null)
        {
            _window.AppBar?.UpdatePosition(_islandHeight);
            //if (_islandHeight == 0 && _window.IsVisible) _window.Hide();
            //if (_islandHeight != 0 && !_window.IsVisible) _window.Show();
        }
    }
    
    private void OnIslandPositionChanged()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        if (_islandPosition)
        {
            _logger.LogInformation("正在将边栏调整至顶部");
            _window?.AppBar?.ChangeAppBarEdge(AppBarConstants.ABE_TOP);
        }
        else
        {
            _logger.LogInformation("正在将边栏调整至底部");
            _window?.AppBar?.ChangeAppBarEdge(AppBarConstants.ABE_BOTTOM);
        }
    }
    
    public SidebarWindowViewModel(SidebarWindow window)
    {
        _logger = IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _window = window;
        _mainWindow = GlobalConstants.MainWindow;
        AppBase.Current.AppStopping += (_, _) =>
        {
            _window.Close();
        };
        IsSyncing = true;
    }
    
    public void ForceResetAppBar()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _logger.LogInformation("正在强制重置 AppBar");
        _window?.AppBar?.ChangeAppBarEdge(_islandPosition ? AppBarConstants.ABE_TOP : AppBarConstants.ABE_BOTTOM);
    }

    private void StartSyncing()
    {
        if (GlobalConstants.LessonsService != null)
        {
            GlobalConstants.LessonsService.PreMainTimerTicked += IslandHeightAndPositionSyncer;
        }
    }
    
    private void StopSyncing()
    {
        if (GlobalConstants.LessonsService != null)
        {
            GlobalConstants.LessonsService.PreMainTimerTicked -= IslandHeightAndPositionSyncer;
        }
    }
    
    private void IslandHeightAndPositionSyncer(object? s, EventArgs e)
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            try 
            {
                if (_mainWindow != null)
                    if (_mainWindow.ViewModel.IsEditMode)
                    {
                        IslandHeight = 0;
                    }
                    else
                    {
                        // WDL = 0/1/2 => Top; WDL = 3/4/5 => Bottom.
                        IslandPosition = (_mainWindow.ViewModel.Settings.WindowDockingLocation < 3);
                        IslandHeight = GetIslandHeight(_mainWindow);
                    }
            }
            catch (Exception ex)
            {
                _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
                _logger.LogError(ex, "更新岛高度和位置时失败");
            }
        });
    }

    private int GetIslandHeight(Window? mainWindow)
    {
        if (mainWindow == null) return 0;
        var workingRoot = mainWindow.FindControl<Panel>("WorkingRoot");
        if (workingRoot == null) return 0;
        mainWindow.UpdateLayout();
        if (_islandPosition)
        {
            var bottomRelative = new Point(0, workingRoot.Bounds.Bottom); 
            var screenBottom = mainWindow.PointToScreen(bottomRelative);
            return screenBottom.Y;
        }
        else
        {
            var topPoint = new Point(0, workingRoot.Bounds.Top);
            var screenPos = mainWindow.PointToScreen(topPoint);
            var screens = mainWindow.Screens;
            var screen = screens.ScreenFromWindow(mainWindow);
            if (screen == null) return 0;
            return screen.Bounds.Bottom - screenPos.Y;
        }
    }
}