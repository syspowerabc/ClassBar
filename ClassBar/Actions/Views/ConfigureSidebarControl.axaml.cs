using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using ClassBar.Actions.Settings;
using ClassBar.Shared.Converters;
using ClassIsland.Core.Abstractions.Controls;

namespace ClassBar.Actions.Views;

public partial class ConfigureSidebarControl : ActionSettingsControlBase<ConfigureSidebarSettings>
{
    public ConfigureSidebarControl()
    {
        InitializeComponent();
    }
}