namespace Hakim.Network.Dialogs
{
  partial class TerminalDateTime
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
      this.pnlFormHeader    = new System.Windows.Forms.Panel();
      this.lblFormTitle     = new System.Windows.Forms.Label();
      this.terminalListPanel = new System.Windows.Forms.Panel();
      this.panelButtons     = new System.Windows.Forms.Panel();
      this.cmdGetDateTime   = new System.Windows.Forms.Button();
      this.cmdSetDateTime   = new System.Windows.Forms.Button();
      this.cmdClose         = new System.Windows.Forms.Button();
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
      this.pnlFormHeader.Size = new System.Drawing.Size(394, 48);
      this.pnlFormHeader.TabIndex = 3;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(12, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Terminal Date & Time";
      //
      // terminalListPanel
      //
      this.terminalListPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.terminalListPanel.Location = new System.Drawing.Point(0, 48);
      this.terminalListPanel.Name = "terminalListPanel";
      this.terminalListPanel.Size = new System.Drawing.Size(394, 282);
      this.terminalListPanel.TabIndex = 11;
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.cmdGetDateTime);
      this.panelButtons.Controls.Add(this.cmdSetDateTime);
      this.panelButtons.Controls.Add(this.cmdClose);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(394, 44);
      this.panelButtons.TabIndex = 12;
      //
      // cmdGetDateTime
      //
      this.cmdGetDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdGetDateTime.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.cmdGetDateTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cmdGetDateTime.FlatAppearance.BorderSize = 0;
      this.cmdGetDateTime.ForeColor = System.Drawing.Color.White;
      this.cmdGetDateTime.Location = new System.Drawing.Point(8, 8);
      this.cmdGetDateTime.Name = "cmdGetDateTime";
      this.cmdGetDateTime.Size = new System.Drawing.Size(120, 27);
      this.cmdGetDateTime.TabIndex = 6;
      this.cmdGetDateTime.Text = "Get Current Date";
      this.cmdGetDateTime.UseVisualStyleBackColor = false;
      this.cmdGetDateTime.Click += new System.EventHandler(this.cmdGetDateTime_Click);
      //
      // cmdSetDateTime
      //
      this.cmdSetDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdSetDateTime.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.cmdSetDateTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cmdSetDateTime.FlatAppearance.BorderSize = 0;
      this.cmdSetDateTime.ForeColor = System.Drawing.Color.White;
      this.cmdSetDateTime.Location = new System.Drawing.Point(136, 8);
      this.cmdSetDateTime.Name = "cmdSetDateTime";
      this.cmdSetDateTime.Size = new System.Drawing.Size(120, 27);
      this.cmdSetDateTime.TabIndex = 7;
      this.cmdSetDateTime.Text = "Set Current Date";
      this.cmdSetDateTime.UseVisualStyleBackColor = false;
      this.cmdSetDateTime.Click += new System.EventHandler(this.cmdSetDateTime_Click);
      //
      // cmdClose
      //
      this.cmdClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdClose.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cmdClose.FlatAppearance.BorderSize = 0;
      this.cmdClose.ForeColor = System.Drawing.Color.White;
      this.cmdClose.Location = new System.Drawing.Point(264, 8);
      this.cmdClose.Name = "cmdClose";
      this.cmdClose.Size = new System.Drawing.Size(120, 27);
      this.cmdClose.TabIndex = 10;
      this.cmdClose.Text = "Close";
      this.cmdClose.UseVisualStyleBackColor = false;
      this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
      //
      // TerminalDateTime
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.ClientSize = new System.Drawing.Size(394, 393);
      this.Controls.Add(this.terminalListPanel);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "TerminalDateTime";
      this.Text = "Terminal date time";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TerminalDateTime_FormClosing);
      this.Load += new System.EventHandler(this.TerminalDateTime_Load);
      this.pnlFormHeader.ResumeLayout(false);
      this.pnlFormHeader.PerformLayout();
      this.panelButtons.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFormHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.Panel terminalListPanel;
    private System.Windows.Forms.Panel panelButtons;
    private System.Windows.Forms.Button cmdGetDateTime;
    private System.Windows.Forms.Button cmdSetDateTime;
    private System.Windows.Forms.Button cmdClose;
  }
}
