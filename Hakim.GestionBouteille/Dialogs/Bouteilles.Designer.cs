namespace Hakim.GestionBouteille.Dialogs
{
  partial class Bouteilles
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
      this.pnlFormHeader    = new System.Windows.Forms.Panel();
      this.lblFormTitle     = new System.Windows.Forms.Label();
      this.panelButtons     = new System.Windows.Forms.Panel();
      this.btnSupprimer     = new DevExpress.XtraEditors.SimpleButton();
      this.btnClose         = new DevExpress.XtraEditors.SimpleButton();
      this.gridPanel        = new System.Windows.Forms.Panel();
      this.gridBouteilles   = new System.Windows.Forms.DataGridView();
      this.SearchBouteille  = new Hakim.GestionBouteille.Controls.RechercheBouteille();
      this.pnlFormHeader.SuspendLayout();
      this.panelButtons.SuspendLayout();
      this.gridPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridBouteilles)).BeginInit();
      this.SuspendLayout();
      //
      // pnlFormHeader
      //
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(686, 48);
      this.pnlFormHeader.TabIndex = 3;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(14, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Programmed Bottles";
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.btnSupprimer);
      this.panelButtons.Controls.Add(this.btnClose);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(666, 44);
      this.panelButtons.TabIndex = 2;
      //
      // btnSupprimer
      //
      this.btnSupprimer.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnSupprimer.Appearance.BackColor = System.Drawing.Color.FromArgb(229, 57, 53);
      this.btnSupprimer.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnSupprimer.Appearance.Options.UseBackColor = true;
      this.btnSupprimer.Appearance.Options.UseForeColor = true;
      this.btnSupprimer.Location = new System.Drawing.Point(478, 8);
      this.btnSupprimer.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnSupprimer.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnSupprimer.Name = "btnSupprimer";
      this.btnSupprimer.Size = new System.Drawing.Size(90, 27);
      this.btnSupprimer.TabIndex = 0;
      this.btnSupprimer.Text = "Delete";
      this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
      //
      // btnClose
      //
      this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnClose.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.btnClose.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnClose.Appearance.Options.UseBackColor = true;
      this.btnClose.Appearance.Options.UseForeColor = true;
      this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnClose.Location = new System.Drawing.Point(576, 8);
      this.btnClose.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnClose.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new System.Drawing.Size(90, 27);
      this.btnClose.TabIndex = 1;
      this.btnClose.Text = "Close";
      //
      // gridPanel
      //
      this.gridPanel.Controls.Add(this.gridBouteilles);
      this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridPanel.Name = "gridPanel";
      this.gridPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
      this.gridPanel.Size = new System.Drawing.Size(666, 450);
      this.gridPanel.TabIndex = 1;
      //
      // gridBouteilles
      //
      this.gridBouteilles.AllowUserToAddRows = false;
      this.gridBouteilles.AllowUserToDeleteRows = false;
      this.gridBouteilles.AllowUserToResizeColumns = false;
      this.gridBouteilles.AllowUserToResizeRows = false;
      this.gridBouteilles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridBouteilles.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
      this.gridBouteilles.BackgroundColor = System.Drawing.Color.White;
      this.gridBouteilles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.gridBouteilles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
      this.gridBouteilles.ColumnHeadersHeight = 28;
      this.gridBouteilles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      this.gridBouteilles.DefaultCellStyle = dataGridViewCellStyle2;
      dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
      this.gridBouteilles.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
      this.gridBouteilles.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
      this.gridBouteilles.EnableHeadersVisualStyles = false;
      this.gridBouteilles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.gridBouteilles.GridColor = System.Drawing.Color.FromArgb(224, 224, 224);
      this.gridBouteilles.Location = new System.Drawing.Point(0, 10);
      this.gridBouteilles.MultiSelect = false;
      this.gridBouteilles.Name = "gridBouteilles";
      this.gridBouteilles.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
      this.gridBouteilles.RowHeadersVisible = false;
      this.gridBouteilles.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.gridBouteilles.RowTemplate.Height = 24;
      this.gridBouteilles.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.gridBouteilles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridBouteilles.Size = new System.Drawing.Size(666, 440);
      this.gridBouteilles.TabIndex = 0;
      //
      // SearchBouteille
      //
      this.SearchBouteille.Dock = System.Windows.Forms.DockStyle.Top;
      this.SearchBouteille.Location = new System.Drawing.Point(10, 58);
      this.SearchBouteille.MaximumSize = new System.Drawing.Size(720, 105);
      this.SearchBouteille.Name = "SearchBouteille";
      this.SearchBouteille.Size = new System.Drawing.Size(666, 105);
      this.SearchBouteille.TabIndex = 0;
      //
      // Bouteilles
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.btnClose;
      this.ClientSize = new System.Drawing.Size(686, 623);
      this.Controls.Add(this.gridPanel);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.SearchBouteille);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(729, 800);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(692, 259);
      this.Name = "Bouteilles";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Programmed bottles";
      this.Load += new System.EventHandler(this.Bouteilles_Load);
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.gridPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridBouteilles)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private Hakim.GestionBouteille.Controls.RechercheBouteille SearchBouteille;
    private System.Windows.Forms.Panel gridPanel;
    private System.Windows.Forms.DataGridView gridBouteilles;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton btnSupprimer;
    private DevExpress.XtraEditors.SimpleButton btnClose;
  }
}
