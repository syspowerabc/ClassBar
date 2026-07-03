using Avalonia.Controls;
using ClassIsland.Core.Abstractions.Controls;  // 假设 ActionSettingsControlBase 在这里
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Attributes;
using ClassBar.Actions.Settings;
using ClassBar.Shared; // 您的设置类命名空间

namespace ClassBar.Actions;

// 控件类，用于显示设置界面
public partial class IslandSyncingSwitchAction : ActionSettingsControlBase<IslandSyncingSwitchSettings>
{
    public IslandSyncingSwitchAction()
    {
        InitializeComponent();
    }
}

// 动作类（逻辑实现），单独定义
[ActionInfo("clb.iss", "主界面同步", "\uF48D")]
public class IslandSyncingSwitchActionLogic : ActionBase<IslandSyncingSwitchSettings>
{
    protected override Task OnInvoke()
    {
        base.OnInvoke();
        GlobalConstants.SidebarWindowViewModel.IsSyncing = Settings.IslandSyncing;
        return Task.CompletedTask;
    }
}