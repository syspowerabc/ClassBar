namespace ClassBar.Helpers;

using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;

// 本文件由 DeepSeek 辅助编写
// 第二次从头 Vibe

public class AppBarHelper
{
    #region Win32 API & Structs
    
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
        public int Left, Top, Right, Bottom;
    }

    public static class AppBarMessages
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
    }

    public static class AppBarEdges
    {
        public const int ABE_LEFT = 0;
        public const int ABE_TOP = 1;
        public const int ABE_RIGHT = 2;
        public const int ABE_BOTTOM = 3;
    }
    
    public static class AppBarNotifications
    {
        public const int ABN_STATECHANGE = 0x00000000;
        public const int ABN_POSCHANGED  = 0x00000001;
        public const int ABN_FULLSCREENAPP = 0x00000002;
        public const int ABN_WINDOWARRANGE = 0x00000003;
    }
    
    private const int GWLP_WNDPROC = -4;
    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
    private const int SWP_NOMOVE = 0x0002;
    private const int SWP_NOSIZE = 0x0001;
    private const int SWP_NOZORDER = 0x0004;
    private const int SWP_NOACTIVATE = 0x0010;
    public const uint SWP_NOSENDCHANGING = 0x0400;
    private const int SWP_NOOWNERZORDER = 0x0200;
    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int WS_EX_APPWINDOW = 0x00040000;

    [DllImport("shell32.dll", SetLastError = true)]
    public static extern IntPtr SHAppBarMessage(int dwMessage, ref APPBARDATA pData);

    [DllImport("user32.dll")]
    private static extern int RegisterWindowMessage(string lpString);
    
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
    
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);
    
    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    
    #endregion
    
    private readonly Window _window;
    private IntPtr _hWnd;
    private int _edge;
    private int _barSize;
    private readonly int _callbackMsgId;
    private bool _isRegistered;
    private readonly int _taskbarCreatedMsgId;
    
    private IntPtr _oldWndProc = IntPtr.Zero;
    private readonly WndProcDelegate _wndProcDelegate;
    private delegate IntPtr WndProcDelegate(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    public AppBarHelper(Window window, int edge = AppBarEdges.ABE_TOP, int barSize = 0)
    {
        _window = window;
        _edge = edge;
        _barSize = barSize;
        _callbackMsgId = RegisterWindowMessage("APPBAR_CALLBACK");
        _wndProcDelegate = WndProc;
        _taskbarCreatedMsgId = RegisterWindowMessage("TaskbarCreated");
    }
    
    public bool Register()
    {
        if (_isRegistered) return true;

        _hWnd = GetAvaloniaWindowHandle(_window);
        if (_hWnd == IntPtr.Zero) return false;
        
        var abd = new APPBARDATA();
        abd.cbSize = Marshal.SizeOf(abd);
        abd.hWnd = _hWnd;
        abd.uCallbackMessage = _callbackMsgId;
        
        var result = SHAppBarMessage(AppBarMessages.ABM_NEW, ref abd);
        _isRegistered = result != IntPtr.Zero;

        if (_isRegistered)
        {
            // 2. ★ 关键：从 Alt+Tab 中隐藏窗口 ★
            int exStyle = GetWindowLong(_hWnd, GWL_EXSTYLE);
            // 移除 WS_EX_APPWINDOW（默认会显示在 Alt+Tab）
            exStyle &= ~WS_EX_APPWINDOW;
            // 添加 WS_EX_TOOLWINDOW（工具窗口，不会出现在 Alt+Tab）
            exStyle |= WS_EX_TOOLWINDOW;
            SetWindowLong(_hWnd, GWL_EXSTYLE, exStyle);
            
            SetWindowPos(_hWnd, HWND_TOPMOST, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
            
            ApplyPositionAndSize();
            SubclassWindow();
        }
        
        return _isRegistered;
    }

    public void Unregister()
    {
        if (!_isRegistered) return;
        
        var abd = new APPBARDATA
        {
            cbSize = Marshal.SizeOf(typeof(APPBARDATA)),
            hWnd = _hWnd
        };

        UnsubclassWindow();
        
        SHAppBarMessage(AppBarMessages.ABM_REMOVE, ref abd);
        _isRegistered = false;
    }

    private IntPtr GetAvaloniaWindowHandle(Window window)
    {
        var handle = window.TryGetPlatformHandle();
        return handle?.Handle ?? IntPtr.Zero;
    }
    
    private void SubclassWindow()
    {
        if (_hWnd == IntPtr.Zero) return;
        var newProcPtr = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate);
        _oldWndProc = SetWindowLongPtr(_hWnd, GWLP_WNDPROC, newProcPtr);
    }
    
    private void UnsubclassWindow()
    {
        if (_hWnd == IntPtr.Zero || _oldWndProc == IntPtr.Zero) return;
        SetWindowLongPtr(_hWnd, GWLP_WNDPROC, _oldWndProc);
        _oldWndProc = IntPtr.Zero;
    }
    
    private IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == _callbackMsgId)
        {
            HandleAppBarNotification(wParam, lParam);
            return IntPtr.Zero; 
        }
        
        if (msg == _taskbarCreatedMsgId)
        {
            _isRegistered = false; 
            ReRegisterAppBar();
            return IntPtr.Zero;
        }
        
        return CallWindowProc(_oldWndProc, hWnd, msg, wParam, lParam);
    }
    
    private void HandleAppBarNotification(IntPtr wParam, IntPtr lParam)
    {
        int notifyCode = wParam.ToInt32();

        switch (notifyCode)
        {
            case AppBarNotifications.ABN_POSCHANGED:
                RefreshAppBarPosition(); 
                break;
            case AppBarNotifications.ABN_FULLSCREENAPP:
                HandleFullScreenApp(lParam != IntPtr.Zero);
                break;
            case AppBarNotifications.ABN_WINDOWARRANGE:
                HandleWindowArrange(lParam != IntPtr.Zero);
                break;
        }
    }
    
    private void HandleFullScreenApp(bool isOpening)
    {
        if (isOpening)
        {
            // 全屏应用打开时，不改变Z序，只确保不遮挡
            SetWindowPos(_hWnd, HWND_BOTTOM, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
        else
        {
            // 全屏应用关闭后，恢复置顶但不要强制
            SetWindowPos(_hWnd, HWND_TOPMOST, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
    }
    
    private void HandleWindowArrange(bool isArranging)
    {
        if (isArranging)
        {
            ShowWindow(_hWnd, SW_HIDE);
        }
        else
        {
            ShowWindow(_hWnd, SW_SHOW);
            ApplyPositionAndSize();
        }
    }
    
    public void SetBarSize(int newSize)
    {
        if (_barSize == newSize) return;
        _barSize = newSize;
        RefreshAppBarPosition(); 
    }
    
    public void SetEdge(int newEdge)
    {
        if (_edge == newEdge) return;
        _edge = newEdge;
        RefreshAppBarPosition(); 
    }
    
    public void RefreshAppBarPosition()
    {
        if (!_isRegistered || _hWnd == IntPtr.Zero) return;
        Avalonia.Threading.Dispatcher.UIThread.Invoke(ApplyPositionAndSize);
    }
    
    private void ApplyPositionAndSize()
    {
        var abd = new APPBARDATA
        {
            cbSize = Marshal.SizeOf(typeof(APPBARDATA)),
            hWnd = _hWnd,
            uEdge = _edge
        };

        // 1. 获取屏幕尺寸，初始化矩形
        var screen = GetScreenRect(); 
        abd.rc = new RECT
        {
            Left = 0,
            Top = 0,
            Right = screen.Right,
            Bottom = screen.Bottom
        };

        // 2. 根据当前边缘，先裁剪出你想要的厚度
        switch (_edge)
        {
            case AppBarEdges.ABE_TOP:
                abd.rc.Bottom = abd.rc.Top + _barSize;
                break;
            case AppBarEdges.ABE_BOTTOM:
                abd.rc.Top = abd.rc.Bottom - _barSize;
                break;
            case AppBarEdges.ABE_LEFT:
                abd.rc.Right = abd.rc.Left + _barSize;
                break;
            case AppBarEdges.ABE_RIGHT:
                abd.rc.Left = abd.rc.Right - _barSize;
                break;
        }

        // 3. 发送 ABM_QUERYPOS（系统会调整矩形防止冲突）
        SHAppBarMessage(AppBarMessages.ABM_QUERYPOS, ref abd);

        // 4. ★★★ 关键步骤：系统可能会改变矩形尺寸，
        //    我们必须根据边缘强制修正厚度（否则 AppBar 会被系统拉扯变形） ★★★
        switch (_edge)
        {
            case AppBarEdges.ABE_TOP:
                abd.rc.Bottom = abd.rc.Top + _barSize;
                break;
            case AppBarEdges.ABE_BOTTOM:
                abd.rc.Top = abd.rc.Bottom - _barSize;
                break;
            case AppBarEdges.ABE_LEFT:
                abd.rc.Right = abd.rc.Left + _barSize;
                break;
            case AppBarEdges.ABE_RIGHT:
                abd.rc.Left = abd.rc.Right - _barSize;
                break;
        }

        // 5. 发送 ABM_SETPOS（告知系统最终位置）
        SHAppBarMessage(AppBarMessages.ABM_SETPOS, ref abd);

        // 6. 改用 SetWindowPos
        int x = abd.rc.Left;
        int y = abd.rc.Top;
        int width = abd.rc.Right - abd.rc.Left;
        int height = abd.rc.Bottom - abd.rc.Top;
        
        SetWindowPos(
            _hWnd, 
            HWND_TOPMOST,   // 无效，因为 SWP_NOZORDER 生效
            x, y, width, height,
            SWP_NOZORDER | SWP_NOACTIVATE | SWP_NOSENDCHANGING
        );

        // 7. 【可选】同步 Avalonia 的 UI 属性（保持一致性）
        // _window.Position = new PixelPoint(abd.rc.Left, abd.rc.Top);
        // _window.Width = (abd.rc.Right - abd.rc.Left) / _window.RenderScaling;
        // _window.Height = (abd.rc.Bottom - abd.rc.Top) / _window.RenderScaling;
    }

    private RECT GetScreenRect()
    {
        var screen = _window.Screens.Primary;
        if (screen == null) return new RECT();
        return new RECT
        {
            Left = 0,
            Top = 0,
            Right = screen.Bounds.Right,
            Bottom = screen.Bounds.Bottom
        };
    }
    
    private void ReRegisterAppBar()
    {
        if (_hWnd == IntPtr.Zero) return;

        // 1. 清理残局：尝试移除旧的注册（此时系统可能已经删除了内部条目，但调用无害）
        var abd = new APPBARDATA
        {
            cbSize = Marshal.SizeOf(typeof(APPBARDATA)),
            hWnd = _hWnd
        };
        SHAppBarMessage(AppBarMessages.ABM_REMOVE, ref abd);

        // 2. 重新注册
        abd.uCallbackMessage = _callbackMsgId;
        var result = SHAppBarMessage(AppBarMessages.ABM_NEW, ref abd);
        _isRegistered = result != IntPtr.Zero;

        if (_isRegistered)
        {
            // 3. 重新申请位置和厚度（强制同步）
            ApplyPositionAndSize(); // 内部调用 ABM_QUERYPOS/SETPOS + MoveWindow
        }
    }
}