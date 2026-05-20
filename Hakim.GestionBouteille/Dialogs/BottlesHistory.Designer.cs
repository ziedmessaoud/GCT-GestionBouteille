namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class BottlesHistory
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
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
      this.pnlFormHeader        = new System.Windows.Forms.Panel();
      this.lblFormTitle         = new System.Windows.Forms.Label();
      this.grpPeriod            = new DevExpress.XtraEditors.GroupControl();
      this.txtBeginDate         = new System.Windows.Forms.MaskedTextBox();
      this.label2               = new System.Windows.Forms.Label();
      this.label1               = new System.Windows.Forms.Label();
      this.txtFinalDate         = new System.Windows.Forms.MaskedTextBox();
      this.grpSearch            = new DevExpress.XtraEditors.GroupControl();
      this.comboSites           = new System.Windows.Forms.ComboBox();
      this.comboTypes           = new System.Windows.Forms.ComboBox();
      this.comboManufacturers   = new System.Windows.Forms.ComboBox();
      this.cbSite               = new System.Windows.Forms.CheckBox();
      this.cbOperation          = new System.Windows.Forms.CheckBox();
      this.cbManufacturer       = new System.Windows.Forms.CheckBox();
      this.cbType               = new System.Windows.Forms.CheckBox();
      this.comboOperations      = new System.Windows.Forms.ComboBox();
      this.panelButtons         = new System.Windows.Forms.Panel();
      this.cmdSearch            = new DevExpress.XtraEditors.SimpleButton();
      this.cmdPrint             = new DevExpress.XtraEditors.SimpleButton();
      this.cmdClose             = new DevExpress.XtraEditors.SimpleButton();
      this.gridPanel            = new System.Windows.Forms.Panel();
      this.gridResultat         = new System.Windows.Forms.DataGridView();
      ((System.ComponentModel.ISupportInitialize)(this.grpPeriod)).BeginInit();
      this.grpPeriod.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpSearch)).BeginInit();
      this.grpSearch.SuspendLayout();
      this.pnlFormHeader.SuspendLayout();
      this.panelButtons.SuspendLayout();
      this.gridPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).BeginInit();
      this.SuspendLayout();
      //
      // pnlFormHeader
      //
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(609, 48);
      this.pnlFormHeader.TabIndex = 5;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(14, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Bottles History";
      //
      // grpPeriod
      //
      this.grpPeriod.Controls.Add(this.txtBeginDate);
      this.grpPeriod.Controls.Add(this.label2);
      this.grpPeriod.Controls.Add(this.label1);
      this.grpPeriod.Controls.Add(this.txtFinalDate);
      this.grpPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpPeriod.Location = new System.Drawing.Point(10, 58);
      this.grpPeriod.Name = "grpPeriod";
      this.grpPeriod.Size = new System.Drawing.Size(590, 69);
      this.grpPeriod.TabIndex = 0;
      this.grpPeriod.Text = "Period";
      //
      // txtBeginDate
      //
      this.txtBeginDate.Anchor = System.Windows.Forms.AnchorStyles.None;
      this.txtBeginDate.Location = new System.Drawing.Point(82, 27);
      this.txtBeginDate.Mask = "00/00/0000";
      this.txtBeginDate.Name = "txtBeginDate";
      this.txtBeginDate.Size = new System.Drawing.Size(206, 23);
      this.txtBeginDate.TabIndex = 10;
      //
      // label2
      //
      this.label2.AutoSize = true;
      this.label2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label2.Location = new System.Drawing.Point(303, 30);
      this.label2.Name = "label2";
      this.label2.TabIndex = 1;
      this.label2.Text = "Final date";
      //
      // label1
      //
      this.label1.AutoSize = true;
      this.label1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label1.Location = new System.Drawing.Point(9, 30);
      this.label1.Name = "label1";
      this.label1.TabIndex = 0;
      this.label1.Text = "Begin date";
      //
      // txtFinalDate
      //
      this.txtFinalDate.Anchor = System.Windows.Forms.AnchorStyles.None;
      this.txtFinalDate.Location = new System.Drawing.Point(371, 27);
      this.txtFinalDate.Mask = "00/00/0000";
      this.txtFinalDate.Name = "txtFinalDate";
      this.txtFinalDate.Size = new System.Drawing.Size(206, 23);
      this.txtFinalDate.TabIndex = 10;
      //
      // grpSearch
      //
      this.grpSearch.Controls.Add(this.comboSites);
      this.grpSearch.Controls.Add(this.comboTypes);
      this.grpSearch.Controls.Add(this.comboManufacturers);
      this.grpSearch.Controls.Add(this.cbSite);
      this.grpSearch.Controls.Add(this.cbOperation);
      this.grpSearch.Controls.Add(this.cbManufacturer);
      this.grpSearch.Controls.Add(this.cbType);
      this.grpSearch.Controls.Add(this.comboOperations);
      this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpSearch.Location = new System.Drawing.Point(10, 133);
      this.grpSearch.Name = "grpSearch";
      this.grpSearch.Size = new System.Drawing.Size(590, 100);
      this.grpSearch.TabIndex = 1;
      this.grpSearch.Text = "Search by";
      //
      // comboSites
      //
      this.comboSites.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboSites.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboSites.FormattingEnabled = true;
      this.comboSites.Location = new System.Drawing.Point(392, 64);
      this.comboSites.MaxDropDownItems = 13;
      this.comboSites.Name = "comboSites";
      this.comboSites.Size = new System.Drawing.Size(186, 23);
      this.comboSites.TabIndex = 40;
      //
      // comboTypes
      //
      this.comboTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboTypes.FormattingEnabled = true;
      this.comboTypes.Location = new System.Drawing.Point(392, 27);
      this.comboTypes.Name = "comboTypes";
      this.comboTypes.Size = new System.Drawing.Size(186, 23);
      this.comboTypes.TabIndex = 39;
      //
      // comboManufacturers
      //
      this.comboManufacturers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboManufacturers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboManufacturers.FormattingEnabled = true;
      this.comboManufacturers.Location = new System.Drawing.Point(112, 64);
      this.comboManufacturers.MaxDropDownItems = 13;
      this.comboManufacturers.Name = "comboManufacturers";
      this.comboManufacturers.Size = new System.Drawing.Size(186, 23);
      this.comboManufacturers.TabIndex = 38;
      //
      // cbSite
      //
      this.cbSite.AutoSize = true;
      this.cbSite.Checked = true;
      this.cbSite.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbSite.Location = new System.Drawing.Point(313, 65);
      this.cbSite.Name = "cbSite";
      this.cbSite.TabIndex = 36;
      this.cbSite.Text = "By site";
      this.cbSite.UseVisualStyleBackColor = true;
      this.cbSite.CheckedChanged += new System.EventHandler(this.cbSite_CheckedChanged);
      //
      // cbOperation
      //
      this.cbOperation.AutoSize = true;
      this.cbOperation.Checked = true;
      this.cbOperation.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbOperation.Location = new System.Drawing.Point(9, 30);
      this.cbOperation.Name = "cbOperation";
      this.cbOperation.TabIndex = 33;
      this.cbOperation.Text = " By operation";
      this.cbOperation.UseVisualStyleBackColor = true;
      this.cbOperation.CheckedChanged += new System.EventHandler(this.cbOperation_CheckedChanged);
      //
      // cbManufacturer
      //
      this.cbManufacturer.AutoSize = true;
      this.cbManufacturer.Checked = true;
      this.cbManufacturer.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbManufacturer.Location = new System.Drawing.Point(9, 65);
      this.cbManufacturer.Name = "cbManufacturer";
      this.cbManufacturer.TabIndex = 35;
      this.cbManufacturer.Text = " By manufacturer";
      this.cbManufacturer.UseVisualStyleBackColor = true;
      this.cbManufacturer.CheckedChanged += new System.EventHandler(this.cbManufacturer_CheckedChanged);
      //
      // cbType
      //
      this.cbType.AutoSize = true;
      this.cbType.Checked = true;
      this.cbType.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbType.Location = new System.Drawing.Point(313, 30);
      this.cbType.Name = "cbType";
      this.cbType.TabIndex = 34;
      this.cbType.Text = " By type";
      this.cbType.UseVisualStyleBackColor = true;
      this.cbType.CheckedChanged += new System.EventHandler(this.cbType_CheckedChanged);
      //
      // comboOperations
      //
      this.comboOperations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboOperations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboOperations.FormattingEnabled = true;
      this.comboOperations.Location = new System.Drawing.Point(112, 27);
      this.comboOperations.MaxDropDownItems = 13;
      this.comboOperations.Name = "comboOperations";
      this.comboOperations.Size = new System.Drawing.Size(186, 23);
      this.comboOperations.TabIndex = 36;
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.cmdSearch);
      this.panelButtons.Controls.Add(this.cmdPrint);
      this.panelButtons.Controls.Add(this.cmdClose);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(589, 44);
      this.panelButtons.TabIndex = 2;
      //
      // cmdSearch
      //
      this.cmdSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdSearch.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.cmdSearch.Appearance.ForeColor = System.Drawing.Color.White;
      this.cmdSearch.Appearance.Options.UseBackColor = true;
      this.cmdSearch.Appearance.Options.UseForeColor = true;
      this.cmdSearch.Location = new System.Drawing.Point(219, 8);
      this.cmdSearch.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.cmdSearch.LookAndFeel.UseDefaultLookAndFeel = false;
      this.cmdSearch.Name = "cmdSearch";
      this.cmdSearch.Size = new System.Drawing.Size(110, 27);
      this.cmdSearch.TabIndex = 0;
      this.cmdSearch.Text = "Search";
      this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
      //
      // cmdPrint
      //
      this.cmdPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdPrint.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.cmdPrint.Appearance.ForeColor = System.Drawing.Color.White;
      this.cmdPrint.Appearance.Options.UseBackColor = true;
      this.cmdPrint.Appearance.Options.UseForeColor = true;
      this.cmdPrint.Enabled = false;
      this.cmdPrint.Location = new System.Drawing.Point(337, 8);
      this.cmdPrint.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.cmdPrint.LookAndFeel.UseDefaultLookAndFeel = false;
      this.cmdPrint.Name = "cmdPrint";
      this.cmdPrint.Size = new System.Drawing.Size(110, 27);
      this.cmdPrint.TabIndex = 1;
      this.cmdPrint.Text = "Print";
      this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
      //
      // cmdClose
      //
      this.cmdClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdClose.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.cmdClose.Appearance.ForeColor = System.Drawing.Color.White;
      this.cmdClose.Appearance.Options.UseBackColor = true;
      this.cmdClose.Appearance.Options.UseForeColor = true;
      this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cmdClose.Location = new System.Drawing.Point(455, 8);
      this.cmdClose.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.cmdClose.LookAndFeel.UseDefaultLookAndFeel = false;
      this.cmdClose.Name = "cmdClose";
      this.cmdClose.Size = new System.Drawing.Size(110, 27);
      this.cmdClose.TabIndex = 2;
      this.cmdClose.Text = "Close";
      //
      // gridPanel
      //
      this.gridPanel.Controls.Add(this.gridResultat);
      this.gridPanel.Location = new System.Drawing.Point(10, 238);
      this.gridPanel.Name = "gridPanel";
      this.gridPanel.Size = new System.Drawing.Size(589, 333);
      this.gridPanel.TabIndex = 15;
      //
      // gridResultat
      //
      this.gridResultat.AllowUserToAddRows = false;
      this.gridResultat.AllowUserToDeleteRows = false;
      this.gridResultat.AllowUserToResizeColumns = false;
      this.gridResultat.AllowUserToResizeRows = false;
      this.gridResultat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridResultat.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
      this.gridResultat.BackgroundColor = System.Drawing.Color.White;
      this.gridResultat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.gridResultat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
      this.gridResultat.ColumnHeadersHeight = 28;
      this.gridResultat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      this.gridResultat.DefaultCellStyle = dataGridViewCellStyle2;
      dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
      this.gridResultat.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
      this.gridResultat.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridResultat.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
      this.gridResultat.EnableHeadersVisualStyles = false;
      this.gridResultat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.gridResultat.GridColor = System.Drawing.Color.FromArgb(224, 224, 224);
      this.gridResultat.Location = new System.Drawing.Point(0, 0);
      this.gridResultat.MultiSelect = false;
      this.gridResultat.Name = "gridResultat";
      this.gridResultat.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
      this.gridResultat.RowHeadersVisible = false;
      this.gridResultat.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.gridResultat.RowTemplate.Height = 24;
      this.gridResultat.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.gridResultat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridResultat.Size = new System.Drawing.Size(589, 333);
      this.gridResultat.TabIndex = 3;
      //
      // BottlesHistory
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.cmdClose;
      this.ClientSize = new System.Drawing.Size(609, 667);
      this.Controls.Add(this.gridPanel);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.grpSearch);
      this.Controls.Add(this.grpPeriod);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "BottlesHistory";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Bottles history";
      this.Load += new System.EventHandler(this.EtatsForm_Load);
      this.grpPeriod.ResumeLayout(false);
      this.grpPeriod.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpPeriod)).EndInit();
      this.grpSearch.ResumeLayout(false);
      this.grpSearch.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.grpSearch)).EndInit();
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.gridPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private DevExpress.XtraEditors.GroupControl grpPeriod;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.MaskedTextBox txtFinalDate;
    private System.Windows.Forms.MaskedTextBox txtBeginDate;
    private DevExpress.XtraEditors.GroupControl grpSearch;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton cmdSearch;
    private DevExpress.XtraEditors.SimpleButton cmdPrint;
    private DevExpress.XtraEditors.SimpleButton cmdClose;
    private System.Windows.Forms.Panel gridPanel;
    private System.Windows.Forms.ComboBox comboSites;
    private System.Windows.Forms.ComboBox comboTypes;
    private System.Windows.Forms.ComboBox comboManufacturers;
    private System.Windows.Forms.CheckBox cbSite;
    private System.Windows.Forms.CheckBox cbOperation;
    private System.Windows.Forms.CheckBox cbManufacturer;
    private System.Windows.Forms.CheckBox cbType;
    private System.Windows.Forms.ComboBox comboOperations;
    private System.Windows.Forms.DataGridView gridResultat;
  }
}
