namespace Hakim.GestionBouteille.Dialogs
{
  partial class BottleForm
  {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
      // ── Header ──────────────────────────────────────────────────────────
      this.pnlFormHeader        = new System.Windows.Forms.Panel();
      this.lblFormTitle         = new System.Windows.Forms.Label();
      // ── GroupControls (replacing GroupBox) ──────────────────────────────
      this.grpTare              = new DevExpress.XtraEditors.GroupControl();
      this.grpBottle            = new DevExpress.XtraEditors.GroupControl();
      this.grpPressure          = new DevExpress.XtraEditors.GroupControl();
      this.grpManufacturer      = new DevExpress.XtraEditors.GroupControl();
      this.grpOwner             = new DevExpress.XtraEditors.GroupControl();
      this.grpLastFiller        = new DevExpress.XtraEditors.GroupControl();
      this.grpBox               = new DevExpress.XtraEditors.GroupControl();
      // ── TextEdits (replacing TextBox / MaskedTextBox) ───────────────────
      this.txtTare              = new DevExpress.XtraEditors.TextEdit();
      this.txtUid               = new DevExpress.XtraEditors.TextEdit();
      this.txtBottleType        = new DevExpress.XtraEditors.TextEdit();
      this.txtWeight            = new DevExpress.XtraEditors.TextEdit();
      this.txtPreviousDate      = new DevExpress.XtraEditors.TextEdit();
      this.txtNextDate          = new DevExpress.XtraEditors.TextEdit();
      this.txtControlResult     = new DevExpress.XtraEditors.TextEdit();
      this.txtLastFiller        = new DevExpress.XtraEditors.TextEdit();
      this.txtLastFillerSite    = new DevExpress.XtraEditors.TextEdit();
      this.txtPreviousFillingDate = new DevExpress.XtraEditors.TextEdit();
      this.txtMinPressure       = new DevExpress.XtraEditors.TextEdit();
      this.txtMaxPressure       = new DevExpress.XtraEditors.TextEdit();
      this.txtManufacturer      = new DevExpress.XtraEditors.TextEdit();
      this.txtManufacturingDate = new DevExpress.XtraEditors.TextEdit();
      this.txtOwner             = new DevExpress.XtraEditors.TextEdit();
      this.txtSiteOwner         = new DevExpress.XtraEditors.TextEdit();
      // ── Labels (unchanged) ──────────────────────────────────────────────
      this.lbTare               = new System.Windows.Forms.Label();
      this.label3               = new System.Windows.Forms.Label();
      this.label4               = new System.Windows.Forms.Label();
      this.label7               = new System.Windows.Forms.Label();
      this.lbPrevious           = new System.Windows.Forms.Label();
      this.lbNext               = new System.Windows.Forms.Label();
      this.lbControlResult      = new System.Windows.Forms.Label();
      this.label9               = new System.Windows.Forms.Label();
      this.label1               = new System.Windows.Forms.Label();
      this.label11              = new System.Windows.Forms.Label();
      this.Min                  = new System.Windows.Forms.Label();
      this.label10              = new System.Windows.Forms.Label();
      this.label21              = new System.Windows.Forms.Label();
      this.label13              = new System.Windows.Forms.Label();
      this.label8               = new System.Windows.Forms.Label();
      this.label5               = new System.Windows.Forms.Label();

