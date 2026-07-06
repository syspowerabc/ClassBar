using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ClassBar.Shared;

public partial class Settings : ObservableRecipient
{
    [ObservableProperty] private int _height = 100;
    [ObservableProperty] private bool _position = true; // true = top, false = bottom
    [ObservableProperty] private Color _color = new Color(255, 0, 0, 0);
    [ObservableProperty] private string _style = "Default";
}