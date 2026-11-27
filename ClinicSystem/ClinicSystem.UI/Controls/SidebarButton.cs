using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>Navigation button for the dark sidebar: icon, label, hover and active states.</summary>
    public class SidebarButton : Button, IThemedControl
    {
        private bool _active;
        private bool _hover;
        private string _navKey = "";

        public SidebarButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = AppTheme.SidebarBackground;
            Size = new Size(AppTheme.SidebarWidth, 46);
            Font = AppTheme.Nav;
            Cursor = Cursors.Hand;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        /// <summary>Key used by the main window to know which page this button opens.</summary>
        [Category("Behavior"), DefaultValue("")]
        public string NavKey
        {
            get { return _navKey; }
            set { _navKey = value ?? ""; }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.SidebarBackground);

            var pill = new Rectangle(12, 3, Width - 24, Height - 7);
            if (_active)
                GraphicsHelper.FillRounded(g, pill, 8, AppTheme.SidebarActive);
            else if (_hover)
                GraphicsHelper.FillRounded(g, pill, 8, AppTheme.SidebarHover);

            if (_active)
                GraphicsHelper.FillRounded(g, new Rectangle(0, 11, 4, Height - 22), 2, AppTheme.Accent);

            Color fore = _active ? Color.White : (_hover ? Color.White : AppTheme.SidebarText);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(28, 0, Math.Max(0, Width - 28 - 14), Height), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }
}