      // ISupportInitialize — begin
      this.pnlFormHeader.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpTare)).BeginInit();
      this.grpTare.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpBottle)).BeginInit();
      this.grpBottle.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpPressure)).BeginInit();
      this.grpPressure.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpManufacturer)).BeginInit();
      this.grpManufacturer.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpOwner)).BeginInit();
      this.grpOwner.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpLastFiller)).BeginInit();
      this.grpLastFiller.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpBox)).BeginInit();
      this.grpBox.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.txtTare.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtUid.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtBottleType.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtWeight.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtPreviousDate.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtNextDate.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtControlResult.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtLastFiller.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtLastFillerSite.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtPreviousFillingDate.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtMinPressure.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtMaxPressure.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtManufacturer.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtManufacturingDate.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtOwner.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtSiteOwner.Properties)).BeginInit();
      this.SuspendLayout();

      // ── pnlFormHeader ────────────────────────────────────────────────────
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(342, 48);
      this.pnlFormHeader.TabIndex = 100;
      // ── lblFormTitle ──────────────────────────────────────────────────────
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(12, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Bottle Data";

      // ── grpTare (Y: 6 → 54 = 6+48) ───────────────────────────────────────
      this.grpTare.Controls.Add(this.txtTare);
      this.grpTare.Controls.Add(this.lbTare);
      this.grpTare.Location = new System.Drawing.Point(6, 54);
      this.grpTare.Name = "grpTare";
      this.grpTare.Size = new System.Drawing.Size(329, 75);
      this.grpTare.TabIndex = 1;
      this.grpTare.Text = "Tare";
      // txtTare
      this.txtTare.Enabled = false;
      this.txtTare.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtTare.ForeColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.txtTare.Location = new System.Drawing.Point(111, 17);
      this.txtTare.Name = "txtTare";
      this.txtTare.Properties.ReadOnly = true;
      this.txtTare.Size = new System.Drawing.Size(205, 42);
      this.txtTare.TabIndex = 3;
      // lbTare
      this.lbTare.AutoSize = true;
      this.lbTare.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbTare.ForeColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.lbTare.Location = new System.Drawing.Point(12, 22);
      this.lbTare.Name = "lbTare";
      this.lbTare.TabIndex = 2;
      this.lbTare.Text = "Tare";

      // ── grpBottle (Y: 82 → 130) ───────────────────────────────────────────
      this.grpBottle.Controls.Add(this.txtWeight);
      this.grpBottle.Controls.Add(this.txtBottleType);
      this.grpBottle.Controls.Add(this.txtUid);
      this.grpBottle.Controls.Add(this.label7);
      this.grpBottle.Controls.Add(this.label4);
      this.grpBottle.Controls.Add(this.label3);
      this.grpBottle.Location = new System.Drawing.Point(6, 130);
      this.grpBottle.Name = "grpBottle";
      this.grpBottle.Size = new System.Drawing.Size(329, 102);
      this.grpBottle.TabIndex = 4;
      this.grpBottle.Text = "Bottle";
      // txtUid
      this.txtUid.Enabled = false;
      this.txtUid.Location = new System.Drawing.Point(111, 21);
      this.txtUid.Name = "txtUid";
      this.txtUid.Properties.ReadOnly = true;
      this.txtUid.Size = new System.Drawing.Size(205, 20);
      this.txtUid.TabIndex = 6;
      // label3
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(6, 24);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(42, 13);
      this.label3.TabIndex = 5;
      this.label3.Text = "UidTag";
      // txtBottleType
      this.txtBottleType.Enabled = false;
      this.txtBottleType.Location = new System.Drawing.Point(111, 47);
      this.txtBottleType.Name = "txtBottleType";
      this.txtBottleType.Properties.ReadOnly = true;
      this.txtBottleType.Size = new System.Drawing.Size(205, 20);
      this.txtBottleType.TabIndex = 8;
      // label4
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(5, 50);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(57, 13);
      this.label4.TabIndex = 7;
      this.label4.Text = "Bottle type";
      // txtWeight
      this.txtWeight.Enabled = false;
      this.txtWeight.Location = new System.Drawing.Point(111, 73);
      this.txtWeight.Name = "txtWeight";
      this.txtWeight.Properties.ReadOnly = true;
      this.txtWeight.Size = new System.Drawing.Size(205, 20);
      this.txtWeight.TabIndex = 10;
      // label7
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(7, 76);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(41, 13);
      this.label7.TabIndex = 9;
      this.label7.Text = "Weight";

      // ── grpPressure (Y: 185 → 233) ────────────────────────────────────────
      this.grpPressure.Controls.Add(this.txtMaxPressure);
      this.grpPressure.Controls.Add(this.txtMinPressure);
      this.grpPressure.Controls.Add(this.label10);
      this.grpPressure.Controls.Add(this.Min);
      this.grpPressure.Location = new System.Drawing.Point(7, 233);
      this.grpPressure.Name = "grpPressure";
      this.grpPressure.Size = new System.Drawing.Size(329, 75);
      this.grpPressure.TabIndex = 11;
      this.grpPressure.Text = "Pressure";
      // txtMinPressure
      this.txtMinPressure.Enabled = false;
      this.txtMinPressure.Location = new System.Drawing.Point(111, 21);
      this.txtMinPressure.Name = "txtMinPressure";
      this.txtMinPressure.Properties.ReadOnly = true;
      this.txtMinPressure.Size = new System.Drawing.Size(205, 20);
      this.txtMinPressure.TabIndex = 13;
      // Min
      this.Min.AutoSize = true;
      this.Min.Location = new System.Drawing.Point(6, 24);
      this.Min.Name = "Min";
      this.Min.Size = new System.Drawing.Size(24, 13);
      this.Min.TabIndex = 12;
      this.Min.Text = "Min";
      // txtMaxPressure
      this.txtMaxPressure.Enabled = false;
      this.txtMaxPressure.Location = new System.Drawing.Point(111, 47);
      this.txtMaxPressure.Name = "txtMaxPressure";
      this.txtMaxPressure.Properties.ReadOnly = true;
      this.txtMaxPressure.Size = new System.Drawing.Size(205, 20);
      this.txtMaxPressure.TabIndex = 15;
      // label10
      this.label10.AutoSize = true;
      this.label10.Location = new System.Drawing.Point(5, 50);
      this.label10.Name = "label10";
      this.label10.Size = new System.Drawing.Size(27, 13);
      this.label10.TabIndex = 14;
      this.label10.Text = "Max";

      // ── grpManufacturer (Y: 261 → 309) ───────────────────────────────────
      this.grpManufacturer.Controls.Add(this.txtManufacturer);
      this.grpManufacturer.Controls.Add(this.txtManufacturingDate);
      this.grpManufacturer.Controls.Add(this.label13);
      this.grpManufacturer.Controls.Add(this.label21);
      this.grpManufacturer.Location = new System.Drawing.Point(6, 309);
      this.grpManufacturer.Name = "grpManufacturer";
      this.grpManufacturer.Size = new System.Drawing.Size(329, 75);
      this.grpManufacturer.TabIndex = 16;
      this.grpManufacturer.Text = "Manufacturer";
      // txtManufacturer
      this.txtManufacturer.Enabled = false;
      this.txtManufacturer.Location = new System.Drawing.Point(111, 21);
      this.txtManufacturer.Name = "txtManufacturer";
      this.txtManufacturer.Properties.ReadOnly = true;
      this.txtManufacturer.Size = new System.Drawing.Size(205, 20);
      this.txtManufacturer.TabIndex = 18;
      // label21
      this.label21.AutoSize = true;
      this.label21.Location = new System.Drawing.Point(6, 24);
      this.label21.Name = "label21";
      this.label21.Size = new System.Drawing.Size(35, 13);
      this.label21.TabIndex = 17;
      this.label21.Text = "Name";
      // txtManufacturingDate
      this.txtManufacturingDate.Enabled = false;
      this.txtManufacturingDate.Location = new System.Drawing.Point(111, 47);
      this.txtManufacturingDate.Name = "txtManufacturingDate";
      this.txtManufacturingDate.Properties.ReadOnly = true;
      this.txtManufacturingDate.Size = new System.Drawing.Size(205, 20);
      this.txtManufacturingDate.TabIndex = 20;
      // label13
      this.label13.AutoSize = true;
      this.label13.Location = new System.Drawing.Point(6, 50);
      this.label13.Name = "label13";
      this.label13.Size = new System.Drawing.Size(30, 13);
      this.label13.TabIndex = 19;
      this.label13.Text = "Date";

      // ── grpOwner (Y: 337 → 385) ───────────────────────────────────────────
      this.grpOwner.Controls.Add(this.txtSiteOwner);
      this.grpOwner.Controls.Add(this.txtOwner);
      this.grpOwner.Controls.Add(this.label5);
      this.grpOwner.Controls.Add(this.label8);
      this.grpOwner.Location = new System.Drawing.Point(6, 385);
      this.grpOwner.Name = "grpOwner";
      this.grpOwner.Size = new System.Drawing.Size(329, 75);
      this.grpOwner.TabIndex = 21;
      this.grpOwner.Text = "Owner";
      // txtOwner
      this.txtOwner.Enabled = false;
      this.txtOwner.Location = new System.Drawing.Point(111, 21);
      this.txtOwner.Name = "txtOwner";
      this.txtOwner.Properties.ReadOnly = true;
      this.txtOwner.Size = new System.Drawing.Size(205, 20);
      this.txtOwner.TabIndex = 23;
      // label8
      this.label8.AutoSize = true;
      this.label8.Location = new System.Drawing.Point(6, 24);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(35, 13);
      this.label8.TabIndex = 22;
      this.label8.Text = "Name";
      // txtSiteOwner
      this.txtSiteOwner.Enabled = false;
      this.txtSiteOwner.Location = new System.Drawing.Point(111, 47);
      this.txtSiteOwner.Name = "txtSiteOwner";
      this.txtSiteOwner.Properties.ReadOnly = true;
      this.txtSiteOwner.Size = new System.Drawing.Size(205, 20);
      this.txtSiteOwner.TabIndex = 25;
      // label5
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(5, 50);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(25, 13);
      this.label5.TabIndex = 24;
      this.label5.Text = "Site";

      // ── grpLastFiller (Y: 414 → 462) ─────────────────────────────────────
      this.grpLastFiller.Controls.Add(this.label11);
      this.grpLastFiller.Controls.Add(this.txtPreviousFillingDate);
      this.grpLastFiller.Controls.Add(this.txtLastFillerSite);
      this.grpLastFiller.Controls.Add(this.txtLastFiller);
      this.grpLastFiller.Controls.Add(this.label1);
      this.grpLastFiller.Controls.Add(this.label9);
      this.grpLastFiller.Location = new System.Drawing.Point(6, 462);
      this.grpLastFiller.Name = "grpLastFiller";
      this.grpLastFiller.Size = new System.Drawing.Size(329, 102);
      this.grpLastFiller.TabIndex = 26;
      this.grpLastFiller.Text = "Last Filler";
      // txtLastFiller
      this.txtLastFiller.Enabled = false;
      this.txtLastFiller.Location = new System.Drawing.Point(111, 21);
      this.txtLastFiller.Name = "txtLastFiller";
      this.txtLastFiller.Properties.ReadOnly = true;
      this.txtLastFiller.Size = new System.Drawing.Size(205, 20);
      this.txtLastFiller.TabIndex = 28;
      // label9
      this.label9.AutoSize = true;
      this.label9.Location = new System.Drawing.Point(6, 24);
      this.label9.Name = "label9";
      this.label9.Size = new System.Drawing.Size(35, 13);
      this.label9.TabIndex = 27;
      this.label9.Text = "Name";
      // txtLastFillerSite
      this.txtLastFillerSite.Enabled = false;
      this.txtLastFillerSite.Location = new System.Drawing.Point(111, 47);
      this.txtLastFillerSite.Name = "txtLastFillerSite";
      this.txtLastFillerSite.Properties.ReadOnly = true;
      this.txtLastFillerSite.Size = new System.Drawing.Size(205, 20);
      this.txtLastFillerSite.TabIndex = 30;
      // label1
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(5, 50);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(25, 13);
      this.label1.TabIndex = 29;
      this.label1.Text = "Site";
      // txtPreviousFillingDate
      this.txtPreviousFillingDate.Enabled = false;
      this.txtPreviousFillingDate.Location = new System.Drawing.Point(111, 73);
      this.txtPreviousFillingDate.Name = "txtPreviousFillingDate";
      this.txtPreviousFillingDate.Properties.ReadOnly = true;
      this.txtPreviousFillingDate.Size = new System.Drawing.Size(205, 20);
      this.txtPreviousFillingDate.TabIndex = 32;
      // label11
      this.label11.AutoSize = true;
      this.label11.Location = new System.Drawing.Point(6, 76);
      this.label11.Name = "label11";
      this.label11.Size = new System.Drawing.Size(30, 13);
      this.label11.TabIndex = 31;
      this.label11.Text = "Date";

      // ── grpBox (Y: 517 → 565) ─────────────────────────────────────────────
      this.grpBox.Controls.Add(this.txtControlResult);
      this.grpBox.Controls.Add(this.lbControlResult);
      this.grpBox.Controls.Add(this.txtNextDate);
      this.grpBox.Controls.Add(this.txtPreviousDate);
      this.grpBox.Controls.Add(this.lbNext);
      this.grpBox.Controls.Add(this.lbPrevious);
      this.grpBox.Location = new System.Drawing.Point(6, 565);
      this.grpBox.Name = "grpBox";
      this.grpBox.Size = new System.Drawing.Size(329, 102);
      this.grpBox.TabIndex = 27;
      this.grpBox.Text = "";
      // lbPrevious
      this.lbPrevious.AutoSize = true;
      this.lbPrevious.Location = new System.Drawing.Point(6, 24);
      this.lbPrevious.Name = "lbPrevious";
      this.lbPrevious.Size = new System.Drawing.Size(48, 13);
      this.lbPrevious.TabIndex = 28;
      this.lbPrevious.Text = "Previous";
      // txtPreviousDate
      this.txtPreviousDate.Enabled = false;
      this.txtPreviousDate.Location = new System.Drawing.Point(111, 21);
      this.txtPreviousDate.Name = "txtPreviousDate";
      this.txtPreviousDate.Properties.ReadOnly = true;
      this.txtPreviousDate.Size = new System.Drawing.Size(205, 20);
      this.txtPreviousDate.TabIndex = 29;
      // lbNext
      this.lbNext.AutoSize = true;
      this.lbNext.Location = new System.Drawing.Point(5, 50);
      this.lbNext.Name = "lbNext";
      this.lbNext.Size = new System.Drawing.Size(29, 13);
      this.lbNext.TabIndex = 30;
      this.lbNext.Text = "Next";
      // txtNextDate
      this.txtNextDate.Enabled = false;
      this.txtNextDate.Location = new System.Drawing.Point(111, 47);
      this.txtNextDate.Name = "txtNextDate";
      this.txtNextDate.Properties.ReadOnly = true;
      this.txtNextDate.Size = new System.Drawing.Size(205, 20);
      this.txtNextDate.TabIndex = 31;
      // lbControlResult
      this.lbControlResult.AutoSize = true;
      this.lbControlResult.Location = new System.Drawing.Point(5, 76);
      this.lbControlResult.Name = "lbControlResult";
      this.lbControlResult.Size = new System.Drawing.Size(68, 13);
      this.lbControlResult.TabIndex = 32;
      this.lbControlResult.Text = "Control result";
      // txtControlResult
      this.txtControlResult.Enabled = false;
      this.txtControlResult.Location = new System.Drawing.Point(111, 73);
      this.txtControlResult.Name = "txtControlResult";
      this.txtControlResult.Properties.ReadOnly = true;
      this.txtControlResult.Size = new System.Drawing.Size(205, 20);
      this.txtControlResult.TabIndex = 33;

      // ── BottleForm ────────────────────────────────────────────────────────
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.ClientSize = new System.Drawing.Size(342, 734);
      this.Controls.Add(this.grpTare);
      this.Controls.Add(this.grpBottle);
      this.Controls.Add(this.grpPressure);
      this.Controls.Add(this.grpManufacturer);
      this.Controls.Add(this.grpOwner);
      this.Controls.Add(this.grpLastFiller);
      this.Controls.Add(this.grpBox);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "BottleForm";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Bottle data";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BottleForm_FormClosing);
      this.Load += new System.EventHandler(this.BottleForm_Load);

      // ISupportInitialize — end
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.txtTare.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtUid.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtBottleType.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtWeight.Properties)).EndInit();
      this.grpTare.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpTare)).EndInit();
      this.grpBottle.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpBottle)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtMinPressure.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtMaxPressure.Properties)).EndInit();
      this.grpPressure.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpPressure)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtManufacturer.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtManufacturingDate.Properties)).EndInit();
      this.grpManufacturer.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpManufacturer)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtOwner.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtSiteOwner.Properties)).EndInit();
      this.grpOwner.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpOwner)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtLastFiller.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtLastFillerSite.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtPreviousFillingDate.Properties)).EndInit();
      this.grpLastFiller.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpLastFiller)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtPreviousDate.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtNextDate.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtControlResult.Properties)).EndInit();
      this.grpBox.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.grpBox)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel                  pnlFormHeader;
    private System.Windows.Forms.Label                  lblFormTitle;
    private DevExpress.XtraEditors.GroupControl         grpTare;
    private System.Windows.Forms.Label                  lbTare;
    private DevExpress.XtraEditors.TextEdit             txtTare;
    private DevExpress.XtraEditors.GroupControl         grpBottle;
    private DevExpress.XtraEditors.TextEdit             txtUid;
    private System.Windows.Forms.Label                  label3;
    private DevExpress.XtraEditors.TextEdit             txtBottleType;
    private System.Windows.Forms.Label                  label4;
    private DevExpress.XtraEditors.TextEdit             txtWeight;
    private System.Windows.Forms.Label                  label7;
    private DevExpress.XtraEditors.GroupControl         grpPressure;
    private DevExpress.XtraEditors.TextEdit             txtMinPressure;
    private System.Windows.Forms.Label                  Min;
    private DevExpress.XtraEditors.TextEdit             txtMaxPressure;
    private System.Windows.Forms.Label                  label10;
    private DevExpress.XtraEditors.GroupControl         grpManufacturer;
    private DevExpress.XtraEditors.TextEdit             txtManufacturer;
    private System.Windows.Forms.Label                  label21;
    private DevExpress.XtraEditors.TextEdit             txtManufacturingDate;
    private System.Windows.Forms.Label                  label13;
    private DevExpress.XtraEditors.GroupControl         grpOwner;
    private DevExpress.XtraEditors.TextEdit             txtOwner;
    private System.Windows.Forms.Label                  label8;
    private DevExpress.XtraEditors.TextEdit             txtSiteOwner;
    private System.Windows.Forms.Label                  label5;
    private DevExpress.XtraEditors.GroupControl         grpLastFiller;
    private DevExpress.XtraEditors.TextEdit             txtLastFiller;
    private System.Windows.Forms.Label                  label9;
    private DevExpress.XtraEditors.TextEdit             txtLastFillerSite;
    private System.Windows.Forms.Label                  label1;
    private DevExpress.XtraEditors.TextEdit             txtPreviousFillingDate;
    private System.Windows.Forms.Label                  label11;
    private DevExpress.XtraEditors.GroupControl         grpBox;
    private System.Windows.Forms.Label                  lbPrevious;
    private DevExpress.XtraEditors.TextEdit             txtPreviousDate;
    private System.Windows.Forms.Label                  lbNext;
    private DevExpress.XtraEditors.TextEdit             txtNextDate;
    private System.Windows.Forms.Label                  lbControlResult;
    private DevExpress.XtraEditors.TextEdit             txtControlResult;
  }
}
