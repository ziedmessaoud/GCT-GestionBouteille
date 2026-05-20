namespace Hakim.GestionBouteille.Dialogs
{
  partial class Terminaux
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
      this.pnlFormHeader  = new System.Windows.Forms.Panel();
      this.lblFormTitle   = new System.Windows.Forms.Label();
      this.panelButtons   = new System.Windows.Forms.Panel();
      this.btnAjout       = new DevExpress.XtraEditors.SimpleButton();
      this.btnModifier    = new DevExpress.XtraEditors.SimpleButton();
      this.btnSupprim     = new DevExpress.XtraEditors.SimpleButton();
      this.btnQuit        = new DevExpress.XtraEditors.SimpleButton();
      this.gridPanel      = new System.Windows.Forms.Panel();
      this.gridTerminaux  = new System.Windows.Forms.DataGridView();
      this.pnlFormHeader.SuspendLayout();
      this.panelButtons.SuspendLayout();
      this.gridPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridTerminaux)).BeginInit();
      this.SuspendLayout();
      //
      // pnlFormHeader
      //
      this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(28, 58, 110);
      this.pnlFormHeader.Controls.Add(this.lblFormTitle);
      this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
      this.pnlFormHeader.Name = "pnlFormHeader";
      this.pnlFormHeader.Size = new System.Drawing.Size(647, 40);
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
      this.lblFormTitle.Text = "Terminals";
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.btnAjout);
      this.panelButtons.Controls.Add(this.btnModifier);
      this.panelButtons.Controls.Add(this.btnSupprim);
      this.panelButtons.Controls.Add(this.btnQuit);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(647, 44);
      this.panelButtons.TabIndex = 2;
      //
      // btnAjout
      //
      this.btnAjout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnAjout.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.btnAjout.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnAjout.Appearance.Options.UseBackColor = true;
      this.btnAjout.Appearance.Options.UseForeColor = true;
      this.btnAjout.Location = new System.Drawing.Point(275, 8);
      this.btnAjout.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnAjout.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnAjout.Name = "btnAjout";
      this.btnAjout.Size = new System.Drawing.Size(90, 27);
      this.btnAjout.TabIndex = 0;
      this.btnAjout.Text = "Add";
      this.btnAjout.Click += new System.EventHandler(this.btnAjout_Click);
      //
      // btnModifier
      //
      this.btnModifier.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnModifier.Appearance.BackColor = System.Drawing.Color.FromArgb(245, 124, 0);
      this.btnModifier.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnModifier.Appearance.Options.UseBackColor = true;
      this.btnModifier.Appearance.Options.UseForeColor = true;
      this.btnModifier.Location = new System.Drawing.Point(373, 8);
      this.btnModifier.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnModifier.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnModifier.Name = "btnModifier";
      this.btnModifier.Size = new System.Drawing.Size(90, 27);
      this.btnModifier.TabIndex = 1;
      this.btnModifier.Text = "Modify";
      this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
      //
      // btnSupprim
      //
      this.btnSupprim.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnSupprim.Appearance.BackColor = System.Drawing.Color.FromArgb(229, 57, 53);
      this.btnSupprim.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnSupprim.Appearance.Options.UseBackColor = true;
      this.btnSupprim.Appearance.Options.UseForeColor = true;
      this.btnSupprim.Location = new System.Drawing.Point(471, 8);
      this.btnSupprim.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnSupprim.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnSupprim.Name = "btnSupprim";
      this.btnSupprim.Size = new System.Drawing.Size(90, 27);
      this.btnSupprim.TabIndex = 2;
      this.btnSupprim.Text = "Delete";
      this.btnSupprim.Click += new System.EventHandler(this.btnSupprim_Click);
      //
      // btnQuit
      //
      this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnQuit.Appearance.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.btnQuit.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnQuit.Appearance.Options.UseBackColor = true;
      this.btnQuit.Appearance.Options.UseForeColor = true;
      this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnQuit.Location = new System.Drawing.Point(549, 8);
      this.btnQuit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnQuit.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnQuit.Name = "btnQuit";
      this.btnQuit.Size = new System.Drawing.Size(90, 27);
      this.btnQuit.TabIndex = 3;
      this.btnQuit.Text = "Close";
      //
      // gridPanel
      //
      this.gridPanel.Controls.Add(this.gridTerminaux);
      this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridPanel.Location = new System.Drawing.Point(10, 50);
      this.gridPanel.Name = "gridPanel";
      this.gridPanel.Padding = new System.Windows.Forms.Padding(0);
      this.gridPanel.Size = new System.Drawing.Size(627, 517);
      this.gridPanel.TabIndex = 1;
      //
      // gridTerminaux
      //
      this.gridTerminaux.AllowUserToAddRows = false;
      this.gridTerminaux.AllowUserToDeleteRows = false;
      this.gridTerminaux.AllowUserToResizeColumns = false;
      this.gridTerminaux.AllowUserToResizeRows = false;
      this.gridTerminaux.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridTerminaux.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
      this.gridTerminaux.BackgroundColor = System.Drawing.Color.White;
      this.gridTerminaux.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.gridTerminaux.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
      this.gridTerminaux.ColumnHeadersHeight = 28;
      this.gridTerminaux.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(210, 228, 247);
      dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(34, 34, 34);
      this.gridTerminaux.DefaultCellStyle = dataGridViewCellStyle2;
      dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
      this.gridTerminaux.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
      this.gridTerminaux.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridTerminaux.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
      this.gridTerminaux.EnableHeadersVisualStyles = false;
      this.gridTerminaux.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.gridTerminaux.GridColor = System.Drawing.Color.FromArgb(224, 224, 224);
      this.gridTerminaux.Location = new System.Drawing.Point(0, 0);
      this.gridTerminaux.MultiSelect = false;
      this.gridTerminaux.Name = "gridTerminaux";
      this.gridTerminaux.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
      this.gridTerminaux.RowHeadersVisible = false;
      this.gridTerminaux.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.gridTerminaux.RowTemplate.Height = 24;
      this.gridTerminaux.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.gridTerminaux.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridTerminaux.Size = new System.Drawing.Size(627, 517);
      this.gridTerminaux.TabIndex = 0;
      this.gridTerminaux.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTerminaux_CellDoubleClick);
      //
      // Terminaux
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.CancelButton = this.btnQuit;
      this.ClientSize = new System.Drawing.Size(647, 615);
      this.Controls.Add(this.gridPanel);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(672, 807);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(624, 250);
      this.Name = "Terminaux";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Terminals";
      this.Load += new System.EventHandler(this.Terminaux_Load);
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.gridPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridTerminaux)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.Panel panelButtons;
    private DevExpress.XtraEditors.SimpleButton btnAjout;
    private DevExpress.XtraEditors.SimpleButton btnModifier;
    private DevExpress.XtraEditors.SimpleButton btnSupprim;
    private DevExpress.XtraEditors.SimpleButton btnQuit;
    private System.Windows.Forms.Panel gridPanel;
    private System.Windows.Forms.DataGridView gridTerminaux;
  }
}
