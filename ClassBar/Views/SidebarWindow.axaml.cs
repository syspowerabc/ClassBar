using System.Diagnostics;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using ClassBar.Helpers;
using ClassBar.Shared;
using ClassBar.ViewModels;
using ClassIsland.Core;

namespace ClassBar.Views;

public partial class SidebarWindow : Window
{
    public AppBarHelper? AppBar;
    public SidebarWindow()
    {
        Opened += (_, _) => AttachAboveMain(this);
        Opened += OnOpened;
        Closing += OnClosing;
        Activated += OnActivated;
        InitializeComponent();
    }
    
    private void OnOpened(object? sender, EventArgs e)
    {
        Height = 0;
        AppBar = new AppBarHelper(this, AppBarHelper.AppBarEdges.ABE_TOP, 0);
        AppBar.Register();
        GlobalConstants.SidebarWindowViewModel = new SidebarWindowViewModel(this);
    }
    
    private void OnClosing(object? sender, EventArgs e)
    {
        AppBar?.Unregister();
        if (GlobalConstants.SidebarWindowViewModel != null)
            GlobalConstants.SidebarWindowViewModel.IsSyncing = false;
    }

    public void CloseSidebar()
    {
        AttachAboveMain();
        Close();
    }
    
    private void OnActivated(object? sender, EventArgs e)
    {
        //GlobalConstants.MainWindow?.Activate();
    }

    public void RefreshTopmost()
    {
        //Topmost = false; Topmost = true;
    }
    
    // 放在插件窗口的 Opened 事件里（此时 this 已 Show，有平台句柄）
    private void AttachAboveMain(Window? targetWindow = null)
    {
        var main = AppBase.Current.MainWindow;
        if (main is null)
        {
            return;
        }
        // 关键：用 main 的运行时类型，而不是 typeof(WindowBase)
        var prop = main.GetType().GetProperty(
            "Owner",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (prop is null)
        {
            return;
        }

        var setter = prop.GetSetMethod(nonPublic: true);
        if (setter is null)
        {
            return;
        }

        setter.Invoke(main, [targetWindow]);
        
    }

    // public void DebugOutput()
    // {
    //     Console.WriteLine($"TransparencyLevelHint: {this.TransparencyLevelHint}, Background: {this.Background?.ToString() ?? "null"}, Block.Fill: {Block.Fill?.ToString() ?? "null"}");
    //     Console.WriteLine($"IslandMaterial: {GlobalConstants.Settings?.IslandMaterial}");
    //     Console.WriteLine($"TransparencyLevelHint: {string.Join(", ", this.TransparencyLevelHint ?? Array.Empty<WindowTransparencyLevel>())}.");
    //     
    // }
}