using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    public enum ButtonKind { Primary, Secondary, Danger, Ghost }

    /// <summary>Rounded flat button with hover/pressed states and an optional icon.</summary>
    public class ModernButton : Button, IThemedControl
    {
        private ButtonKind _kind = ButtonKind.Primary;
        private int _cornerRadius = AppTheme.ControlRadius;
        private bool _hover;
        private bool _pressed;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Size = new Size(120, 38);
            Font = AppTheme.BodyBold;
            Cursor = Cursors.Hand;
        }

        [Category("Appearance"), DefaultValue(ButtonKind.Primary)]
        public ButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(8)]
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Background);

            Color fill, text, border;
            switch (_kind)
            {
                case ButtonKind.Secondary:
                    fill = _hover ? AppTheme.InfoLight : AppTheme.Card;
                    text = AppTheme.Primary;
                    border = _hover ? AppTheme.Secondary : AppTheme.Border;
                    break;
                case ButtonKind.Danger:
                    fill = _pressed || _hover ? AppTheme.DangerDark : AppTheme.Danger;
                    text = Color.White;
                    border = fill;
                    break;
                case ButtonKind.Ghost:
                    fill = _hover ? AppTheme.InfoLight : (Parent != null ? Parent.BackColor : AppTheme.Background);
                    text = AppTheme.Secondary;
                    border = fill;
                    break;
                default:
                    fill = _pressed ? AppTheme.SecondaryPressed : (_hover ? AppTheme.SecondaryDark : AppTheme.Secondary);
                    text = Color.White;
                    border = fill;
                    break;
            }

            if (!Enabled)
            {
                fill = AppTheme.Border;
                text = AppTheme.TextSecondary;
                border = AppTheme.Border;
            }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsHelper.FillRounded(g, rect, _cornerRadius, fill);
            GraphicsHelper.DrawRounded(g, rect, _cornerRadius, border);

            Size textSize = TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int x = Math.Max(8, (Width - textSize.Width) / 2);

            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Math.Max(0, Width - x - 6), Height), text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                var focusRect = new Rectangle(2, 2, Width - 5, Height - 5);
                GraphicsHelper.DrawRounded(g, focusRect, Math.Max(2, _cornerRadius - 2), Color.FromArgb(120, AppTheme.Secondary));
            }
        }
    }
}
