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
        private bool _hideChars;            // UseSystemPasswordChar requested by the form
        private bool _showToggle;           // show the eye button on the right
        private bool _revealed;             // eye button pressed: password is visible
        private bool _overToggle;
        private const int ToggleWidth = 40;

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
            get { return _hideChars; }
            set { _hideChars = value; _tb.UseSystemPasswordChar = _hideChars && !_revealed; }
        }

        /// <summary>Shows an eye button on the right that reveals / hides the typed password.</summary>
        [Category("Behavior"), DefaultValue(false)]
        public bool ShowPasswordToggle
        {
            get { return _showToggle; }
            set { _showToggle = value; LayoutInner(); Invalidate(); }
        }

        /// <summary>Raised for key presses inside the text box (arrow keys, Enter, Escape...).</summary>
        public event KeyEventHandler InnerKeyDown
        {
            add { _tb.KeyDown += value; }
            remove { _tb.KeyDown -= value; }
        }

        /// <summary>Raised when the inner text box loses keyboard focus.</summary>
        public event EventHandler InnerLeave
        {
            add { _tb.Leave += value; }
            remove { _tb.Leave -= value; }
        }

        /// <summary>Puts the keyboard cursor in the text box.</summary>
        public void FocusInner()
        {
            _tb.Focus();
        }

        private Rectangle ToggleRect
        {
            get { return new Rectangle(Width - ToggleWidth, 0, ToggleWidth, Height); }
        }

        private void SetRevealed(bool revealed)
        {
            _revealed = revealed;
            _tb.UseSystemPasswordChar = _hideChars && !_revealed;
            Invalidate();
            _tb.Focus();
            _tb.SelectionStart = _tb.TextLength;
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
            int right = _showToggle ? ToggleWidth : 14;
            _tb.SetBounds(left, Math.Max(0, (Height - _tb.Height) / 2), Math.Max(10, Width - left - right), _tb.Height);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (_showToggle && ToggleRect.Contains(e.Location))
                SetRevealed(!_revealed);
            else
                _tb.Focus();
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool over = _showToggle && ToggleRect.Contains(e.Location);
            if (over != _overToggle)
            {
                _overToggle = over;
                Cursor = over ? Cursors.Hand : Cursors.IBeam;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_overToggle) { _overToggle = false; Cursor = Cursors.IBeam; Invalidate(); }
            base.OnMouseLeave(e);
        }

        /// <summary>Draws an eye (password visible) or an eye with a slash (password hidden).</summary>
        private void DrawEye(Graphics g)
        {
            Color c = _overToggle || _revealed ? AppTheme.Secondary : AppTheme.TextSecondary;
            int cx = Width - ToggleWidth / 2 - 2;
            int cy = Height / 2;
            using (var pen = new Pen(c, 1.7f))
            using (var brush = new SolidBrush(c))
            {
                g.DrawEllipse(pen, cx - 9, cy - 5, 18, 10);
                g.FillEllipse(brush, cx - 3, cy - 3, 6, 6);
                if (!_revealed)
                    g.DrawLine(pen, cx - 8, cy + 8, cx + 8, cy - 8);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            GraphicsHelper.Smooth(g);
            g.Clear(Parent != null ? Parent.BackColor : AppTheme.Card);

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsHelper.FillRounded(g, rect, AppTheme.ControlRadius, BackColor);
            GraphicsHelper.DrawRounded(g, rect, AppTheme.ControlRadius, _focused ? AppTheme.Secondary : AppTheme.Border);
            if (_showToggle) DrawEye(g);
        }
    }
}
