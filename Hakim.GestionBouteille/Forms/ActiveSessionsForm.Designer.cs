namespace Hakim.GestionBouteille.Forms
{
  partial class ActiveSessionsForm
  {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
      if (disposing && components != null) components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.lblTitle          = new DevExpress.XtraEditors.LabelControl();
      this.pnlSeparator      = new System.Windows.Forms.Panel();
      this.pnlToolbar        = new System.Windows.Forms.Panel();
      this.lblSubtitle       = new DevExpress.XtraEditors.LabelControl();
      this.btnRefresh        = new DevExpress.XtraEditors.SimpleButton();
      this.btnForceLogout    = new DevExpress.XtraEditors.SimpleButton();
      this.gridSessions      = new System.Windows.Forms.DataGridView();

      ((System.ComponentModel.ISupportInitialize)(this.gridSessions)).BeginInit();
      this.SuspendLayout();

      // ── Title ─────────────────────────────────────────────────
      this.lblTitle.Appearance.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
      this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(30, 42, 58);
      this.lblTitle.Appearance.Options.UseFont      = true;
      this.lblTitle.Appearance.Options.UseForeColor = true;
      this.lblTitle.Location = new System.Drawing.Point(20, 16);
      this.lblTitle.Name     = "lblTitle";
      this.lblTitle.Text     = "Sessions actives";

      // ── Separator ─────────────────────────────────────────────
      this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(220, 225, 232);
      this.pnlSeparator.Location  = new System.Drawing.Point(20, 44);
      this.pnlSeparator.Size      = new System.Drawing.Size(860, 1);
      this.pnlSeparator.Name      = "pnlSeparator";
      this.pnlSeparator.Anchor    = System.Windows.Forms.AnchorStyles.Top
                                  | System.Windows.Forms.AnchorStyles.Left
                                  | System.Windows.Forms.AnchorStyles.Right;

      // ── Toolbar ───────────────────────────────────────────────
      this.pnlToolbar.Location = new System.Drawing.Point(20, 52);
      this.pnlToolbar.Size     = new System.Drawing.Size(860, 40);
      this.pnlToolbar.Name     = "pnlToolbar";
      this.pnlToolbar.Anchor   = System.Windows.Forms.AnchorStyles.Top
                               | System.Windows.Forms.AnchorStyles.Left
                               | System.Windows.Forms.AnchorStyles.Right;
      this.pnlToolbar.Controls.Add(this.lblSubtitle);
      this.pnlToolbar.Controls.Add(this.btnRefresh);
      this.pnlToolbar.Controls.Add(this.btnForceLogout);

      // lblSubtitle
      this.lblSubtitle.Location             = new System.Drawing.Point(0, 11);
      this.lblSubtitle.Name                 = "lblSubtitle";
      this.lblSubtitle.Text                 = "Utilisateurs actuellement connectés — actualisation auto toutes les 30s";
      this.lblSubtitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(100, 110, 130);
      this.lblSubtitle.Appearance.Options.UseForeColor = true;

      // btnRefresh
      this.btnRefresh.Location = new System.Drawing.Point(670, 5);
      this.btnRefresh.Name     = "btnRefresh";
      this.btnRefresh.Size     = new System.Drawing.Size(82, 30);
      this.btnRefresh.Text     = "Actualiser";
      this.btnRefresh.Click   += new System.EventHandler(this.BtnRefresh_Click);

      // btnForceLogout
      this.btnForceLogout.Appearance.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
      this.btnForceLogout.Appearance.Options.UseBackColor = true;
      this.btnForceLogout.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnForceLogout.Appearance.Options.UseForeColor = true;
      this.btnForceLogout.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.btnForceLogout.Appearance.Options.UseFont = true;
      this.btnForceLogout.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnForceLogout.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnForceLogout.Location = new System.Drawing.Point(760, 5);
      this.btnForceLogout.Name     = "btnForceLogout";
      this.btnForceLogout.Size     = new System.Drawing.Size(100, 30);
      this.btnForceLogout.Text     = "Force Logout";
      this.btnForceLogout.Click   += new System.EventHandler(this.BtnForceLogout_Click);

      // ── Grid ──────────────────────────────────────────────────
      this.gridSessions.AllowUserToAddRows    = false;
      this.gridSessions.AllowUserToDeleteRows = false;
      this.gridSessions.ReadOnly              = true;
      this.gridSessions.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridSessions.MultiSelect           = false;
      this.gridSessions.RowHeadersVisible     = false;
      this.gridSessions.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridSessions.BackgroundColor       = System.Drawing.Color.White;
      this.gridSessions.BorderStyle           = System.Windows.Forms.BorderStyle.None;
      this.gridSessions.Font                  = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gridSessions.Location              = new System.Drawing.Point(20, 98);
      this.gridSessions.Size                  = new System.Drawing.Size(860, 380);
      this.gridSessions.Anchor                = System.Windows.Forms.AnchorStyles.Top
                                              | System.Windows.Forms.AnchorStyles.Bottom
                                              | System.Windows.Forms.AnchorStyles.Left
                                              | System.Windows.Forms.AnchorStyles.Right;
      this.gridSessions.Name                  = "gridSessions";

      // ── Form ──────────────────────────────────────────────────
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize          = new System.Drawing.Size(900, 500);
      this.MinimumSize         = new System.Drawing.Size(900, 500);
      this.Name                = "ActiveSessionsForm";
      this.Text                = "Sessions actives";
      this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Load               += new System.EventHandler(this.ActiveSessionsForm_Load);
      this.FormClosing        += new System.Windows.Forms.FormClosingEventHandler(this.ActiveSessionsForm_FormClosing);

      this.Controls.Add(this.lblTitle);
      this.Controls.Add(this.pnlSeparator);
      this.Controls.Add(this.pnlToolbar);
      this.Controls.Add(this.gridSessions);

      ((System.ComponentModel.ISupportInitialize)(this.gridSessions)).EndInit();
      this.ResumeLayout(false);
    }

    private DevExpress.XtraEditors.LabelControl  lblTitle;
    private System.Windows.Forms.Panel           pnlSeparator;
    private System.Windows.Forms.Panel           pnlToolbar;
    private DevExpress.XtraEditors.LabelControl  lblSubtitle;
    private DevExpress.XtraEditors.SimpleButton  btnRefresh;
    private DevExpress.XtraEditors.SimpleButton  btnForceLogout;
    private System.Windows.Forms.DataGridView    gridSessions;
  }
}
