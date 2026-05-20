using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hakim.GestionBouteille.UI.Controls
{
    public enum ButtonVariant { Primary, Secondary, Danger }

    /// <summary>
    /// Flat button with rounded corners, teal accent, and smooth hover state.
    /// </summary>
    public class ModernButton : Button
    {
        private bool _hovered;

        public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = AppTheme.FontBold;
            ForeColor = Color.White;
            Size = new Size(90, 30);
            UseVisualStyleBackColor = false;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color bg = NormalColor();
            if (_hovered) bg = HoverColor();

            using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), AppTheme.RadiusSmall))
            using (var brush = new SolidBrush(bg))
            {
                g.FillPath(brush, path);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine);
        }

        private Color NormalColor()
        {
            switch (Variant)
            {
                case ButtonVariant.Secondary: return Color.FromArgb(226, 230, 234);
                case ButtonVariant.Danger:    return AppTheme.Danger;
                default:                      return AppTheme.Accent;
            }
        }

        private Color HoverColor()
        {
            switch (Variant)
            {
                case ButtonVariant.Secondary: return Color.FromArgb(210, 215, 220);
                case ButtonVariant.Danger:    return Color.FromArgb(220, 50, 50);
                default:                      return AppTheme.AccentHover;
            }
        }

        private static GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
