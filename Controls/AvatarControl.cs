using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>Round avatar showing the user's initials (placeholder for a profile photo).</summary>
    public class AvatarControl : Control, IThemedControl
    {
        private string _initials = "AU";
        private Color _fillColor = AppTheme.Accent;

        public AvatarControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(40, 40);
        }

        [Category("Appearance"), DefaultValue("AU")]
        public string Initials
        {
            get { return _initials; }
            set { _initials = value ?? ""; Invalidate(); }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Card);
            using (var brush = new SolidBrush(_fillColor))
                g.FillEllipse(brush, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(g, _initials, AppTheme.SmallBold, ClientRectangle, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
