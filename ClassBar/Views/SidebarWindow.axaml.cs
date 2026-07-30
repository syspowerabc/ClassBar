using Avalonia;
using Avalonia.Controls;
using ClassBar.Helpers;
using ClassBar.Shared;
using ClassBar.ViewModels;

namespace ClassBar.Views;

public partial class SidebarWindow : Window
{
    public AppBarHelper? AppBar;
    public SidebarWindow()
    {
        InitializeComponent();
        //GlobalConstants.SidebarWindowViewModel;
        Opened += OnOpened;
        Closing += OnClosing;
        Activated += OnActivated;
        
    }
    
    private void OnOpened(object? sender, EventArgs e)
    {
        Height = 0;
        AppBar = new AppBarHelper(this, AppBarHelper.AppBarEdges.ABE_TOP, 0);
        AppBar.Register();
        RefreshTopmost();
        GlobalConstants.SidebarWindowViewModel = new SidebarWindowViewModel(this);
    }
    
    private void OnClosing(object? sender, EventArgs e)
    {
        AppBar?.Unregister();
        if (GlobalConstants.SidebarWindowViewModel != null)
            GlobalConstants.SidebarWindowViewModel.IsSyncing = false;
    }
    
    private void OnActivated(object? sender, EventArgs e)
    {
        GlobalConstants.MainWindow?.Activate();
    }

    public void RefreshTopmost()
    {
        Topmost = false; Topmost = true;
    }

    // public void DebugOutput()
    // {
    //     Console.WriteLine($"TransparencyLevelHint: {this.TransparencyLevelHint}, Background: {this.Background?.ToString() ?? "null"}, Block.Fill: {Block.Fill?.ToString() ?? "null"}");
    //     Console.WriteLine($"IslandMaterial: {GlobalConstants.Settings?.IslandMaterial}");
    //     Console.WriteLine($"TransparencyLevelHint: {string.Join(", ", this.TransparencyLevelHint ?? Array.Empty<WindowTransparencyLevel>())}.");
    //     
    // }
}