using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ClassBar.Shared;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Enums.SettingsWindow;
using ClassIsland.Core.Helpers.UI;
using ClassIsland.Core.Models.UI;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Views.SettingsPages;

[SettingsPageInfo("ClassBar.sidebarSettingsPage", "ClassBar 边栏设置", "\uF482", "\uF483", SettingsPageCategory.External)]
public partial class SidebarSettingsPage : SettingsPageBase
{
    private readonly ILogger<SidebarSettingsPage> _logger;
    public SidebarSettingsPage()
    {
        InitializeComponent();
        _logger = IAppHost.GetService<ILogger<SidebarSettingsPage>>();
    }

    private void ToggleButton_OnIsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (GlobalConstants.SidebarWindowViewModel != null && GlobalConstants.Settings != null)
        {
            // 不知道是哪里出了问题，直接使用设置类中的IsSyncing是反的！先救救急...
            _logger.LogInformation("在设置页面中将主界面同步设置为：" + SyncingSwitch.IsChecked + GlobalConstants.Settings.IsSyncing);
            GlobalConstants.SidebarWindowViewModel.IsSyncing = SyncingSwitch.IsChecked ?? false;
        }
        GlobalConstants.SaveSettings();
    }

    private void NumericUpDown_OnValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (GlobalConstants.Settings != null)
            _logger.LogInformation("在设置页面中将边栏高度设置为：" + GlobalConstants.Settings.Height);
        GlobalConstants.SidebarWindowViewModel?.UpdateAppBarFromSettings();
        GlobalConstants.SaveSettings();
    }

    private void ColorView_OnColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (GlobalConstants.Settings != null)
            _logger.LogInformation("在设置页面中将边栏颜色设置为：" + GlobalConstants.Settings.Color);
        GlobalConstants.SidebarWindowViewModel?.UpdateAppBarFromSettings();
        GlobalConstants.SaveSettings();
    }

    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (GlobalConstants.Settings != null)
            _logger.LogInformation("在设置页面中将边栏位置设置为：" + GlobalConstants.Settings.Position);
        GlobalConstants.SidebarWindowViewModel?.UpdateAppBarFromSettings();
        GlobalConstants.SaveSettings();
    }

    private void SelectingItemsControl_Material_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (GlobalConstants.Settings != null)
            _logger.LogInformation("在设置页面中将边栏材质设置为：" + GlobalConstants.Settings.Style);
        GlobalConstants.SidebarWindowViewModel?.UpdateAppBarFromSettings();
        GlobalConstants.SaveSettings();
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        _logger.LogInformation("尝试强制重置边栏");
        GlobalConstants.ResetSidebarWindow();
        GlobalConstants.SaveSettings();
    }

    private void SettingsExpander_OnClick(object? sender, RoutedEventArgs e)
    {
        _logger.LogInformation("正在保存 ClassBar 设置");
        GlobalConstants.SaveSettings();
        ToastsHelper.ShowSuccessToast(SaveSettingsButton, "保存成功！");
    }
}