using System.Runtime.InteropServices;
using Avalonia.Controls;
using ClassIsland.Shared;
using Microsoft.Extensions.Logging;

namespace ClassBar.Helpers;
    
// 本文件由 DeepSeek 辅助编写

#region Windows API Constants
public static class AppBarConstants
{
    public const int ABM_NEW = 0x00000000;
    public const int ABM_REMOVE = 0x00000001;
    public const int ABM_QUERYPOS = 0x00000002;
    public const int ABM_SETPOS = 0x00000003;
    public const int ABM_GETSTATE = 0x00000004;
    public const int ABM_GETTASKBARPOS = 0x00000005;
    public const int ABM_ACTIVATE = 0x00000006;
    public const int ABM_GETAUTOHIDEBAR = 0x00000007;
    public const int ABM_SETAUTOHIDEBAR = 0x00000008;
    public const int ABM_WINDOWPOSCHANGED = 0x00000009;
    public const int ABM_SETSTATE = 0x0000000A;

    public const int ABE_LEFT = 0;
    public const int ABE_TOP = 1;
    public const int ABE_RIGHT = 2;
    public const int ABE_BOTTOM = 3;

    public const int WM_ACTIVATE = 0x0006;
    public const int WM_WINDOWPOSCHANGED = 0x0047;
    
    // SetWindowPos 的 uFlags 参数
    public const uint SWP_NOSIZE = 0x0001;
    public const uint SWP_NOMOVE = 0x0002;
    public const uint SWP_NOZORDER = 0x0004;
    public const uint SWP_NOREDRAW = 0x0008;
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_FRAMECHANGED = 0x0020;
    public const uint SWP_SHOWWINDOW = 0x0040;
    public const uint SWP_HIDEWINDOW = 0x0080;
    public const uint SWP_NOCOPYBITS = 0x0100;
    public const uint SWP_NOOWNERZORDER = 0x0200;
    public const uint SWP_NOSENDCHANGING = 0x0400;
    public const uint SWP_DEFERERASE = 0x2000;
    public const uint SWP_ASYNCWINDOWPOS = 0x4000;
}

[StructLayout(LayoutKind.Sequential)]
public struct APPBARDATA
{
    public int cbSize;
    public IntPtr hWnd;
    public int uCallbackMessage;
    public int uEdge;
    public RECT rc;
    public int lParam;
}

[StructLayout(LayoutKind.Sequential)]
public struct RECT
{
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;
}

public static class NativeMethods
{
    [DllImport("shell32.dll", SetLastError = true)]
    public static extern IntPtr SHAppBarMessage(int dwMessage, ref APPBARDATA pData);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
}
#endregion

public class AppBarHelper : IDisposable
{
    private readonly Window _window;
    private IntPtr _hwnd;
    private APPBARDATA _appBarData;
    private bool _registered;
    private ILogger<AppBarHelper>? _logger;

    public AppBarHelper(Window window)
    {
        _window = window;
        // 获取窗口句柄（Avalonia 11+ 方式）
        var handle = window.TryGetPlatformHandle();
        if (handle == null || handle.Handle == IntPtr.Zero)
            throw new InvalidOperationException("无法获取窗口句柄。");
        _hwnd = handle.Handle;
        
        _logger = IAppHost.GetService<ILogger<AppBarHelper>>();

        // 订阅窗口关闭事件，确保移除 AppBar
        _window.Closed += (s, e) => Unregister();
    }

    public void Register(int edge = AppBarConstants.ABE_TOP, int width = 0, int height = 50)
    {
        if (_registered) return;

        // 初始化 APPBARDATA
        _appBarData = new APPBARDATA
        {
            cbSize = Marshal.SizeOf<APPBARDATA>(),
            hWnd = _hwnd,
            uEdge = edge,
            rc = new RECT()
        };

        // 发送 ABM_NEW
        var result = NativeMethods.SHAppBarMessage(AppBarConstants.ABM_NEW, ref _appBarData);
        if (result == IntPtr.Zero)
        {
            // 注册失败
            return;
        }
        _registered = true;

        // 设置初始位置
        SetAppBarPosition(edge, width, height);
        
        _window.PositionChanged += OnPositionChanged;

        // 注册自定义消息（可选，用于响应 AppBar 通知）
        // 此处在窗口过程里处理即可
    }

    public void Unregister()
    {
        if (!_registered) return;
        _appBarData.cbSize = Marshal.SizeOf<APPBARDATA>();
        _appBarData.hWnd = _hwnd;
        NativeMethods.SHAppBarMessage(AppBarConstants.ABM_REMOVE, ref _appBarData);
        _registered = false;
    }

