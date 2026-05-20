using System.Drawing;
using System.Windows.Forms;

namespace Hakim.GestionBouteille.UI
{
    /// <summary>
    /// Applies the AppTheme design system to any dialog.
    /// Call DialogStyler.Apply(this) anywhere in a Form constructor
    /// (even right after InitializeComponent). Styling is deferred to the
    /// Load event so that dynamically-added controls are also styled.
    /// </summary>
    public static class DialogStyler
    {
        public static void Apply(Form form)
        {
            // Defer until Load so dynamically-added controls (Recherche, BasicData…)
            // are already in form.Controls when we walk the tree.
            form.Load += (s, e) =>
            {
                form.BackColor = AppTheme.Background;
                // NOTE: do NOT set form.Font here — changing the Form font cascades
                // to child UserControls (Recherche, BasicData…) and triggers WinForms
                // AutoScaleMode.Font rescaling, which breaks their pixel layouts.
                ApplyControls(form.Controls);
            };
        }

        // ----------------------------------------------------------------
        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control ctl in controls)
            {
                Style(ctl);
                if (ctl.Controls.Count > 0)
                    ApplyControls(ctl.Controls);
            }
        }

        private static void Style(Control ctl)
        {
            if (ctl is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (ctl is Button btn)
            {
                StyleButton(btn);
            }
            else if (ctl is TextBox tb)
            {
                tb.BackColor = AppTheme.Surface;
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = AppTheme.FontBody;
                tb.ForeColor = AppTheme.TextPrimary;
            }
            else if (ctl is Panel pnl)
            {
                StylePanel(pnl);
            }
            else if (ctl is GroupBox gb)
            {
                gb.ForeColor = AppTheme.TextSecondary;
                gb.Font = AppTheme.FontBody;
            }
            else if (ctl is Label lbl)
            {
                // Only update labels that still use the default system color
                if (lbl.ForeColor == SystemColors.ControlText)
                    lbl.ForeColor = AppTheme.TextPrimary;
            }
        }

        // ----------------------------------------------------------------
        private static void StylePanel(Panel pnl)
        {
            string name = pnl.Name.ToLowerInvariant();

            if (name.Contains("header"))
            {
                pnl.BackColor = AppTheme.PrimaryDark;
                // Ensure labels inside the header stay white
                foreach (Control child in pnl.Controls)
                {
                    if (child is Label lbl)
                        lbl.ForeColor = Color.White;
                }
            }
            else if (name.Contains("button") || name == "panelbottom" || name == "panelactions")
            {
                pnl.BackColor = AppTheme.Surface;
            }
            // gridPanel and fill panels: leave BackColor alone
        }

        // ----------------------------------------------------------------
        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = AppTheme.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = AppTheme.BorderColor;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = AppTheme.FontBody;

            // Column headers — dark navy + white text
            var hdrStyle = grid.ColumnHeadersDefaultCellStyle;
            hdrStyle.BackColor        = AppTheme.PrimaryDark;
            hdrStyle.ForeColor        = Color.White;
            hdrStyle.Font             = AppTheme.FontBold;
            hdrStyle.SelectionBackColor = AppTheme.PrimaryDark;
            hdrStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersHeight  = 32;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Default row style
            var cellStyle = grid.DefaultCellStyle;
            cellStyle.BackColor        = AppTheme.Surface;
            cellStyle.ForeColor        = AppTheme.TextPrimary;
            cellStyle.Font             = AppTheme.FontBody;
            cellStyle.SelectionBackColor = AppTheme.SelectionBack;
            cellStyle.SelectionForeColor = AppTheme.SelectionFore;

            // Alternating rows
            var altStyle = grid.AlternatingRowsDefaultCellStyle;
            altStyle.BackColor        = AppTheme.AltRow;
            altStyle.ForeColor        = AppTheme.TextPrimary;
            altStyle.SelectionBackColor = AppTheme.SelectionBack;
            altStyle.SelectionForeColor = AppTheme.SelectionFore;

            grid.RowHeadersVisible  = false;
            grid.RowTemplate.Height = 28;
        }

        // ----------------------------------------------------------------
        private static void StyleButton(Button btn)
        {
            string name = btn.Name.ToLowerInvariant();

            bool isDanger = name.Contains("supprim") || name.Contains("delete")
                         || name.Contains("delet");
            bool isSecondary = name.Contains("quit") || name.Contains("close")
                            || name.Contains("fermer") || name.Contains("annuler")
                            || name.Contains("cancel");

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = AppTheme.FontBold;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            if (isDanger)
            {
                btn.BackColor = AppTheme.Danger;
                btn.ForeColor = Color.White;
            }
            else if (isSecondary)
            {
                btn.BackColor = Color.FromArgb(226, 230, 234);
                btn.ForeColor = AppTheme.TextPrimary;
            }
            else
            {
                btn.BackColor = AppTheme.Accent;
                btn.ForeColor = Color.White;
            }
        }
    }
}
