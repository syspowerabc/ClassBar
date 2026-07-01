using Avalonia.Controls;
using ClassBar.Helpers;
using ClassBar.Shared;
using ClassBar.ViewModels;
using ClassIsland.Core;
using ClassIsland.Core.Controls;

namespace ClassBar.Views;

public partial class SidebarWindow : Window
{
    public AppBarHelper? AppBar;
    public SidebarWindow()
    {
        InitializeComponent();
        DataContext = new SidebarWindowViewModel(this);
        Opened += OnOpened;
        Closing += OnClosing;
    }
    private void OnOpened(object? sender, EventArgs e)
    {
        AppBar = new AppBarHelper(this);
        AppBar.Register(AppBarConstants.ABE_TOP, height: 0);
    }
    private void OnClosing(object? sender, EventArgs e)
    {
        AppBar?.Dispose();
    }
    private void OnActivated(object? sender, EventArgs e)
    {
        GlobalConstants.MainWindow?.Activate();
    }
}