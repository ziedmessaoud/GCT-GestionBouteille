using System.Drawing;

namespace Hakim.GestionBouteille.UI
{
    public static class AppTheme
    {
        // --- Primary palette ---
        public static readonly Color PrimaryDark   = Color.FromArgb(30, 42, 58);    // #1E2A3A  deep navy
        public static readonly Color PrimaryMid    = Color.FromArgb(42, 60, 82);    // sidebar mid
        public static readonly Color Accent        = Color.FromArgb(14, 165, 160);  // #0EA5A0  teal
        public static readonly Color AccentHover   = Color.FromArgb(11, 140, 135);  // teal darker
        public static readonly Color AccentLight   = Color.FromArgb(200, 240, 238); // teal wash
        public static readonly Color Background    = Color.FromArgb(245, 246, 250); // #F5F6FA
        public static readonly Color Surface       = Color.White;
        public static readonly Color BorderColor   = Color.FromArgb(226, 230, 234); // #E2E6EA

        // --- Text ---
        public static readonly Color TextPrimary   = Color.FromArgb(26, 32, 44);
        public static readonly Color TextSecondary = Color.FromArgb(100, 112, 130);
        public static readonly Color TextMuted     = Color.FromArgb(160, 170, 184);

        // --- Status ---
        public static readonly Color Success = Color.FromArgb(34, 197, 94);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Danger  = Color.FromArgb(239, 68, 68);
        public static readonly Color Info    = Color.FromArgb(59, 130, 246);

        // --- Grid ---
        public static readonly Color AltRow        = Color.FromArgb(248, 249, 252);
        public static readonly Color SelectionBack = Color.FromArgb(195, 234, 232);
        public static readonly Color SelectionFore = Color.FromArgb(26, 32, 44);

        // --- Typography ---
        public static readonly Font FontTitle    = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font FontBody     = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontBold     = new Font("Segoe UI", 9f,  FontStyle.Bold);
        public static readonly Font FontSmall    = new Font("Segoe UI", 8f,  FontStyle.Regular);

        // --- Dimensions ---
        public const int RadiusSmall  = 4;
        public const int RadiusMedium = 8;
        public const int BorderWidth  = 1;
    }
}
