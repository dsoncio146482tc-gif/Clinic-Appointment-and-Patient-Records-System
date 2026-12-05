using System.Drawing;

namespace ClinicSystem.UI.Theme
{
    /// <summary>Colors and fonts used by every form. UI only.</summary>
    public static class AppTheme
    {
        // ---------- Brand ----------
        public static readonly Color Primary         = ColorTranslator.FromHtml("#183B56"); // Navy
        public static readonly Color Secondary       = ColorTranslator.FromHtml("#2F80ED"); // Blue
        public static readonly Color SecondaryDark   = ColorTranslator.FromHtml("#1C6DD0");
        public static readonly Color SecondaryPressed= ColorTranslator.FromHtml("#1759B8");
        public static readonly Color Accent          = ColorTranslator.FromHtml("#20B2AA"); // Teal

        // ---------- Surfaces ----------
        public static readonly Color Background      = ColorTranslator.FromHtml("#F5F7FA");
        public static readonly Color Card            = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color Border          = ColorTranslator.FromHtml("#E2E8F0");
        public static readonly Color RowAlt          = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color InfoLight       = ColorTranslator.FromHtml("#E8F1FD");

        // ---------- Text ----------
        public static readonly Color TextMain        = ColorTranslator.FromHtml("#263238");
        public static readonly Color TextSecondary   = ColorTranslator.FromHtml("#718096");

        // ---------- Status ----------
        public static readonly Color Success         = ColorTranslator.FromHtml("#27AE60");
        public static readonly Color Warning         = ColorTranslator.FromHtml("#F2994A");
        public static readonly Color Danger          = ColorTranslator.FromHtml("#EB5757");
        public static readonly Color DangerDark      = ColorTranslator.FromHtml("#D64545");

        // ---------- Sidebar ----------
        public static readonly Color SidebarBackground = Primary;
        public static readonly Color SidebarHover      = ColorTranslator.FromHtml("#234B6B");
        public static readonly Color SidebarActive     = ColorTranslator.FromHtml("#2A5A82");
        public static readonly Color SidebarText       = ColorTranslator.FromHtml("#B9C8D6");
        public static readonly Color SidebarMuted      = ColorTranslator.FromHtml("#8FA8BD");

        // ---------- Fonts ----------
        public static readonly Font PageTitle  = new Font("Segoe UI Semibold", 16f);
        public static readonly Font Heading    = new Font("Segoe UI Semibold", 15f);
        public static readonly Font CardTitle  = new Font("Segoe UI Semibold", 12f);
        public static readonly Font Body       = new Font("Segoe UI", 10f);
        public static readonly Font BodyBold   = new Font("Segoe UI Semibold", 10f);
        public static readonly Font Nav        = new Font("Segoe UI", 10.5f);
        public static readonly Font Small      = new Font("Segoe UI", 9f);
        public static readonly Font SmallBold  = new Font("Segoe UI Semibold", 9f);
        public static readonly Font StatNumber = new Font("Segoe UI Semibold", 22f);

        // ---------- Layout ----------
        public const int SidebarWidth = 240;
        public const int TopBarHeight = 72;
        public const int CardRadius   = 12;
        public const int ControlRadius = 8;
        public const int ControlHeight = 38;
        public const int GridHeaderHeight = 38;
        public const int GridRowHeight = 34;
        public const int FormPadding = 24;
    }
}
