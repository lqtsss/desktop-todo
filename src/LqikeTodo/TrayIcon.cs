using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LqikeTodo
{
    /// <summary>
    /// 零依赖托盘：只用 Shell_NotifyIcon + 原生弹出菜单，不引任何 NuGet 包。
    /// </summary>
    public sealed class TrayIcon : IDisposable
    {
        // ── Win32 ──
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct NOTIFYICONDATA
        {
            public int cbSize;
            public IntPtr hWnd;
            public int uID;
            public int uFlags;
            public int uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
            public int dwState;
            public int dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
            public int uVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
            public int dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct POINT { public int X, Y; }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA lpData);

        [DllImport("user32.dll")]
        static extern IntPtr CreatePopupMenu();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool AppendMenu(IntPtr hMenu, int uFlags, UIntPtr uIDNewItem, string lpNewItem);
        [DllImport("user32.dll")]
        static extern bool SetMenuDefaultItem(IntPtr hMenu, uint uItem, uint fByPos);
        [DllImport("user32.dll")]
        static extern int TrackPopupMenuEx(IntPtr hMenu, int uFlags, int x, int y, IntPtr hWnd, IntPtr lptpm);
        [DllImport("user32.dll")]
        static extern bool DestroyMenu(IntPtr hMenu);
        [DllImport("user32.dll")]
        static extern bool GetCursorPos(out POINT p);
        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);
        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr hIcon);
        [DllImport("user32.dll")]
        static extern int RegisterWindowMessage(string lpString);

        const int NIM_ADD = 0, NIM_MODIFY = 1, NIM_DELETE = 2;
        const int NIF_MESSAGE = 0x01, NIF_ICON = 0x02, NIF_TIP = 0x04;
        const int WM_LBUTTONUP = 0x0202, WM_LBUTTONDBLCLK = 0x0203, WM_RBUTTONUP = 0x0205;
        const int MF_STRING = 0x0000, MF_SEPARATOR = 0x0800, MF_CHECKED = 0x0008;
        const int TPM_RIGHTBUTTON = 0x0002, TPM_RETURNCMD = 0x0100, TPM_BOTTOMALIGN = 0x0020;
        const int WM_COMMAND = 0x0111;

        readonly Window _win;
        readonly IntPtr _hwnd;
        readonly int _cbMsg;
        NOTIFYICONDATA _data;
        IntPtr _icon;
        bool _added;

        public Action OnToggle;
        public Action OnExit;
        public Func<bool> GetAutoStart;
        public Action<bool> SetAutoStart;

        public TrayIcon(Window win)
        {
            _win = win;
            _hwnd = new WindowInteropHelper(win).Handle;
            _cbMsg = RegisterWindowMessage("LqikeTodoTrayMsg");
            Create();
        }

        void Create()
        {
            string exe = Environment.ProcessPath ?? "";
            _icon = ExtractIcon(IntPtr.Zero, exe, 0);

            _data = new NOTIFYICONDATA
            {
                cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = _hwnd,
                uID = 1,
                uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
                uCallbackMessage = _cbMsg,
                hIcon = _icon,
                szTip = "待办 · 日程",
            };
            _added = Shell_NotifyIcon(NIM_ADD, ref _data);
            MainWindow.Dbg(string.Format("tray add={0} icon={1} cbSize={2} hwnd={3}", _added, _icon, _data.cbSize, _hwnd));

            var src = HwndSource.FromHwnd(_hwnd);
            src?.AddHook(WndProc);
        }

        IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == _cbMsg)
            {
                int mouse = (int)(lParam.ToInt64() & 0xFFFF);
                if (mouse == WM_LBUTTONDBLCLK || mouse == WM_LBUTTONUP)
                {
                    OnToggle?.Invoke();
                    handled = true;
                }
                else if (mouse == WM_RBUTTONUP)
                {
                    ShowMenu();
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        void ShowMenu()
        {
            var menu = CreatePopupMenu();
            try
            {
                bool auto = GetAutoStart?.Invoke() == true;
                AppendMenu(menu, MF_STRING, (UIntPtr)1, "显示 / 隐藏");
                AppendMenu(menu, MF_STRING | (auto ? MF_CHECKED : 0), (UIntPtr)2, "开机自启");
                AppendMenu(menu, MF_SEPARATOR, UIntPtr.Zero, null);
                AppendMenu(menu, MF_STRING, (UIntPtr)3, "退出");
                SetMenuDefaultItem(menu, 1, 0);

                GetCursorPos(out var p);
                SetForegroundWindow(_hwnd);
                int cmd = TrackPopupMenuEx(menu, TPM_RIGHTBUTTON | TPM_RETURNCMD | TPM_BOTTOMALIGN, p.X, p.Y, _hwnd, IntPtr.Zero);
                PostMessage(_hwnd, WM_COMMAND, IntPtr.Zero, IntPtr.Zero);   // 让菜单正常关闭

                if (cmd == 1) OnToggle?.Invoke();
                else if (cmd == 2) SetAutoStart?.Invoke(!auto);
                else if (cmd == 3) OnExit?.Invoke();
            }
            finally { DestroyMenu(menu); }
        }

        /// <summary>勾选状态变化后刷新提示（菜单下次弹出时重新读取，无需额外操作）。</summary>
        public void Refresh() { }

        public void Dispose()
        {
            try
            {
                if (_added) { _data.uFlags = 0; Shell_NotifyIcon(NIM_DELETE, ref _data); }
                if (_icon != IntPtr.Zero) DestroyIcon(_icon);
            }
            catch { }
        }
    }
}