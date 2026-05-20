namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class BottlesHistoryToday
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
      this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
      this.cmdSearch = new System.Windows.Forms.Button();
      this.cmdPrint = new System.Windows.Forms.Button();
      this.cmdClose = new System.Windows.Forms.Button();
      this.gridPanel = new System.Windows.Forms.Panel();
      this.gridResultat = new System.Windows.Forms.DataGridView();
      this.grpUid = new System.Windows.Forms.GroupBox();
      this.comboSites = new System.Windows.Forms.ComboBox();
      this.cbSite = new System.Windows.Forms.CheckBox();
      this.cbOperation = new System.Windows.Forms.CheckBox();
      this.comboOperations = new System.Windows.Forms.ComboBox();
      this.flowLayoutPanelButtons.SuspendLayout();
      this.gridPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).BeginInit();
      this.grpUid.SuspendLayout();
      this.SuspendLayout();
      // 
      // flowLayoutPanelButtons
      // 
      this.flowLayoutPanelButtons.Controls.Add(this.cmdSearch);
      this.flowLayoutPanelButtons.Controls.Add(this.cmdPrint);
      this.flowLayoutPanelButtons.Controls.Add(this.cmdClose);
      this.flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.flowLayoutPanelButtons.Location = new System.Drawing.Point(10, 469);
      this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
      this.flowLayoutPanelButtons.Padding = new System.Windows.Forms.Padding(63, 0, 0, 0);
      this.flowLayoutPanelButtons.Size = new System.Drawing.Size(598, 33);
      this.flowLayoutPanelButtons.TabIndex = 3;
      // 
      // cmdSearch
      // 
      this.cmdSearch.Location = new System.Drawing.Point(66, 3);
      this.cmdSearch.Name = "cmdSearch";
      this.cmdSearch.Size = new System.Drawing.Size(150, 23);
      this.cmdSearch.TabIndex = 0;
      this.cmdSearch.Text = "Search";
      this.cmdSearch.UseVisualStyleBackColor = true;
      this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
      // 
      // cmdPrint
      // 
      this.cmdPrint.Enabled = false;
      this.cmdPrint.Location = new System.Drawing.Point(222, 3);
      this.cmdPrint.Name = "cmdPrint";
      this.cmdPrint.Size = new System.Drawing.Size(150, 23);
      this.cmdPrint.TabIndex = 1;
      this.cmdPrint.Text = "Print";
      this.cmdPrint.UseVisualStyleBackColor = true;
      this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
      // 
      // cmdClose
      // 
      this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cmdClose.Location = new System.Drawing.Point(378, 3);
      this.cmdClose.Name = "cmdClose";
      this.cmdClose.Size = new System.Drawing.Size(150, 23);
      this.cmdClose.TabIndex = 2;
      this.cmdClose.Text = "Close";
      this.cmdClose.UseVisualStyleBackColor = true;
      // 
      // gridPanel
      // 
      this.gridPanel.Controls.Add(this.gridResultat);
      this.gridPanel.Location = new System.Drawing.Point(10, 81);
      this.gridPanel.Name = "gridPanel";
      this.gridPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
      this.gridPanel.Size = new System.Drawing.Size(599, 384);
      this.gridPanel.TabIndex = 17;
      // 
      // gridResultat
      // 
      this.gridResultat.AllowUserToAddRows = false;
      this.gridResultat.AllowUserToDeleteRows = false;
      this.gridResultat.AllowUserToResizeColumns = false;
      this.gridResultat.AllowUserToResizeRows = false;
      this.gridResultat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridResultat.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
      dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
      dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
      dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
      dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
      dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.gridResultat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
      this.gridResultat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      this.gridResultat.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridResultat.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
      this.gridResultat.Location = new System.Drawing.Point(0, 10);
      this.gridResultat.MultiSelect = false;
      this.gridResultat.Name = "gridResultat";
      this.gridResultat.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
      this.gridResultat.RowHeadersVisible = false;
      this.gridResultat.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.gridResultat.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.gridResultat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridResultat.Size = new System.Drawing.Size(599, 374);
      this.gridResultat.TabIndex = 1;
      // 
      // grpUid
      // 
      this.grpUid.Controls.Add(this.comboSites);
      this.grpUid.Controls.Add(this.cbSite);
      this.grpUid.Controls.Add(this.cbOperation);
      this.grpUid.Controls.Add(this.comboOperations);
      this.grpUid.Dock = System.Windows.Forms.DockStyle.Top;
      this.grpUid.Location = new System.Drawing.Point(10, 10);
      this.grpUid.Name = "grpUid";
      this.grpUid.Size = new System.Drawing.Size(598, 69);
      this.grpUid.TabIndex = 18;
      this.grpUid.TabStop = false;
      // 
      // comboSites
      // 
      this.comboSites.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.comboSites.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboSites.FormattingEnabled = true;
      this.comboSites.Location = new System.Drawing.Point(70, 27);
      this.comboSites.MaxDropDownItems = 13;
      this.comboSites.Name = "comboSites";
      this.comboSites.Size = new System.Drawing.Size(209, 21);
      this.comboSites.TabIndex = 41;
      // 
      // cbSite
      // 
      this.cbSite.AutoSize = true;
      this.cbSite.Checked = true;
      this.cbSite.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbSite.Location = new System.Drawing.Point(9, 30);
      this.cbSite.Name = "cbSite";
      this.cbSite.Size = new System.Drawing.Size(47, 17);
      this.cbSite.TabIndex = 38;
      this.cbSite.Text = " Site";
      this.cbSite.UseVisualStyleBackColor = true;
      this.cbSite.CheckedChanged += new System.EventHandler(this.cbSite_CheckedChanged);
      // 
      // cbOperation
      // 
      this.cbOperation.AutoSize = true;
      this.cbOperation.Checked = true;
      this.cbOperation.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbOperation.Location = new System.Drawing.Point(295, 30);
      this.cbOperation.Name = "cbOperation";
      this.cbOperation.Size = new System.Drawing.Size(75, 17);
      this.cbOperation.TabIndex = 37;
      this.cbOperation.Text = " Operation";
      this.cbOperation.UseVisualStyleBackColor = true;
      this.cbOperation.CheckedChanged += new System.EventHandler(this.cbOperation_CheckedChanged);
      // 
      // comboOperations
      // 
      this.comboOperations.Anchor = System.Windows.Forms.AnchorStyles.None;
      this.comboOperations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboOperations.FormattingEnabled = true;
      this.comboOperations.Location = new System.Drawing.Point(384, 27);
      this.comboOperations.MaxDropDownItems = 13;
      this.comboOperations.Name = "comboOperations";
      this.comboOperations.Size = new System.Drawing.Size(205, 21);
      this.comboOperations.TabIndex = 38;
      // 
      // BottlesHistoryToday
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.cmdClose;
      this.ClientSize = new System.Drawing.Size(618, 512);
      this.Controls.Add(this.grpUid);
      this.Controls.Add(this.gridPanel);
      this.Controls.Add(this.flowLayoutPanelButtons);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.Location = new System.Drawing.Point(10, 10);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "BottlesHistoryToday";
      this.Padding = new System.Windows.Forms.Padding(10);
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Bottles history today";
      this.Load += new System.EventHandler(this.BottlesHistoryToday_Load);
      this.flowLayoutPanelButtons.ResumeLayout(false);
      this.gridPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).EndInit();
      this.grpUid.ResumeLayout(false);
      this.grpUid.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
    private System.Windows.Forms.Button cmdSearch;
    private System.Windows.Forms.Button cmdPrint;
    private System.Windows.Forms.Button cmdClose;
    private System.Windows.Forms.Panel gridPanel;
    private System.Windows.Forms.DataGridView gridResultat;
    private System.Windows.Forms.GroupBox grpUid;
    private System.Windows.Forms.ComboBox comboOperations;
    private System.Windows.Forms.CheckBox cbOperation;
    private System.Windows.Forms.ComboBox comboSites;
    private System.Windows.Forms.CheckBox cbSite;

  }
}