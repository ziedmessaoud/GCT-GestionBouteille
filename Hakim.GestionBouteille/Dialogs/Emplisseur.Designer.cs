namespace Hakim.GestionBouteille.Dialogs
{
  partial class Emplisseur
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
      this.button1       = new DevExpress.XtraEditors.SimpleButton();
      this.button2       = new DevExpress.XtraEditors.SimpleButton();
      this.ctlAdresse    = new Hakim.GestionBouteille.Controls.Adresse();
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
      this.pnlFormHeader.Size = new System.Drawing.Size(409, 40);
      this.pnlFormHeader.TabIndex = 3;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Filler";
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.button1);
      this.panelButtons.Controls.Add(this.button2);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(409, 44);
      this.panelButtons.TabIndex = 2;
      //
      // button1 (Cancel)
      //
      this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.button1.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.button1.Appearance.ForeColor = System.Drawing.Color.White;
      this.button1.Appearance.Options.UseBackColor = true;
      this.button1.Appearance.Options.UseForeColor = true;
      this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.button1.Location = new System.Drawing.Point(311, 8);
      this.button1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.button1.LookAndFeel.UseDefaultLookAndFeel = false;
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(90, 27);
      this.button1.TabIndex = 1;
      this.button1.Text = "Cancel";
      //
      // button2 (OK)
      //
      this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.button2.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.button2.Appearance.ForeColor = System.Drawing.Color.White;
      this.button2.Appearance.Options.UseBackColor = true;
      this.button2.Appearance.Options.UseForeColor = true;
      this.button2.Location = new System.Drawing.Point(213, 8);
      this.button2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.button2.LookAndFeel.UseDefaultLookAndFeel = false;
      this.button2.Name = "button2";
      this.button2.Size = new System.Drawing.Size(90, 27);
      this.button2.TabIndex = 0;
      this.button2.Text = "OK";
      this.button2.Click += new System.EventHandler(this.btnOk_Click);
      //
      // ctlAdresse
      //
      this.ctlAdresse.Dock = System.Windows.Forms.DockStyle.Top;
      this.ctlAdresse.Location = new System.Drawing.Point(10, 50);
      this.ctlAdresse.Name = "ctlAdresse";
      this.ctlAdresse.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
      this.ctlAdresse.Size = new System.Drawing.Size(389, 263);
      this.ctlAdresse.TabIndex = 1;
      //
      // Emplisseur
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.AutoSize = true;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.ClientSize = new System.Drawing.Size(409, 460);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.ctlAdresse);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(455, 517);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(366, 490);
      this.Name = "Emplisseur";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Filler";
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton button1;
    private DevExpress.XtraEditors.SimpleButton button2;
    private Hakim.GestionBouteille.Controls.Adresse ctlAdresse;
  }
}
