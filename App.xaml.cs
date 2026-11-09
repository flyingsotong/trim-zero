using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace TrimZero;

public partial class App : Application
{
    /// <summary>
    /// Posted by a second launch to ask the running instance to come back into view. Both
    /// processes resolve the same id from the same registered name.
    /// </summary>
    public static readonly int RestoreMessage = RegisterWindowMessage("TrimZero.Restore.4C1B");

    private const string WindowTitle = "Trim Zero";

    private Mutex? _instance;
    private Services.TrayIcon? _tray;

    protected override void OnStartup(StartupEventArgs e)
    {
        _instance = new Mutex(initiallyOwned: true, @"Local\TrimZero.SingleInstance", out bool created);
        if (!created)
        {
            FocusExisting();
            Shutdown();
            return;
        }

        base.OnStartup(e);
        bool minimized = e.Args.Contains("--minimized");
        var window = new MainWindow(e.Args.Contains("--demo"), e.Args.Contains("--settings"), e.Args.Contains("--nudge"));
        MainWindow = window;

        // The tray icon is the way back to a hidden window, so it exists for the whole
        // session and lives in the hidden-icon overflow.
        _tray = new Services.TrayIcon(window.RestoreFromBackground, window.Close);

        // A window shows a taskbar button even when it is minimized, so an auto-start that
        // only minimized still left a slot in the task bar for the whole flight. Hide it
        // instead: no window on the desktop and no button. The single instance is still
        // running, connected to the sim, with the ZERO hotkey registered; the tray icon, a
        // second launch or the Start menu asks it to show itself again.
        if (minimized) window.WindowState = WindowState.Minimized;
        window.Show();
        if (minimized) window.Hide();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _tray?.Dispose();
        _instance?.Dispose();
        base.OnExit(e);
    }

    private static void FocusExisting()
    {
        try
        {
            var current = Process.GetCurrentProcess();
            foreach (var other in Process.GetProcessesByName(current.ProcessName))
            {
                if (other.Id == current.Id) continue;

                IntPtr hidden = IntPtr.Zero;
                IntPtr shown = IntPtr.Zero;
                EnumWindows((hwnd, _) =>
                {
                    GetWindowThreadProcessId(hwnd, out int owner);
                    if (owner != other.Id) return true;

                    // WPF owns several titled helper windows (the media context, the
                    // resource-notify window). Only this one is the app's window.
                    string title = ReadTitle(hwnd);
                    if (title != WindowTitle) return true;

                    if (IsWindowVisible(hwnd)) shown = hwnd; else hidden = hwnd;
                    return true;
                }, IntPtr.Zero);

                // A window that is on screen is restored the old way, which also works for
                // an older build. A hidden one has no MainWindowHandle and can only come
                // back if the app itself shows it, so ask it to.
                if (shown != IntPtr.Zero)
                {
                    ShowWindow(shown, 9); // SW_RESTORE
                    SetForegroundWindow(shown);
                    return;
                }

                if (hidden != IntPtr.Zero)
                {
                    // This launch was started by the user, so it holds the right to take the
                    // foreground. Hand that right to the running instance, or Windows may
                    // leave its restored window behind the sim.
                    AllowSetForegroundWindow(AsfwAny);
                    if (PostMessage(hidden, RestoreMessage, IntPtr.Zero, IntPtr.Zero)) return;
                }
            }
        }
        catch
        {
            // Fall through to the message.
        }

        MessageBox.Show("Trim Zero is already running.", "Trim Zero",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

    private const int AsfwAny = -1;

    private static string ReadTitle(IntPtr hwnd)
    {
        var buffer = new System.Text.StringBuilder(256);
        GetWindowText(hwnd, buffer, buffer.Capacity);
        return buffer.ToString();
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out int processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hwnd, System.Text.StringBuilder text, int maxCount);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowVisible(IntPtr hwnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegisterWindowMessage(string name);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AllowSetForegroundWindow(int processId);
}
