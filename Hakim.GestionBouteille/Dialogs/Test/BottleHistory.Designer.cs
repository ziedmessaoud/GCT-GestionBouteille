namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class BottleHistory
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
      System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
      this.txtUid = new System.Windows.Forms.MaskedTextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.grpUid = new System.Windows.Forms.GroupBox();
      this.comboOperations = new System.Windows.Forms.ComboBox();
      this.cbOperation = new System.Windows.Forms.CheckBox();
      this.flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
      this.cmdSearch = new System.Windows.Forms.Button();
      this.cmdPrint = new System.Windows.Forms.Button();
      this.cmdClose = new System.Windows.Forms.Button();
      this.gridPanel = new System.Windows.Forms.Panel();
      this.gridResultat = new System.Windows.Forms.DataGridView();
      this.grpUid.SuspendLayout();
      this.flowLayoutPanelButtons.SuspendLayout();
      this.gridPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).BeginInit();
      this.SuspendLayout();
      // 
      // txtUid
      // 
      this.txtUid.Enabled = false;
      this.txtUid.Location = new System.Drawing.Point(66, 27);
      this.txtUid.Name = "txtUid";
      this.txtUid.Size = new System.Drawing.Size(205, 20);
      this.txtUid.TabIndex = 7;
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label3.Location = new System.Drawing.Point(9, 30);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(42, 13);
      this.label3.TabIndex = 6;
      this.label3.Text = "UidTag";
      // 
      // grpUid
      // 
      this.grpUid.Controls.Add(this.comboOperations);
      this.grpUid.Controls.Add(this.cbOperation);
      this.grpUid.Controls.Add(this.label3);
      this.grpUid.Controls.Add(this.txtUid);
      this.grpUid.Location = new System.Drawing.Point(10, 10);
      this.grpUid.Name = "grpUid";
      this.grpUid.Size = new System.Drawing.Size(591, 69);
      this.grpUid.TabIndex = 8;
      this.grpUid.TabStop = false;
      // 
      // comboOperations
      // 
      this.comboOperations.Anchor = System.Windows.Forms.AnchorStyles.None;
      this.comboOperations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboOperations.FormattingEnabled = true;
      this.comboOperations.Location = new System.Drawing.Point(376, 27);
      this.comboOperations.MaxDropDownItems = 13;
      this.comboOperations.Name = "comboOperations";
      this.comboOperations.Size = new System.Drawing.Size(205, 21);
      this.comboOperations.TabIndex = 38;
      // 
      // cbOperation
      // 
      this.cbOperation.AutoSize = true;
      this.cbOperation.Checked = true;
      this.cbOperation.CheckState = System.Windows.Forms.CheckState.Checked;
      this.cbOperation.Location = new System.Drawing.Point(286, 30);
      this.cbOperation.Name = "cbOperation";
      this.cbOperation.Size = new System.Drawing.Size(75, 17);
      this.cbOperation.TabIndex = 37;
      this.cbOperation.Text = " Operation";
      this.cbOperation.UseVisualStyleBackColor = true;
      this.cbOperation.CheckedChanged += new System.EventHandler(this.cbOperation_CheckedChanged);
      // 
      // flowLayoutPanelButtons
      // 
      this.flowLayoutPanelButtons.Controls.Add(this.cmdSearch);
      this.flowLayoutPanelButtons.Controls.Add(this.cmdPrint);
      this.flowLayoutPanelButtons.Controls.Add(this.cmdClose);
      this.flowLayoutPanelButtons.Location = new System.Drawing.Point(11, 471);
      this.flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
      this.flowLayoutPanelButtons.Padding = new System.Windows.Forms.Padding(63, 0, 0, 0);
      this.flowLayoutPanelButtons.Size = new System.Drawing.Size(591, 33);
      this.flowLayoutPanelButtons.TabIndex = 9;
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
      this.gridPanel.Location = new System.Drawing.Point(11, 80);
      this.gridPanel.Name = "gridPanel";
      this.gridPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
      this.gridPanel.Size = new System.Drawing.Size(589, 385);
      this.gridPanel.TabIndex = 16;
      // 
      // gridResultat
      // 
      this.gridResultat.AllowUserToAddRows = false;
      this.gridResultat.AllowUserToDeleteRows = false;
      this.gridResultat.AllowUserToResizeColumns = false;
      this.gridResultat.AllowUserToResizeRows = false;
      this.gridResultat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridResultat.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
      dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
      dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
      dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
      dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
      dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
      dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
      this.gridResultat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
      this.gridResultat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
      this.gridResultat.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
      this.gridResultat.Location = new System.Drawing.Point(0, 4);
      this.gridResultat.MultiSelect = false;
      this.gridResultat.Name = "gridResultat";
      this.gridResultat.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
      this.gridResultat.RowHeadersVisible = false;
      this.gridResultat.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
      this.gridResultat.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.gridResultat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridResultat.Size = new System.Drawing.Size(590, 381);
      this.gridResultat.TabIndex = 1;
      // 
      // BottleHistory
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(611, 535);
      this.Controls.Add(this.gridPanel);
      this.Controls.Add(this.flowLayoutPanelButtons);
      this.Controls.Add(this.grpUid);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "BottleHistory";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Bottle history";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BottleHistory_FormClosing);
      this.Load += new System.EventHandler(this.TestReport_Load);
      this.grpUid.ResumeLayout(false);
      this.grpUid.PerformLayout();
      this.flowLayoutPanelButtons.ResumeLayout(false);
      this.gridPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridResultat)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.MaskedTextBox txtUid;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.GroupBox grpUid;
    private System.Windows.Forms.CheckBox cbOperation;
    private System.Windows.Forms.ComboBox comboOperations;
    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
    private System.Windows.Forms.Button cmdSearch;
    private System.Windows.Forms.Button cmdPrint;
    private System.Windows.Forms.Button cmdClose;
    private System.Windows.Forms.Panel gridPanel;
    private System.Windows.Forms.DataGridView gridResultat;
  }
}