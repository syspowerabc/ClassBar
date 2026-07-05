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
        DataContext = GlobalConstants.SidebarWindowViewModel = new SidebarWindowViewModel(this);
        //GlobalConstants.SidebarWindowViewModel;
        Opened += OnOpened;
        Closing += OnClosing;
        Activated += OnActivated;
    }
    private void OnOpened(object? sender, EventArgs e)
    {
        Height = 0;
        AppBar = new AppBarHelper(this);
        AppBar.Register(AppBarConstants.ABE_BOTTOM, height: 0);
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