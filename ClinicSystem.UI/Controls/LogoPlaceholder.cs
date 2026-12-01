using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>Clinic logo placeholder: teal rounded square with a white medical cross.</summary>
    public class LogoPlaceholder : Control, IThemedControl
    {
        public LogoPlaceholder()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(44, 44);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.SidebarBackground);
            GraphicsHelper.FillRounded(g, new Rectangle(0, 0, Width - 1, Height - 1), 12, AppTheme.Accent);

            int arm = Width / 6;
            int len = Width / 2;
            int cx = Width / 2, cy = Height / 2;
            using (var brush = new SolidBrush(Color.White))
            {
                g.FillRectangle(brush, cx - arm / 2, cy - len / 2, arm, len);
                g.FillRectangle(brush, cx - len / 2, cy - arm / 2, len, arm);
            }
        }
    }
}
