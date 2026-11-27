using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>Summary card: small title, big number, caption, and a colored accent bar.</summary>
    public class StatCard : Control, IThemedControl
    {
        private string _title = "Title";
        private string _value = "0";
        private string _caption = "";
        private Color _accentColor = AppTheme.Secondary;

        public StatCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(260, 110);
        }

        [Category("Appearance"), DefaultValue("Title")]
        public string Title { get { return _title; } set { _title = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue("0")]
        public string Value { get { return _value; } set { _value = value ?? ""; Invalidate(); } }

        [Category("Appearance"), DefaultValue("")]
        public string Caption { get { return _caption; } set { _caption = value ?? ""; Invalidate(); } }

        [Category("Appearance")]
        public Color AccentColor { get { return _accentColor; } set { _accentColor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Background);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsHelper.FillRounded(g, rect, AppTheme.CardRadius, AppTheme.Card);
            GraphicsHelper.DrawRounded(g, rect, AppTheme.CardRadius, AppTheme.Border);

            // Colored accent bar on the left edge
            GraphicsHelper.FillRounded(g, new Rectangle(0, 18, 4, Height - 37), 2, _accentColor);

            int textWidth = Math.Max(0, Width - 40);
            TextRenderer.DrawText(g, _title, AppTheme.Small, new Rectangle(20, 16, textWidth, 20), AppTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, _value, AppTheme.StatNumber, new Rectangle(20, 36, textWidth, 40), AppTheme.Primary,
                TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, _caption, AppTheme.Small, new Rectangle(20, Height - 30, Width - 40, 18), AppTheme.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }
}
