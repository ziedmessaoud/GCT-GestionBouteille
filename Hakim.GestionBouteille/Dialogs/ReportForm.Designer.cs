using System.Drawing;
using System.Windows.Forms;

namespace Hakim.GestionBouteille.Dialogs.Test
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Disconnect the viewer from the report BEFORE the viewer is disposed.
                // Without this, Crystal Reports' native engine marks the report's layout
                // as "unloaded" while its internal state is still partially dirty, causing
                // the corrupted state to bleed into the next report render.
                try { crystalViewer.ReportSource = null; } catch { }
                try { crystalViewer.Dispose(); }          catch { }
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader   = new System.Windows.Forms.Panel();
            this.lblCompany  = new System.Windows.Forms.Label();
            this.lblDocTitle = new System.Windows.Forms.Label();
            this.lblMeta     = new System.Windows.Forms.Label();
            this.pnlSep      = new System.Windows.Forms.Panel();
            this.crystalViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();

            // ── Header panel ──────────────────────────────────────────────────
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 82;
            this.pnlHeader.BackColor = Color.FromArgb(30, 42, 58);
            this.pnlHeader.Padding   = new Padding(20, 0, 20, 0);
            this.pnlHeader.Controls.Add(this.lblCompany);
            this.pnlHeader.Controls.Add(this.lblDocTitle);
            this.pnlHeader.Controls.Add(this.lblMeta);

            // lblCompany
            this.lblCompany.Text      = "HAKIM TECHNOLOGIE \u2014 Syst\u00e8me GCT";
            this.lblCompany.Font      = new Font("Segoe UI", 13f, FontStyle.Bold);
            this.lblCompany.ForeColor = Color.White;
            this.lblCompany.AutoSize  = true;
            this.lblCompany.Location  = new System.Drawing.Point(20, 12);

            // lblDocTitle  (filled in code-behind)
            this.lblDocTitle.Text      = "";
            this.lblDocTitle.Font      = new Font("Segoe UI", 9.5f);
            this.lblDocTitle.ForeColor = Color.FromArgb(178, 205, 234);
            this.lblDocTitle.AutoSize  = true;
            this.lblDocTitle.Location  = new System.Drawing.Point(22, 38);

            // lblMeta  (filled in code-behind)
            this.lblMeta.Text      = "";
            this.lblMeta.Font      = new Font("Segoe UI", 8f);
            this.lblMeta.ForeColor = Color.FromArgb(130, 150, 170);
            this.lblMeta.AutoSize  = true;
            this.lblMeta.Location  = new System.Drawing.Point(22, 60);

            // ── 1 px separator ────────────────────────────────────────────────
            this.pnlSep.Dock      = DockStyle.Top;
            this.pnlSep.Height    = 2;
            this.pnlSep.BackColor = Color.FromArgb(30, 136, 229);

            // ── Crystal Reports viewer ─────────────────────────────────────────
            this.crystalViewer.ActiveViewIndex   = -1;
            this.crystalViewer.BorderStyle        = BorderStyle.None;
            this.crystalViewer.Dock               = DockStyle.Fill;
            this.crystalViewer.DisplayGroupTree   = false;
            this.crystalViewer.SelectionFormula   = "";
            this.crystalViewer.ViewTimeSelectionFormula = "";

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(980, 680);
            this.MinimumSize         = new System.Drawing.Size(800, 500);
            this.Name                = "ReportForm";
            this.Text                = "Rapport";
            this.WindowState         = FormWindowState.Maximized;
            this.FormBorderStyle     = FormBorderStyle.Sizable;

            // Controls added in correct Z-order: Fill first, then Top panels overlay
            this.Controls.Add(this.crystalViewer);
            this.Controls.Add(this.pnlSep);
            this.Controls.Add(this.pnlHeader);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel                          pnlHeader;
        private System.Windows.Forms.Label                          lblCompany;
        private System.Windows.Forms.Label                          lblDocTitle;
        private System.Windows.Forms.Label                          lblMeta;
        private System.Windows.Forms.Panel                          pnlSep;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalViewer;
    }
}
