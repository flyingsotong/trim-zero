using System.Drawing;
using System.Windows.Forms;

namespace TrimZero.Services;

/// <summary>
/// The notification-area icon. Windows files it in the hidden-icon overflow, which is
/// where a background utility belongs: still reachable, never in the task bar.
/// </summary>
public sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly ContextMenuStrip _menu;

    public TrayIcon(Action show, Action quit)
    {
        _icon = new NotifyIcon
        {
            Icon = LoadIcon(),
            Text = "Trim Zero",
            Visible = true,
        };

        // Left click brings the window back; a hidden window has no other handle on the
        // desktop, so this and the Start menu are the only ways in.
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) show();
        };

        _menu = new ContextMenuStrip
        {
            Renderer = new ToolStripProfessionalRenderer(new DarkColors()),
            ForeColor = Color.FromArgb(232, 232, 236),
            ShowImageMargin = false,
            BackColor = Color.FromArgb(24, 24, 26),
        };
        _menu.Items.Add("Show Trim Zero", null, (_, _) => show());
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add("Quit", null, (_, _) => quit());
        _icon.ContextMenuStrip = _menu;
    }

    private static Icon LoadIcon()
    {
        try
        {
            var path = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(path))
            {
                var icon = Icon.ExtractAssociatedIcon(path);
                if (icon is not null) return icon;
            }
        }
        catch
        {
            // An icon is not worth failing the start for.
        }

        return SystemIcons.Application;
    }

    public void Dispose()
    {
        _icon.Visible = false; // otherwise a ghost icon stays until the pointer crosses it
        _icon.Dispose();
        _menu.Dispose();
    }

    /// <summary>The app's own palette, so the menu does not arrive as a white rectangle.</summary>
    private sealed class DarkColors : ProfessionalColorTable
    {
        private static readonly Color Surface = Color.FromArgb(24, 24, 26);
        private static readonly Color Border = Color.FromArgb(52, 52, 56);
        private static readonly Color Hover = Color.FromArgb(44, 44, 49);

        public override Color ToolStripDropDownBackground => Surface;
        public override Color MenuBorder => Border;
        public override Color MenuItemBorder => Hover;
        public override Color MenuItemSelected => Hover;
        public override Color ImageMarginGradientBegin => Surface;
        public override Color ImageMarginGradientMiddle => Surface;
        public override Color ImageMarginGradientEnd => Surface;
        public override Color SeparatorDark => Border;
        public override Color SeparatorLight => Surface;
    }
}
