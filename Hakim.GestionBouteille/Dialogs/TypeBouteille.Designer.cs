namespace Hakim.GestionBouteille.Dialogs
{
  partial class TypeBouteille
  {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
        components.Dispose();
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
      this.pnlFormHeader = new System.Windows.Forms.Panel();
      this.lblFormTitle  = new System.Windows.Forms.Label();
      this.panelButtons  = new System.Windows.Forms.Panel();
      this.btnAnnuler    = new DevExpress.XtraEditors.SimpleButton();
      this.btnOk         = new DevExpress.XtraEditors.SimpleButton();
      this.pnlFormHeader.SuspendLayout();
      this.panelButtons.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlFormHeader
      //
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(409, 48);
      this.pnlFormHeader.TabIndex = 2;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(14, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Bottle Type";
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.btnAnnuler);
      this.panelButtons.Controls.Add(this.btnOk);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(389, 44);
      this.panelButtons.TabIndex = 1;
      //
      // btnAnnuler
      //
      this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnAnnuler.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.btnAnnuler.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnAnnuler.Appearance.Options.UseBackColor = true;
      this.btnAnnuler.Appearance.Options.UseForeColor = true;
      this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnAnnuler.Location = new System.Drawing.Point(291, 8);
      this.btnAnnuler.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnAnnuler.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnAnnuler.Name = "btnAnnuler";
      this.btnAnnuler.Size = new System.Drawing.Size(90, 27);
      this.btnAnnuler.TabIndex = 1;
      this.btnAnnuler.Text = "Cancel";
      //
      // btnOk
      //
      this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnOk.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.btnOk.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnOk.Appearance.Options.UseBackColor = true;
      this.btnOk.Appearance.Options.UseForeColor = true;
      this.btnOk.Location = new System.Drawing.Point(193, 8);
      this.btnOk.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnOk.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnOk.Name = "btnOk";
      this.btnOk.Size = new System.Drawing.Size(90, 27);
      this.btnOk.TabIndex = 0;
      this.btnOk.Text = "OK";
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
      //
      // TypeBouteille
      //
      this.AcceptButton = this.btnOk;
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.btnAnnuler;
      this.ClientSize = new System.Drawing.Size(409, 204);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(432, 248);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(376, 232);
      this.Name = "TypeBouteille";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Bottle Type";
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton btnAnnuler;
    private DevExpress.XtraEditors.SimpleButton btnOk;
  }
}
