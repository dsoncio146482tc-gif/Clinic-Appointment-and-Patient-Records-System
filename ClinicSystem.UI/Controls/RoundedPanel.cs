using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>White card with rounded corners and a thin border. Use it for every card/panel.</summary>
    public class RoundedPanel : Panel, IThemedControl
    {
        private int _cornerRadius = AppTheme.CardRadius;
        private Color _borderColor = AppTheme.Border;
        private bool _showBorder = true;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = AppTheme.Card;
            Padding = new Padding(16);
        }

        [Category("Appearance"), DefaultValue(12)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(true)]
        public bool ShowBorder
        {
            get { return _showBorder; }
            set { _showBorder = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Paint the area outside the rounded corners with the parent's color.
            e.Graphics.Clear(Parent != null ? Parent.BackColor : AppTheme.Background);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            GraphicsHelper.Smooth(e.Graphics);
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsHelper.FillRounded(e.Graphics, rect, _cornerRadius, BackColor);
            if (_showBorder)
                GraphicsHelper.DrawRounded(e.Graphics, rect, _cornerRadius, _borderColor);
        }
    }
}
