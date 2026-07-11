using System;
using System.Runtime.InteropServices;

namespace DeskMate
{
    public sealed class UnityDllImportDesktopNativeBridge : IDesktopNativeBridge
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        private static readonly IntPtr HwndTopmost = new IntPtr(-1);
        private static readonly IntPtr HwndNotTopmost = new IntPtr(-2);

        private const int GwlStyle = -16;
        private const int GwlExStyle = -20;
        private const int WsPopup = unchecked((int)0x80000000);
        private const int WsVisible = 0x10000000;
        private const int WsExLayered = 0x00080000;
        private const int WsExTransparent = 0x00000020;
        private const int LwaAlpha = 0x00000002;
        private const int SwpNosize = 0x0001;
        private const int SwpNomove = 0x0002;
        private const int SwpNoactivate = 0x0010;
        private const int SwpFramechanged = 0x0020;
        private const int WmNclbuttondown = 0x00A1;
        private const int Htcaption = 0x0002;

        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point point);

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LastInputInfo plii);

        [DllImport("kernel32.dll")]
        private static extern uint GetTickCount();

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct Point
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LastInputInfo
        {
            public uint CbSize;
            public uint DwTime;
        }

        private IntPtr cachedWindow;
#endif

        public void SetTransparentWindow(bool enabled)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            IntPtr window = GetUnityWindow();
            if (window == IntPtr.Zero)
            {
                return;
            }

            int style = GetWindowLong(window, GwlStyle);
            int exStyle = GetWindowLong(window, GwlExStyle);

            if (enabled)
            {
                style = WsPopup | WsVisible;
                exStyle |= WsExLayered;
                SetWindowLong(window, GwlStyle, style);
                SetWindowLong(window, GwlExStyle, exStyle);
                SetLayeredWindowAttributes(window, 0, 255, LwaAlpha);
            }
            else
            {
                exStyle &= ~WsExLayered;
                SetWindowLong(window, GwlExStyle, exStyle);
            }

            SetWindowPos(window, IntPtr.Zero, 0, 0, 0, 0, SwpNomove | SwpNosize | SwpNoactivate | SwpFramechanged);
#endif
        }

        public void SetAlwaysOnTop(bool enabled)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            IntPtr window = GetUnityWindow();
            if (window != IntPtr.Zero)
            {
                SetWindowPos(window, enabled ? HwndTopmost : HwndNotTopmost, 0, 0, 0, 0, SwpNomove | SwpNosize | SwpNoactivate);
            }
#endif
        }

        public void SetClickThrough(bool enabled)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            IntPtr window = GetUnityWindow();
            if (window == IntPtr.Zero)
            {
                return;
            }

            int exStyle = GetWindowLong(window, GwlExStyle);
            exStyle = enabled ? exStyle | WsExTransparent | WsExLayered : exStyle & ~WsExTransparent;
            SetWindowLong(window, GwlExStyle, exStyle);
            SetWindowPos(window, IntPtr.Zero, 0, 0, 0, 0, SwpNomove | SwpNosize | SwpNoactivate | SwpFramechanged);
#endif
        }

        public void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode)
        {
            if (!enabled || mode == DesktopHitTestMode.None)
            {
                return;
            }

            // The raw Win32 fallback only supports whole-window click-through.
            // Pixel/raycast hit testing is handled by UniWindowController.
            SetClickThrough(false);
        }

        public void SetFitToMonitor(bool enabled, int monitorIndex)
        {
        }

        public void StartDrag()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            IntPtr window = GetUnityWindow();
            if (window != IntPtr.Zero)
            {
                ReleaseCapture();
                SendMessage(window, WmNclbuttondown, new IntPtr(Htcaption), IntPtr.Zero);
            }
#endif
        }

        public void EndDrag()
        {
        }

        public DesktopInputStats GetInputStats()
        {
            var stats = new DesktopInputStats();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (GetCursorPos(out Point point))
            {
                stats.MouseX = point.X;
                stats.MouseY = point.Y;
            }

            var lastInputInfo = new LastInputInfo
            {
                CbSize = (uint)Marshal.SizeOf<LastInputInfo>()
            };

            if (GetLastInputInfo(ref lastInputInfo))
            {
                stats.IdleSeconds = (GetTickCount() - lastInputInfo.DwTime) / 1000f;
            }
#endif
            return stats;
        }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        private IntPtr GetUnityWindow()
        {
            if (cachedWindow != IntPtr.Zero)
            {
                return cachedWindow;
            }

            cachedWindow = GetActiveWindow();
            if (cachedWindow == IntPtr.Zero)
            {
                cachedWindow = GetForegroundWindow();
            }

            return cachedWindow;
        }

        private static int GetWindowLong(IntPtr window, int index)
        {
            return IntPtr.Size == 8
                ? unchecked((int)GetWindowLongPtr64(window, index).ToInt64())
                : GetWindowLong32(window, index);
        }

        private static void SetWindowLong(IntPtr window, int index, int value)
        {
            if (IntPtr.Size == 8)
            {
                SetWindowLongPtr64(window, index, new IntPtr(value));
            }
            else
            {
                SetWindowLong32(window, index, value);
            }
        }
#endif
    }
}
