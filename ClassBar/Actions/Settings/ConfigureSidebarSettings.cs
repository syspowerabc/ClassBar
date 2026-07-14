using System.ComponentModel;
using System.Text.Json.Serialization;
using Avalonia.Media;
using ClassBar.Shared.Enums;

namespace ClassBar.Actions.Settings;

public class ConfigureSidebarSettings 
{
    [JsonPropertyName("height")]   public PropertySetter<int> Height { get; set; }               = new PropertySetter<int>();
    [JsonPropertyName("position")] public PropertySetter<SidebarPosition> Position { get; set; } = new PropertySetter<SidebarPosition>(); // Top
    [JsonPropertyName("color")]    public PropertySetter<Color> Color { get; set; }              = new PropertySetter<Color>(new Color(255,0,0,0));
    [JsonPropertyName("material")] public PropertySetter<SidebarMaterial> Material { get; set; } = new PropertySetter<SidebarMaterial>(); // None
}