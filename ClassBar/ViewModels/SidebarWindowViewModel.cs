using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using ClassBar.Helpers;
using ClassBar.Shared;
using ClassBar.Shared.Enums;
using ClassBar.Views;
using ClassIsland.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.ViewModels;

public partial class SidebarWindowViewModel : ObservableObject
{
    private ILogger? _logger;
    private int _islandHeight;
    private SidebarPosition _islandPosition;
    private readonly SidebarWindow? _window;
    private readonly dynamic? _mainWindow;
    private bool _isSyncing;
    [ObservableProperty] private Color? _islandColor;
    [ObservableProperty] private IBrush? _islandMaterial;
    [ObservableProperty] private WindowTransparencyLevel? _islandTransparencyLevel;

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

    public SidebarPosition IslandPosition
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

    public int MainWindowHeight => GetIslandHeight(_mainWindow);

    private void OnIslandHeightChanged()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _logger.LogInformation($"正在将边栏高度设为 {_islandHeight}");
        if (_window != null)
        {
            _window.AppBar?.SetBarSize(_islandHeight);
        }
        
    }
    
    private void OnIslandPositionChanged()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        if (_islandPosition == SidebarPosition.Top)
        {
            _logger.LogInformation("正在将边栏调整至顶部");
            _window?.AppBar?.SetEdge(AppBarHelper.AppBarEdges.ABE_TOP);
        }
        else if (_islandPosition == SidebarPosition.Bottom)
        {
            _logger.LogInformation("正在将边栏调整至底部");
            _window?.AppBar?.SetEdge(AppBarHelper.AppBarEdges.ABE_BOTTOM);
        }
        //OnIslandHeightChanged(); // to prevent the window going out from the AppBar
    }
    
    public SidebarWindowViewModel(SidebarWindow window)
    {
        _logger = IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _window = window;
        _mainWindow = GlobalConstants.MainWindow;
        AppBase.Current.AppStopping += (_, _) =>
        {
            _window.CloseSidebar();
        };
        if (GlobalConstants.Settings != null)
        {
            IsSyncing = GlobalConstants.Settings.IsSyncing;
            if (!GlobalConstants.Settings.IsSyncing)
            {
                UpdateAppBarFromSettings();
            }
        }
    }

    public void UpdateAppBarFromSettings()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _logger.LogInformation("正在从设置类更新边栏属性");
        if (_isSyncing || GlobalConstants.Settings == null) return;
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            IslandHeight = GlobalConstants.Settings.Height;
        });
        IslandPosition = GlobalConstants.Settings.Position;
    }
    
    public void ForceResetAppBar()
    {
        _logger ??= IAppHost.GetService<ILogger<SidebarWindowViewModel>>();
        _logger.LogInformation("正在强制重置 AppBar");
        if (_islandPosition == SidebarPosition.Top)
        {
            _window?.AppBar?.SetEdge(AppBarHelper.AppBarEdges.ABE_TOP);
        }
        else if (_islandPosition == SidebarPosition.Bottom)
        {
            _window?.AppBar?.SetEdge(AppBarHelper.AppBarEdges.ABE_BOTTOM);
        }
    }

    private void StartSyncing()
    {
        if (GlobalConstants.LessonsService != null)
        {
            GlobalConstants.LessonsService.PreMainTimerTicked += IslandHeightAndPositionSyncer;
        }

        if (GlobalConstants.Settings != null)
        {
            //GlobalConstants.Settings.IsSyncing = true;
        }
    }
    
    private void StopSyncing()
    {
        if (GlobalConstants.LessonsService != null)
        {
            GlobalConstants.LessonsService.PreMainTimerTicked -= IslandHeightAndPositionSyncer;
        }
        UpdateAppBarFromSettings();
        if (GlobalConstants.Settings != null)
        {
            //GlobalConstants.Settings.IsSyncing = false;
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
                        //IslandHeight = 0;
                        if (_window != null)
                        {
                            // idk why the sidebar window loses it's topmost property at the edit mode
                            _window.RefreshTopmost();
                        }
                    }
                    else
                    {
                        // WDL = 0/1/2 => Top; WDL = 3/4/5 => Bottom.
                        IslandPosition = (_mainWindow.ViewModel.Settings.WindowDockingLocation < 3) ? SidebarPosition.Top : SidebarPosition.Bottom;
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
        var screen = mainWindow.Screens.ScreenFromWindow(mainWindow);
        if (screen == null) return 0;
        mainWindow.UpdateLayout();
        
        if (_islandPosition == SidebarPosition.Top)
        {
            var bottomRelative = new Point(0, workingRoot.Bounds.Bottom); 
            var screenBottom = mainWindow.PointToScreen(bottomRelative);
            var workAreaOffset = screen.WorkingArea.TopLeft;
            return screenBottom.Y - workAreaOffset.Y;
        }

        if (_islandPosition == SidebarPosition.Bottom)
        {
            var topPoint = new Point(0, workingRoot.Bounds.Top);
            var screenPos = mainWindow.PointToScreen(topPoint);
            var workAreaOffset = screen.WorkingArea.BottomLeft;
            var ih = workAreaOffset.Y - screenPos.Y;
            return ih;
        }

        return 0;
    }
}