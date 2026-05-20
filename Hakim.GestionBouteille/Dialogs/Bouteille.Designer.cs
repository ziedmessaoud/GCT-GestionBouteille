namespace Hakim.GestionBouteille.Dialogs
{
  partial class Bouteille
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
      this.pnlFormHeader   = new System.Windows.Forms.Panel();
      this.lblFormTitle    = new System.Windows.Forms.Label();
      this.grpBouteille    = new DevExpress.XtraEditors.GroupControl();
      this.txtTare         = new System.Windows.Forms.MaskedTextBox();
      this.txtUidTag       = new System.Windows.Forms.MaskedTextBox();
      this.comboTypes      = new System.Windows.Forms.ComboBox();
      this.dateReprouve    = new System.Windows.Forms.MaskedTextBox();
      this.dateFabrication = new System.Windows.Forms.MaskedTextBox();
      this.comboSites      = new System.Windows.Forms.ComboBox();
      this.comboFabricants = new System.Windows.Forms.ComboBox();
      this.label9          = new System.Windows.Forms.Label();
      this.label8          = new System.Windows.Forms.Label();
      this.label7          = new System.Windows.Forms.Label();
      this.label6          = new System.Windows.Forms.Label();
      this.label5          = new System.Windows.Forms.Label();
      this.label4          = new System.Windows.Forms.Label();
      this.label3          = new System.Windows.Forms.Label();
      this.panelButtons    = new System.Windows.Forms.Panel();
      this.btnOk           = new DevExpress.XtraEditors.SimpleButton();
      this.btnAnnuler      = new DevExpress.XtraEditors.SimpleButton();
      ((System.ComponentModel.ISupportInitialize)(this.grpBouteille)).BeginInit();
      this.grpBouteille.SuspendLayout();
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
      this.pnlFormHeader.Size = new System.Drawing.Size(353, 48);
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
      this.lblFormTitle.Text = "Bottle";
      //
      // grpBouteille
      //
      this.grpBouteille.Controls.Add(this.txtTare);
      this.grpBouteille.Controls.Add(this.txtUidTag);
      this.grpBouteille.Controls.Add(this.comboTypes);
      this.grpBouteille.Controls.Add(this.dateReprouve);
      this.grpBouteille.Controls.Add(this.dateFabrication);
      this.grpBouteille.Controls.Add(this.comboSites);
      this.grpBouteille.Controls.Add(this.comboFabricants);
      this.grpBouteille.Controls.Add(this.label9);
      this.grpBouteille.Controls.Add(this.label8);
      this.grpBouteille.Controls.Add(this.label7);
      this.grpBouteille.Controls.Add(this.label6);
      this.grpBouteille.Controls.Add(this.label5);
      this.grpBouteille.Controls.Add(this.label4);
      this.grpBouteille.Controls.Add(this.label3);
      this.grpBouteille.Dock = System.Windows.Forms.DockStyle.Top;
      this.grpBouteille.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpBouteille.Location = new System.Drawing.Point(10, 58);
      this.grpBouteille.Name = "grpBouteille";
      this.grpBouteille.Size = new System.Drawing.Size(353, 260);
      this.grpBouteille.TabIndex = 0;
      this.grpBouteille.Text = "Bottle";
      //
      // txtTare
      //
      this.txtTare.AllowPromptAsInput = false;
      this.txtTare.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.txtTare.HidePromptOnLeave = true;
      this.txtTare.Location = new System.Drawing.Point(137, 157);
      this.txtTare.Mask = "999.999";
      this.txtTare.Name = "txtTare";
      this.txtTare.Size = new System.Drawing.Size(200, 23);
      this.txtTare.SkipLiterals = false;
      this.txtTare.TabIndex = 14;
      //
      // txtUidTag
      //
      this.txtUidTag.Location = new System.Drawing.Point(137, 26);
      this.txtUidTag.Name = "txtUidTag";
      this.txtUidTag.Size = new System.Drawing.Size(200, 23);
      this.txtUidTag.TabIndex = 1;
      //
      // comboTypes
      //
      this.comboTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboTypes.FormattingEnabled = true;
      this.comboTypes.Location = new System.Drawing.Point(137, 58);
      this.comboTypes.MaxDropDownItems = 20;
      this.comboTypes.Name = "comboTypes";
      this.comboTypes.Size = new System.Drawing.Size(200, 23);
      this.comboTypes.TabIndex = 4;
      //
      // dateReprouve
      //
      this.dateReprouve.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dateReprouve.Location = new System.Drawing.Point(137, 221);
      this.dateReprouve.Mask = "00/00/0000";
      this.dateReprouve.Name = "dateReprouve";
      this.dateReprouve.Size = new System.Drawing.Size(200, 23);
      this.dateReprouve.TabIndex = 13;
      this.dateReprouve.ValidatingType = typeof(System.DateTime);
      //
      // dateFabrication
      //
      this.dateFabrication.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dateFabrication.Location = new System.Drawing.Point(137, 189);
      this.dateFabrication.Mask = "00/00/0000";
      this.dateFabrication.Name = "dateFabrication";
      this.dateFabrication.Size = new System.Drawing.Size(200, 23);
      this.dateFabrication.TabIndex = 9;
      //
      // comboSites
      //
      this.comboSites.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboSites.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboSites.FormattingEnabled = true;
      this.comboSites.Location = new System.Drawing.Point(137, 124);
      this.comboSites.MaxDropDownItems = 20;
      this.comboSites.Name = "comboSites";
      this.comboSites.Size = new System.Drawing.Size(200, 23);
      this.comboSites.TabIndex = 6;
      //
      // comboFabricants
      //
      this.comboFabricants.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboFabricants.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboFabricants.FormattingEnabled = true;
      this.comboFabricants.Location = new System.Drawing.Point(137, 91);
      this.comboFabricants.MaxDropDownItems = 20;
      this.comboFabricants.Name = "comboFabricants";
      this.comboFabricants.Size = new System.Drawing.Size(200, 23);
      this.comboFabricants.TabIndex = 5;
      //
      // label9
      //
      this.label9.AutoSize = true;
      this.label9.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label9.Location = new System.Drawing.Point(9, 224);
      this.label9.Name = "label9";
      this.label9.TabIndex = 12;
      this.label9.Text = "Date Reprouve";
      //
      // label8
      //
      this.label8.AutoSize = true;
      this.label8.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label8.Location = new System.Drawing.Point(9, 192);
      this.label8.Name = "label8";
      this.label8.TabIndex = 10;
      this.label8.Text = "Date Fabrication";
      //
      // label7
      //
      this.label7.AutoSize = true;
      this.label7.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label7.Location = new System.Drawing.Point(9, 160);
      this.label7.Name = "label7";
      this.label7.TabIndex = 8;
      this.label7.Text = "Tare";
      //
      // label6
      //
      this.label6.AutoSize = true;
      this.label6.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label6.Location = new System.Drawing.Point(9, 128);
      this.label6.Name = "label6";
      this.label6.TabIndex = 6;
      this.label6.Text = "Site";
      //
      // label5
      //
      this.label5.AutoSize = true;
      this.label5.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label5.Location = new System.Drawing.Point(9, 96);
      this.label5.Name = "label5";
      this.label5.TabIndex = 4;
      this.label5.Text = "Fabricant";
      //
      // label4
      //
      this.label4.AutoSize = true;
      this.label4.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label4.Location = new System.Drawing.Point(9, 64);
      this.label4.Name = "label4";
      this.label4.TabIndex = 3;
      this.label4.Text = "Type";
      //
      // label3
      //
      this.label3.AutoSize = true;
      this.label3.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label3.Location = new System.Drawing.Point(9, 29);
      this.label3.Name = "label3";
      this.label3.TabIndex = 0;
      this.label3.Text = "UidTag";
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.btnOk);
      this.panelButtons.Controls.Add(this.btnAnnuler);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(353, 44);
      this.panelButtons.TabIndex = 1;
      //
      // btnOk
      //
      this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnOk.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.btnOk.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnOk.Appearance.Options.UseBackColor = true;
      this.btnOk.Appearance.Options.UseForeColor = true;
      this.btnOk.Location = new System.Drawing.Point(165, 8);
      this.btnOk.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnOk.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnOk.Name = "btnOk";
      this.btnOk.Size = new System.Drawing.Size(90, 27);
      this.btnOk.TabIndex = 0;
      this.btnOk.Text = "OK";
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
      //
      // btnAnnuler
      //
      this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnAnnuler.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.btnAnnuler.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnAnnuler.Appearance.Options.UseBackColor = true;
      this.btnAnnuler.Appearance.Options.UseForeColor = true;
      this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnAnnuler.Location = new System.Drawing.Point(263, 8);
      this.btnAnnuler.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnAnnuler.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnAnnuler.Name = "btnAnnuler";
      this.btnAnnuler.Size = new System.Drawing.Size(90, 27);
      this.btnAnnuler.TabIndex = 1;
      this.btnAnnuler.Text = "Cancel";
      //
      // Bouteille
      //
      this.AcceptButton = this.btnOk;
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.btnAnnuler;
      this.ClientSize = new System.Drawing.Size(373, 361);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.grpBouteille);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(388, 413);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(330, 391);
      this.Name = "Bouteille";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Bottle";
      this.grpBouteille.ResumeLayout(false);
      this.grpBouteille.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpBouteille)).EndInit();
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private DevExpress.XtraEditors.GroupControl grpBouteille;
    private System.Windows.Forms.ComboBox comboFabricants;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ComboBox comboSites;
    private System.Windows.Forms.MaskedTextBox dateFabrication;
    private System.Windows.Forms.MaskedTextBox dateReprouve;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton btnOk;
    private DevExpress.XtraEditors.SimpleButton btnAnnuler;
    private System.Windows.Forms.ComboBox comboTypes;
    private System.Windows.Forms.MaskedTextBox txtUidTag;
    private System.Windows.Forms.MaskedTextBox txtTare;
  }
}
