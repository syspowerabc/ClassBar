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
            WindowTransparencyLevel returnValue;
            switch (Style)
            {
                case SidebarMaterial.None:
                    returnValue = WindowTransparencyLevel.None; break;
                case SidebarMaterial.Mica:
                    returnValue = WindowTransparencyLevel.Mica; break;
                case SidebarMaterial.Acrylic:
                    returnValue = WindowTransparencyLevel.AcrylicBlur;  break;
                case SidebarMaterial.Blur:
                    returnValue = WindowTransparencyLevel.Blur; break;
                case SidebarMaterial.Transparent:
                    returnValue = WindowTransparencyLevel.Transparent; break;
                default:
                    returnValue = WindowTransparencyLevel.None; break;
            }
            
            return [returnValue];
        }
    }

    public IBrush ColorBrush => new SolidColorBrush(Color);
    partial void OnColorChanged(Color oldValue, Color newValue)
    {
        OnPropertyChanged(nameof(ColorBrush));
    }
}