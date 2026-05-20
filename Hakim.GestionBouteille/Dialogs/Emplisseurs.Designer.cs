namespace Hakim.GestionBouteille.Dialogs
{
  partial class Emplisseurs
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
            this.pnlFormHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnAjout = new DevExpress.XtraEditors.SimpleButton();
            this.btnModifier = new DevExpress.XtraEditors.SimpleButton();
            this.btnSupprim = new DevExpress.XtraEditors.SimpleButton();
            this.btnQuit = new DevExpress.XtraEditors.SimpleButton();
            this.gridPanel = new System.Windows.Forms.Panel();
            this.gridEmplisseurs = new System.Windows.Forms.DataGridView();
            this.pnlFormHeader.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.gridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmplisseurs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFormHeader
            // 
            this.pnlFormHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(58)))), ((int)(((byte)(110)))));
            this.pnlFormHeader.Controls.Add(this.lblFormTitle);
            this.pnlFormHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormHeader.Location = new System.Drawing.Point(10, 10);
            this.pnlFormHeader.Name = "pnlFormHeader";
            this.pnlFormHeader.Size = new System.Drawing.Size(629, 40);
            this.pnlFormHeader.TabIndex = 3;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(12, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(55, 21);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Fillers";
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.panelButtons.Controls.Add(this.btnAjout);
            this.panelButtons.Controls.Add(this.btnModifier);
            this.panelButtons.Controls.Add(this.btnSupprim);
            this.panelButtons.Controls.Add(this.btnQuit);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(10, 563);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(629, 44);
            this.panelButtons.TabIndex = 2;
            // 
            // btnAjout
            // 
            this.btnAjout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAjout.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnAjout.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnAjout.Appearance.Options.UseBackColor = true;
            this.btnAjout.Appearance.Options.UseForeColor = true;
            this.btnAjout.Location = new System.Drawing.Point(257, 8);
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
            this.btnModifier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModifier.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnModifier.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Appearance.Options.UseBackColor = true;
            this.btnModifier.Appearance.Options.UseForeColor = true;
            this.btnModifier.Location = new System.Drawing.Point(355, 8);
            this.btnModifier.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnModifier.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(90, 27);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modify";
            this.btnModifier.Click += new System.EventHandler(this.btnModif_Click);
            // 
            // btnSupprim
            // 
            this.btnSupprim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprim.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(57)))), ((int)(((byte)(53)))));
            this.btnSupprim.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSupprim.Appearance.Options.UseBackColor = true;
            this.btnSupprim.Appearance.Options.UseForeColor = true;
            this.btnSupprim.Location = new System.Drawing.Point(453, 8);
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
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuit.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.btnQuit.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnQuit.Appearance.Options.UseBackColor = true;
            this.btnQuit.Appearance.Options.UseForeColor = true;
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(531, 8);
            this.btnQuit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnQuit.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(90, 27);
            this.btnQuit.TabIndex = 3;
            this.btnQuit.Text = "Close";
            // 
            // gridPanel
            // 
            this.gridPanel.Controls.Add(this.gridEmplisseurs);
            this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPanel.Location = new System.Drawing.Point(10, 50);
            this.gridPanel.Name = "gridPanel";
            this.gridPanel.Size = new System.Drawing.Size(629, 513);
            this.gridPanel.TabIndex = 1;
            // 
            // gridEmplisseurs
            // 
            this.gridEmplisseurs.AllowUserToAddRows = false;
            this.gridEmplisseurs.AllowUserToDeleteRows = false;
            this.gridEmplisseurs.AllowUserToResizeColumns = false;
            this.gridEmplisseurs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.gridEmplisseurs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridEmplisseurs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEmplisseurs.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEmplisseurs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridEmplisseurs.ColumnHeadersHeight = 28;
            this.gridEmplisseurs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEmplisseurs.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridEmplisseurs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEmplisseurs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gridEmplisseurs.EnableHeadersVisualStyles = false;
            this.gridEmplisseurs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridEmplisseurs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gridEmplisseurs.Location = new System.Drawing.Point(0, 0);
            this.gridEmplisseurs.MultiSelect = false;
            this.gridEmplisseurs.Name = "gridEmplisseurs";
            this.gridEmplisseurs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.gridEmplisseurs.RowHeadersVisible = false;
            this.gridEmplisseurs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEmplisseurs.RowTemplate.Height = 24;
            this.gridEmplisseurs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.gridEmplisseurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEmplisseurs.Size = new System.Drawing.Size(629, 513);
            this.gridEmplisseurs.TabIndex = 0;
            this.gridEmplisseurs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridEmplisseurs_CellDoubleClick);
            // 
            // Emplisseurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(649, 617);
            this.Controls.Add(this.gridPanel);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.pnlFormHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(672, 807);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(624, 250);
            this.Name = "Emplisseurs";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fillers";
            this.Load += new System.EventHandler(this.FrmEmplisseurs_Load);
            this.pnlFormHeader.ResumeLayout(false);
            this.pnlFormHeader.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.gridPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmplisseurs)).EndInit();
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
    private System.Windows.Forms.DataGridView gridEmplisseurs;
  }
}
