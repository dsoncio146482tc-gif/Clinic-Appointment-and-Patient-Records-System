using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClinicSystem.UI.Theme
{
    /// <summary>Shared drawing helpers for rounded shapes.</summary>
    public static class GraphicsHelper
    {
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            if (r.Width <= 0 || r.Height <= 0) return path;

            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, Rectangle r, int radius, Color fill)
        {
            using (var path = RoundedRect(r, radius))
            using (var brush = new SolidBrush(fill))
                g.FillPath(brush, path);
        }

        public static void DrawRounded(Graphics g, Rectangle r, int radius, Color border)
        {
            using (var path = RoundedRect(r, radius))
            using (var pen = new Pen(border))
                g.DrawPath(pen, path);
        }

        public static void Smooth(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }
    }
}
