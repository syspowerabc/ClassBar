using Avalonia.Controls;
using Avalonia.Media;
using ClassBar.Shared.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ClassBar.Shared;

public partial class Settings : ObservableRecipient
{
    [ObservableProperty] private int _height = 40;
    [ObservableProperty] private SidebarPosition _position = SidebarPosition.Top; 
    [ObservableProperty] private Color _color = new Color(255, 0, 0, 0);
    [ObservableProperty] private SidebarMaterial _style = SidebarMaterial.None;
    [ObservableProperty] private bool _isSyncing = true;

    public IBrush IslandMaterial
    {
        get
        {
            switch (Style)
            {
                case SidebarMaterial.None:
                    return Brushes.Black;
                case SidebarMaterial.Mica:
                    return Brushes.Transparent;
                case SidebarMaterial.Acrylic:
                    return Brushes.Transparent;
                case SidebarMaterial.Blur:
                    return Brushes.Transparent;
                case SidebarMaterial.Transparent:
                    return Brushes.Transparent;
                default:
                    return Brushes.Transparent;
            }
        }
    }
    partial void OnStyleChanged(SidebarMaterial oldValue, SidebarMaterial newValue)
    {
        OnPropertyChanged(nameof(IslandMaterial));
        OnPropertyChanged(nameof(IslandTransparencyLevel));
    }

    public WindowTransparencyLevel[] IslandTransparencyLevel
    {
        get
        {
            WindowTransparencyLevel retval;
            switch (Style)
            {
                case SidebarMaterial.None:
                    retval = WindowTransparencyLevel.None; break;
                case SidebarMaterial.Mica:
                    retval = WindowTransparencyLevel.Mica; break;
                case SidebarMaterial.Acrylic:
                    retval = WindowTransparencyLevel.AcrylicBlur;  break;
                case SidebarMaterial.Blur:
                    retval = WindowTransparencyLevel.Blur; break;
                case SidebarMaterial.Transparent:
                    retval = WindowTransparencyLevel.Transparent; break;
                default:
                    retval = WindowTransparencyLevel.None; break;
            }
            
            return [retval];
        }
    }

    public IBrush ColorBrush => new SolidColorBrush(Color);
    partial void OnColorChanged(Color oldValue, Color newValue)
    {
        OnPropertyChanged(nameof(ColorBrush));
    }
}