    // 更新位置（当窗口大小或屏幕变化时调用）
    public void UpdatePosition(int? height = null)
    {
        if (!_registered) return;
        
        var primaryScr = _window.Screens.Primary;
        if (primaryScr == null) return;
        
        var screen = primaryScr.Bounds;
        double scaling = _window.RenderScaling;
        
        // 获取期望的 AppBar 尺寸（物理像素）
        int barWidthPx, barHeightPx;
        
        if (height.HasValue)
            barHeightPx = height.Value;
        else
            barHeightPx = (int)(_window.Height * scaling);
        
        barWidthPx = (int)(_window.Width * scaling);
        
        // 根据边缘设置矩形
        RECT desiredRect = new RECT();
        switch (_appBarData.uEdge)
        {
            case AppBarConstants.ABE_TOP:
                desiredRect.Left = 0;
                desiredRect.Top = 0;
                desiredRect.Right = screen.Width;
                desiredRect.Bottom = barHeightPx;
                break;
            case AppBarConstants.ABE_BOTTOM:
                desiredRect.Left = 0;
                desiredRect.Top = screen.Height - barHeightPx;
                desiredRect.Right = screen.Width;
                desiredRect.Bottom = screen.Height;
                break;
            case AppBarConstants.ABE_LEFT:
                desiredRect.Left = 0;
                desiredRect.Top = 0;
                desiredRect.Right = barWidthPx;
                desiredRect.Bottom = screen.Height;
                break;
            case AppBarConstants.ABE_RIGHT:
                desiredRect.Left = screen.Width - barWidthPx;
                desiredRect.Top = 0;
                desiredRect.Right = screen.Width;
                desiredRect.Bottom = screen.Height;
                break;
        }
        
        _appBarData.rc = desiredRect;
        
        // 查询系统建议位置
        _appBarData.cbSize = Marshal.SizeOf<APPBARDATA>();
        NativeMethods.SHAppBarMessage(AppBarConstants.ABM_QUERYPOS, ref _appBarData);
        
        // 提交最终位置
        NativeMethods.SHAppBarMessage(AppBarConstants.ABM_SETPOS, ref _appBarData);
        
        // ⭐ 关键改动：直接使用 SetWindowPos 强制设置物理像素尺寸
        // 使用 SWP_NOSENDCHANGING 阻止系统修改我们的尺寸
        // 使用 SWP_NOACTIVATE 防止窗口激活
        // 使用 SWP_NOOWNERZORDER 不改变 Z 序所有者
        const uint flags = AppBarConstants.SWP_NOSENDCHANGING | 
                           AppBarConstants.SWP_NOACTIVATE | 
                           AppBarConstants.SWP_NOOWNERZORDER |
                           AppBarConstants.SWP_NOZORDER;
        
        NativeMethods.SetWindowPos(
            _hwnd,
            IntPtr.Zero,  // 不改变 Z 序
            _appBarData.rc.Left,
            _appBarData.rc.Top,
            _appBarData.rc.Right - _appBarData.rc.Left,   // 物理像素宽度
            _appBarData.rc.Bottom - _appBarData.rc.Top,   // 物理像素高度
            flags
        );
        
        // ⚠️ 重要：同步 Avalonia 的 Width/Height 属性
        // 虽然 SetWindowPos 已经设置了物理尺寸，但 Avalonia 的布局系统
        // 仍然需要知道窗口的逻辑尺寸，否则控件布局会错乱。
        // 我们将物理像素转换为逻辑像素来更新这些属性。
        double newWidthLogical = (_appBarData.rc.Right - _appBarData.rc.Left) / scaling;
        double newHeightLogical = (_appBarData.rc.Bottom - _appBarData.rc.Top) / scaling;
        
        // 使用反射或 Dispatcher 来避免属性变化循环
        // 方法1：直接设置（可能触发 PropertyChanged 事件）
        _window.Width = Math.Max(newWidthLogical, 0);
        _window.Height = Math.Max(newHeightLogical, 0);
        
        // 方法2：如果担心循环，可以临时禁用事件处理（需要额外实现）
        // 但为了简单起见，上面直接设置通常也可以工作
    }

    private void SetAppBarPosition(int edge, int width, int height)
    {
        // width, height 为屏幕像素，需要转为逻辑像素
        double scaling = _window.RenderScaling;
        _window.Width = width / scaling;
        _window.Height = height / scaling;
        // 位置交给 UpdatePosition 确定
        Thread.Sleep(100); // idk why it works so just lay it here
        UpdatePosition(height);   // 传入屏幕像素高度
    }

    // 处理 Windows 消息（需要挂接到窗口过程）
    public void ProcessWindowMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam)
    {
        if (!_registered) return;

        if (msg == AppBarConstants.WM_WINDOWPOSCHANGED)
        {
            // 窗口位置大小改变后，通知系统
            UpdatePosition();
        }
        else if (msg == AppBarConstants.WM_ACTIVATE)
        {
            // 激活状态改变时，通知系统
            _appBarData.cbSize = Marshal.SizeOf<APPBARDATA>();
            _appBarData.hWnd = _hwnd;
            _appBarData.lParam = (int)wParam;
            NativeMethods.SHAppBarMessage(AppBarConstants.ABM_ACTIVATE, ref _appBarData);
        }
    }
    
    public void ChangeAppBarEdge(int newEdge)
    {
        double scaling = _window.RenderScaling;
        int currentWidthPx = (int)(_window.Width * scaling);
        int currentHeightPx = (int)(_window.Height * scaling);
        Unregister();
        //_window.Hide(); _window.Show();
        Register(newEdge, currentWidthPx, currentHeightPx);
    }
    
    private void OnPositionChanged(object? sender, PixelPointEventArgs e)
    {
        if (!_registered) return;
        // 检查当前像素位置是否与预期不符（例如顶部偏移）
        //var pos = _window.Position;
        //if (pos.Y != 0) // 假设期望在顶部
        _logger ??= IAppHost.GetService<ILogger<AppBarHelper>>();
        _logger.LogTrace("检测到AppBar窗口错位，尝试强制重置");
        UpdatePosition();
    }
    
    public void Dispose() => Unregister();
}