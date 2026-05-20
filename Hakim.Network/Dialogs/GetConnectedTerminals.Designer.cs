namespace Hakim.Network.Dialogs
{
  partial class GetConnectedTerminals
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
      this.pnlFormHeader             = new System.Windows.Forms.Panel();
      this.lblFormTitle              = new System.Windows.Forms.Label();
      this.terminalListPanel         = new System.Windows.Forms.Panel();
      this.panelButtons              = new System.Windows.Forms.Panel();
      this.cmdGetConnectedTerminals  = new System.Windows.Forms.Button();
      this.cmdClose                  = new System.Windows.Forms.Button();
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
      this.pnlFormHeader.Size = new System.Drawing.Size(261, 48);
      this.pnlFormHeader.TabIndex = 2;
      //
      // lblFormTitle
      //
      this.lblFormTitle.AutoSize = true;
      this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblFormTitle.ForeColor = System.Drawing.Color.White;
      this.lblFormTitle.Location = new System.Drawing.Point(12, 12);
      this.lblFormTitle.Name = "lblFormTitle";
      this.lblFormTitle.TabIndex = 0;
      this.lblFormTitle.Text = "Connected Terminals";
      //
      // terminalListPanel
      //
      this.terminalListPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.terminalListPanel.Location = new System.Drawing.Point(0, 48);
      this.terminalListPanel.Name = "terminalListPanel";
      this.terminalListPanel.Size = new System.Drawing.Size(261, 339);
      this.terminalListPanel.TabIndex = 10;
      //
      // panelButtons
      //
      this.panelButtons.BackColor = System.Drawing.Color.FromArgb(237, 238, 242);
      this.panelButtons.Controls.Add(this.cmdGetConnectedTerminals);
      this.panelButtons.Controls.Add(this.cmdClose);
      this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.panelButtons.Name = "panelButtons";
      this.panelButtons.Size = new System.Drawing.Size(261, 44);
      this.panelButtons.TabIndex = 8;
      //
      // cmdGetConnectedTerminals
      //
      this.cmdGetConnectedTerminals.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdGetConnectedTerminals.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.cmdGetConnectedTerminals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cmdGetConnectedTerminals.FlatAppearance.BorderSize = 0;
      this.cmdGetConnectedTerminals.ForeColor = System.Drawing.Color.White;
      this.cmdGetConnectedTerminals.Location = new System.Drawing.Point(5, 8);
      this.cmdGetConnectedTerminals.Name = "cmdGetConnectedTerminals";
      this.cmdGetConnectedTerminals.Size = new System.Drawing.Size(122, 27);
      this.cmdGetConnectedTerminals.TabIndex = 6;
      this.cmdGetConnectedTerminals.Text = "Get terminals";
      this.cmdGetConnectedTerminals.UseVisualStyleBackColor = false;
      this.cmdGetConnectedTerminals.Click += new System.EventHandler(this.cmdGetConnectedTerminals_Click);
      //
      // cmdClose
      //
      this.cmdClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdClose.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
      this.cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.cmdClose.FlatAppearance.BorderSize = 0;
      this.cmdClose.ForeColor = System.Drawing.Color.White;
      this.cmdClose.Location = new System.Drawing.Point(133, 8);
      this.cmdClose.Name = "cmdClose";
      this.cmdClose.Size = new System.Drawing.Size(122, 27);
      this.cmdClose.TabIndex = 7;
      this.cmdClose.Text = "Close";
      this.cmdClose.UseVisualStyleBackColor = false;
      this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
      //
      // GetConnectedTerminals
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.ClientSize = new System.Drawing.Size(261, 451);
      this.Controls.Add(this.terminalListPanel);
      this.Controls.Add(this.panelButtons);
      this.Controls.Add(this.pnlFormHeader);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "GetConnectedTerminals";
      this.Text = "Get connected terminals";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GetConnectedTerminals_FormClosing);
      this.Load += new System.EventHandler(this.GetConnectedTerminals_Load);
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
    private System.Windows.Forms.Button cmdGetConnectedTerminals;
    private System.Windows.Forms.Button cmdClose;
  }
}
