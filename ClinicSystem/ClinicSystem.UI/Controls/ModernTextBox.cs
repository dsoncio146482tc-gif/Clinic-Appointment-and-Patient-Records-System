using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClinicSystem.UI.Theme;

namespace ClinicSystem.UI.Controls
{
    /// <summary>
    /// Rounded text input with placeholder text and a blue focus border.
    /// Wraps a normal TextBox, so it works with the usual Text / TextChanged members.
    /// </summary>
    public class ModernTextBox : UserControl, IThemedControl
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _tb = new TextBox();
        private bool _focused;
        private string _placeholder = "";

        public ModernTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = AppTheme.Card;
            Size = new Size(240, 38);

            _tb.BorderStyle = BorderStyle.None;
            _tb.Font = AppTheme.Body;
            _tb.BackColor = AppTheme.Card;
            _tb.ForeColor = AppTheme.TextMain;
            _tb.Enter += delegate { _focused = true; Invalidate(); };
            _tb.Leave += delegate { _focused = false; Invalidate(); };
            _tb.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };
            _tb.HandleCreated += delegate { ApplyPlaceholder(); };
            Controls.Add(_tb);
            LayoutInner();
        }

        [Category("Appearance"), DefaultValue("")]
        public string PlaceholderText
        {
            get { return _placeholder; }
            set { _placeholder = value ?? ""; ApplyPlaceholder(); }
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool UseSystemPasswordChar
        {
            get { return _tb.UseSystemPasswordChar; }
            set { _tb.UseSystemPasswordChar = value; }
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool ReadOnly
        {
            get { return _tb.ReadOnly; }
            set { _tb.ReadOnly = value; }
        }

        [Category("Behavior"), DefaultValue(32767)]
        public int MaxLength
        {
            get { return _tb.MaxLength; }
            set { _tb.MaxLength = value; }
        }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DefaultValue("")]
        public override string Text
        {
            get { return _tb.Text; }
            set { _tb.Text = value; }
        }

        private void ApplyPlaceholder()
        {
            try
            {
                if (_tb.IsHandleCreated)
                    SendMessage(_tb.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
            }
            catch (Exception) { /* placeholder is cosmetic only */ }
        }

        private void LayoutInner()
        {
            int left = 14;
            _tb.SetBounds(left, Math.Max(0, (Height - _tb.Height) / 2), Math.Max(10, Width - left - 14), _tb.Height);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _tb.Focus();
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Card);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsHelper.FillRounded(g, rect, AppTheme.ControlRadius, BackColor);
            GraphicsHelper.DrawRounded(g, rect, AppTheme.ControlRadius, _focused ? AppTheme.Secondary : AppTheme.Border);
        }
    }
}
