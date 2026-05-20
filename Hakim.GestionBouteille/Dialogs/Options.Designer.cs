namespace Hakim.GestionBouteille.Dialogs
{
  partial class Options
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
      this.pnlFormHeader                   = new System.Windows.Forms.Panel();
      this.lblFormTitle                    = new System.Windows.Forms.Label();
      this.flowlayoutpanelButtons          = new System.Windows.Forms.Panel();
      this.cmdSave                         = new DevExpress.XtraEditors.SimpleButton();
      this.cmdClose                        = new DevExpress.XtraEditors.SimpleButton();
      this.grpDescription                  = new DevExpress.XtraEditors.GroupControl();
      this.label10                         = new System.Windows.Forms.Label();
      this.label9                          = new System.Windows.Forms.Label();
      this.label8                          = new System.Windows.Forms.Label();
      this.label7                          = new System.Windows.Forms.Label();
      this.numericUpDownPaintingPeriod     = new System.Windows.Forms.NumericUpDown();
      this.numericUpDownMaintenancePeriod  = new System.Windows.Forms.NumericUpDown();
      this.numericUpDownReplacementPeriod  = new System.Windows.Forms.NumericUpDown();
      this.numericUpDownRejectingPeriod    = new System.Windows.Forms.NumericUpDown();
      this.label6                          = new System.Windows.Forms.Label();
      this.label5                          = new System.Windows.Forms.Label();
      this.label4                          = new System.Windows.Forms.Label();
      this.label3                          = new System.Windows.Forms.Label();
      this.cbUpdateWeight                  = new System.Windows.Forms.CheckBox();
      this.cbSite                          = new System.Windows.Forms.ComboBox();
      this.label2                          = new System.Windows.Forms.Label();
      this.cbManufacturer                  = new System.Windows.Forms.ComboBox();
      this.label1                          = new System.Windows.Forms.Label();
      ((System.ComponentModel.ISupportInitialize)(this.grpDescription)).BeginInit();
      this.grpDescription.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPaintingPeriod)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaintenancePeriod)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownReplacementPeriod)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRejectingPeriod)).BeginInit();
      this.pnlFormHeader.SuspendLayout();
      this.flowlayoutpanelButtons.SuspendLayout();
      this.SuspendLayout();
      //
      // pnlFormHeader
      //
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(371, 48);
      this.pnlFormHeader.TabIndex = 0;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(14, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Options";
      //
      // flowlayoutpanelButtons
      //
      this.flowlayoutpanelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.flowlayoutpanelButtons.Controls.Add(this.cmdSave);
      this.flowlayoutpanelButtons.Controls.Add(this.cmdClose);
      this.flowlayoutpanelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.flowlayoutpanelButtons.Name = "flowlayoutpanelButtons";
      this.flowlayoutpanelButtons.Size = new System.Drawing.Size(371, 44);
      this.flowlayoutpanelButtons.TabIndex = 21;
      //
      // cmdSave
      //
      this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdSave.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.cmdSave.Appearance.ForeColor = System.Drawing.Color.White;
      this.cmdSave.Appearance.Options.UseBackColor = true;
      this.cmdSave.Appearance.Options.UseForeColor = true;
      this.cmdSave.Location = new System.Drawing.Point(183, 8);
      this.cmdSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.cmdSave.LookAndFeel.UseDefaultLookAndFeel = false;
      this.cmdSave.Name = "cmdSave";
      this.cmdSave.Size = new System.Drawing.Size(90, 27);
      this.cmdSave.TabIndex = 22;
      this.cmdSave.Text = "Save";
      this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
      //
      // cmdClose
      //
      this.cmdClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdClose.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.cmdClose.Appearance.ForeColor = System.Drawing.Color.White;
      this.cmdClose.Appearance.Options.UseBackColor = true;
      this.cmdClose.Appearance.Options.UseForeColor = true;
      this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cmdClose.Location = new System.Drawing.Point(281, 8);
      this.cmdClose.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.cmdClose.LookAndFeel.UseDefaultLookAndFeel = false;
      this.cmdClose.Name = "cmdClose";
      this.cmdClose.Size = new System.Drawing.Size(90, 27);
      this.cmdClose.TabIndex = 23;
      this.cmdClose.Text = "Close";
      //
      // grpDescription
      //
      this.grpDescription.Controls.Add(this.label10);
      this.grpDescription.Controls.Add(this.label9);
      this.grpDescription.Controls.Add(this.label8);
      this.grpDescription.Controls.Add(this.label7);
      this.grpDescription.Controls.Add(this.numericUpDownPaintingPeriod);
      this.grpDescription.Controls.Add(this.numericUpDownMaintenancePeriod);
      this.grpDescription.Controls.Add(this.numericUpDownReplacementPeriod);
      this.grpDescription.Controls.Add(this.numericUpDownRejectingPeriod);
      this.grpDescription.Controls.Add(this.label6);
      this.grpDescription.Controls.Add(this.label5);
      this.grpDescription.Controls.Add(this.label4);
      this.grpDescription.Controls.Add(this.label3);
      this.grpDescription.Controls.Add(this.cbUpdateWeight);
      this.grpDescription.Controls.Add(this.cbSite);
      this.grpDescription.Controls.Add(this.label2);
      this.grpDescription.Controls.Add(this.cbManufacturer);
      this.grpDescription.Controls.Add(this.label1);
      this.grpDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpDescription.Location = new System.Drawing.Point(13, 157);
      this.grpDescription.Name = "grpDescription";
      this.grpDescription.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
      this.grpDescription.Size = new System.Drawing.Size(345, 244);
      this.grpDescription.TabIndex = 7;
      this.grpDescription.Text = "Configuration";
      //
      // label10
      //
      this.label10.AutoSize = true;
      this.label10.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label10.Location = new System.Drawing.Point(187, 187);
      this.label10.Name = "label10";
      this.label10.TabIndex = 24;
      this.label10.Text = "years";
      //
      // label9
      //
      this.label9.AutoSize = true;
      this.label9.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label9.Location = new System.Drawing.Point(187, 155);
      this.label9.Name = "label9";
      this.label9.TabIndex = 23;
      this.label9.Text = "years";
      //
      // label8
      //
      this.label8.AutoSize = true;
      this.label8.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label8.Location = new System.Drawing.Point(187, 124);
      this.label8.Name = "label8";
      this.label8.TabIndex = 22;
      this.label8.Text = "years";
      //
      // label7
      //
      this.label7.AutoSize = true;
      this.label7.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label7.Location = new System.Drawing.Point(187, 91);
      this.label7.Name = "label7";
      this.label7.TabIndex = 21;
      this.label7.Text = "years";
      //
      // numericUpDownPaintingPeriod
      //
      this.numericUpDownPaintingPeriod.Location = new System.Drawing.Point(138, 120);
      this.numericUpDownPaintingPeriod.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
      this.numericUpDownPaintingPeriod.Name = "numericUpDownPaintingPeriod";
      this.numericUpDownPaintingPeriod.Size = new System.Drawing.Size(44, 23);
      this.numericUpDownPaintingPeriod.TabIndex = 16;
      //
      // numericUpDownMaintenancePeriod
      //
      this.numericUpDownMaintenancePeriod.Location = new System.Drawing.Point(138, 152);
      this.numericUpDownMaintenancePeriod.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
      this.numericUpDownMaintenancePeriod.Name = "numericUpDownMaintenancePeriod";
      this.numericUpDownMaintenancePeriod.Size = new System.Drawing.Size(44, 23);
      this.numericUpDownMaintenancePeriod.TabIndex = 18;
      //
      // numericUpDownReplacementPeriod
      //
      this.numericUpDownReplacementPeriod.Location = new System.Drawing.Point(138, 184);
      this.numericUpDownReplacementPeriod.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
      this.numericUpDownReplacementPeriod.Name = "numericUpDownReplacementPeriod";
      this.numericUpDownReplacementPeriod.Size = new System.Drawing.Size(44, 23);
      this.numericUpDownReplacementPeriod.TabIndex = 20;
      //
      // numericUpDownRejectingPeriod
      //
      this.numericUpDownRejectingPeriod.Location = new System.Drawing.Point(138, 88);
      this.numericUpDownRejectingPeriod.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
      this.numericUpDownRejectingPeriod.Name = "numericUpDownRejectingPeriod";
      this.numericUpDownRejectingPeriod.Size = new System.Drawing.Size(44, 23);
      this.numericUpDownRejectingPeriod.TabIndex = 14;
      //
      // label6
      //
      this.label6.AutoSize = true;
      this.label6.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label6.Location = new System.Drawing.Point(10, 187);
      this.label6.Name = "label6";
      this.label6.TabIndex = 19;
      this.label6.Text = "Replacement cadence";
      //
      // label5
      //
      this.label5.AutoSize = true;
      this.label5.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label5.Location = new System.Drawing.Point(10, 155);
      this.label5.Name = "label5";
      this.label5.TabIndex = 17;
      this.label5.Text = "Maintenance cadence";
      //
      // label4
      //
      this.label4.AutoSize = true;
      this.label4.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label4.Location = new System.Drawing.Point(10, 123);
      this.label4.Name = "label4";
      this.label4.TabIndex = 15;
      this.label4.Text = "Painting cadence";
      //
      // label3
      //
      this.label3.AutoSize = true;
      this.label3.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label3.Location = new System.Drawing.Point(10, 91);
      this.label3.Name = "label3";
      this.label3.TabIndex = 13;
      this.label3.Text = "Rejecting cadence";
      //
      // cbUpdateWeight
      //
      this.cbUpdateWeight.AutoSize = true;
      this.cbUpdateWeight.Location = new System.Drawing.Point(10, 216);
      this.cbUpdateWeight.Name = "cbUpdateWeight";
      this.cbUpdateWeight.Size = new System.Drawing.Size(104, 19);
      this.cbUpdateWeight.TabIndex = 12;
      this.cbUpdateWeight.Text = "UpdateWeight";
      this.cbUpdateWeight.UseVisualStyleBackColor = true;
      //
      // cbSite
      //
      this.cbSite.FormattingEnabled = true;
      this.cbSite.Location = new System.Drawing.Point(137, 56);
      this.cbSite.Name = "cbSite";
      this.cbSite.Size = new System.Drawing.Size(195, 23);
      this.cbSite.TabIndex = 11;
      //
      // label2
      //
      this.label2.AutoSize = true;
      this.label2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label2.Location = new System.Drawing.Point(10, 59);
      this.label2.Name = "label2";
      this.label2.TabIndex = 10;
      this.label2.Text = "Default site";
      //
      // cbManufacturer
      //
      this.cbManufacturer.FormattingEnabled = true;
      this.cbManufacturer.Location = new System.Drawing.Point(137, 26);
      this.cbManufacturer.Name = "cbManufacturer";
      this.cbManufacturer.Size = new System.Drawing.Size(195, 23);
      this.cbManufacturer.TabIndex = 9;
      //
      // label1
      //
      this.label1.AutoSize = true;
      this.label1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label1.Location = new System.Drawing.Point(10, 29);
      this.label1.Name = "label1";
      this.label1.TabIndex = 8;
      this.label1.Text = "Default manufacturer";
      //
      // Options
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.cmdClose;
      this.ClientSize = new System.Drawing.Size(371, 449);
      this.Controls.Add(this.grpDescription);
      this.Controls.Add(this.flowlayoutpanelButtons);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.Location = new System.Drawing.Point(10, 10);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "Options";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Options";
      this.Load += new System.EventHandler(this.Options_Load);
      this.grpDescription.ResumeLayout(false);
      this.grpDescription.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpDescription)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPaintingPeriod)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaintenancePeriod)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownReplacementPeriod)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRejectingPeriod)).EndInit();
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.flowlayoutpanelButtons.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.Panel flowlayoutpanelButtons;
    private DevExpress.XtraEditors.SimpleButton cmdSave;
    private DevExpress.XtraEditors.SimpleButton cmdClose;
    private DevExpress.XtraEditors.GroupControl grpDescription;
    private System.Windows.Forms.ComboBox cbManufacturer;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ComboBox cbSite;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.CheckBox cbUpdateWeight;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.NumericUpDown numericUpDownRejectingPeriod;
    private System.Windows.Forms.NumericUpDown numericUpDownPaintingPeriod;
    private System.Windows.Forms.NumericUpDown numericUpDownMaintenancePeriod;
    private System.Windows.Forms.NumericUpDown numericUpDownReplacementPeriod;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label7;
  }
}
