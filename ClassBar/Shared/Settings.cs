using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ClassBar.Shared;

public partial class Settings : ObservableRecipient
{
    [ObservableProperty] private int _height;
    [ObservableProperty] private bool _position;
    [ObservableProperty] private Color _color;
    [ObservableProperty] private string _style;
}