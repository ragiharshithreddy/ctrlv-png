using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CtrlVPng
{
    public static class CtrlVPngWatcher
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int VK_V = 0x56;
        private const int VK_CONTROL = 0x11;
        private const int VK_SHIFT = 0x10;
        private const int VK_MENU = 0x12; // Alt

        private const uint CF_BITMAP = 2;
        private const uint CF_DIB = 8;
        private const uint CF_HDROP = 15;
        private const uint CF_DIBV5 = 17;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static readonly LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private static Control _invoker;
        private static bool _dialogOpen = false;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public Rectangle rcCaret;
        }

        [DllImport("user32.dll")]
        private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

        [DllImport("user32.dll")]
        private static extern bool IsClipboardFormatAvailable(uint format);

        [STAThread]
        public static void Main()
        {
            Start();
        }

        public static void Start()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\CtrlVPngWatcherMutex", out createdNew))
            {
                if (!createdNew)
                    return;

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                var hiddenForm = new Form
                {
                    ShowInTaskbar = false,
                    Opacity = 0,
                    FormBorderStyle = FormBorderStyle.None,
                    Size = new Size(0, 0)
                };
                hiddenForm.Load += (s, e) => hiddenForm.Hide();
                _invoker = hiddenForm;
                IntPtr forceHandle = hiddenForm.Handle;

                var trayIcon = new NotifyIcon
                {
                    Icon = SystemIcons.Application,
                    Text = "Ctrl+V Image to PNG (Active)",
                    Visible = true
                };

                var menu = new ContextMenuStrip();
                menu.Items.Add("About", null, (s, e) =>
                    MessageBox.Show(
                        "Ctrl+V PNG is active.\nCopy any image from the web, open a folder, and press Ctrl+V.",
                        "Ctrl+V PNG",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information));
                menu.Items.Add("Exit", null, (s, e) =>
                {
                    trayIcon.Visible = false;
                    Application.Exit();
                });
                trayIcon.ContextMenuStrip = menu;

                _hookID = SetHook(_proc);
                Application.Run();

                if (_hookID != IntPtr.Zero)
                    UnhookWindowsHookEx(_hookID);

                trayIcon.Dispose();
                hiddenForm.Dispose();
            }
        }

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private static string GetWindowClass(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
                return string.Empty;

            var sb = new StringBuilder(256);
            GetClassName(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private static bool IsTextInputFocused(IntPtr fgHwnd)
        {
            uint pid;
            uint tid = GetWindowThreadProcessId(fgHwnd, out pid);
            var info = new GUITHREADINFO { cbSize = Marshal.SizeOf(typeof(GUITHREADINFO)) };

            if (GetGUIThreadInfo(tid, ref info) && info.hwndFocus != IntPtr.Zero)
            {
                string focusClass = GetWindowClass(info.hwndFocus);
                if (focusClass == "Edit" ||
                    focusClass.StartsWith("RichEdit", StringComparison.Ordinal) ||
                    focusClass == "SearchEditBox")
                {
                    return true;
                }
            }
            return false;
        }

        private static bool ClipboardHasRawImage()
        {
            bool hasImage = IsClipboardFormatAvailable(CF_BITMAP) ||
                            IsClipboardFormatAvailable(CF_DIB) ||
                            IsClipboardFormatAvailable(CF_DIBV5);
            bool hasFiles = IsClipboardFormatAvailable(CF_HDROP);
            return hasImage && !hasFiles;
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !_dialogOpen && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
            {
                int vkCode = Marshal.ReadInt32(lParam);
                if (vkCode == VK_V)
                {
                    bool ctrlDown = (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
                    bool shiftDown = (GetAsyncKeyState(VK_SHIFT) & 0x8000) != 0;
                    bool altDown = (GetAsyncKeyState(VK_MENU) & 0x8000) != 0;

                    if (ctrlDown && !shiftDown && !altDown)
                    {
                        IntPtr fg = GetForegroundWindow();
                        string cls = GetWindowClass(fg);
                        bool isExplorer = cls == "CabinetWClass" || cls == "ExploreWClass";
                        bool isDesktop = cls == "Progman" || cls == "WorkerW";

                        if ((isExplorer || isDesktop) && !IsTextInputFocused(fg) && ClipboardHasRawImage())
                        {
                            _dialogOpen = true;
                            IntPtr targetHwnd = fg;
                            bool onDesktop = isDesktop;
                            _invoker.BeginInvoke(new Action(() => ShowSaveDialog(targetHwnd, onDesktop)));
                            return (IntPtr)1;
                        }
                    }
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private static string GetExplorerFolder(IntPtr hwnd, bool isDesktop)
        {
            if (isDesktop)
                return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            try
            {
                Type shellType = Type.GetTypeFromProgID("Shell.Application");
                dynamic shell = Activator.CreateInstance(shellType);
                foreach (dynamic win in shell.Windows())
                {
                    try
                    {
                        if ((IntPtr)win.HWND == hwnd)
                        {
                            string path = win.Document.Folder.Self.Path;
                            if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                                return path;
                        }
                    }
                    catch
                    {
                        // Skip non-standard shell windows (e.g., IE or virtual views)
                    }
                }
            }
            catch
            {
                // Fall back to Desktop if Shell COM is unavailable
            }

            return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        private static void ShowSaveDialog(IntPtr hwnd, bool isDesktop)
        {
            try
            {
                if (!Clipboard.ContainsImage())
                    return;

                string folder = GetExplorerFolder(hwnd, isDesktop);
                using (var dlg = new SaveFileDialog())
                {
                    dlg.InitialDirectory = folder;
                    dlg.Filter = "PNG Image (*.png)|*.png";
                    dlg.DefaultExt = "png";
                    dlg.FileName = "image_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                    dlg.RestoreDirectory = true;

                    using (var topOwner = new Form { TopMost = true })
                    {
                        if (dlg.ShowDialog(topOwner) == DialogResult.OK)
                        {
                            using (Image img = Clipboard.GetImage())
                            {
                                if (img != null)
                                    img.Save(dlg.FileName, ImageFormat.Png);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save image: " + ex.Message, "Ctrl+V PNG",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dialogOpen = false;
            }
        }
    }
}
