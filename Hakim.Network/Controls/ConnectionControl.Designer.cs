namespace Hakim.Network.Controls
{
  partial class ConnectionControl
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConnectionControl));
      this.statusBar = new System.Windows.Forms.StatusStrip();
      this.ConnectionStatus = new System.Windows.Forms.ToolStripStatusLabel();
      this.ConnectionStatesSmall = new System.Windows.Forms.ImageList(this.components);
      this.statusBar.SuspendLayout();
      this.SuspendLayout();
      // 
      // statusBar
      // 
      this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ConnectionStatus});
      this.statusBar.Location = new System.Drawing.Point(0, 2);
      this.statusBar.Name = "statusBar";
      this.statusBar.Size = new System.Drawing.Size(911, 22);
      this.statusBar.TabIndex = 0;
      this.statusBar.Text = "statusStrip1";
      // 
      // ConnectionStatus
      // 
      this.ConnectionStatus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
      this.ConnectionStatus.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
      this.ConnectionStatus.ImageTransparentColor = System.Drawing.Color.Silver;
      this.ConnectionStatus.Name = "ConnectionStatus";
      this.ConnectionStatus.Size = new System.Drawing.Size(865, 17);
      this.ConnectionStatus.Spring = true;
      this.ConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // ConnectionStatesSmall
      // 
      this.ConnectionStatesSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ConnectionStatesSmall.ImageStream")));
      this.ConnectionStatesSmall.TransparentColor = System.Drawing.Color.Transparent;
      this.ConnectionStatesSmall.Images.SetKeyName(0, "");
      this.ConnectionStatesSmall.Images.SetKeyName(1, "");
      this.ConnectionStatesSmall.Images.SetKeyName(2, "");
      // 
      // ConnectionStatusBar
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.statusBar);
      this.Name = "ConnectionStatusBar";
      this.Size = new System.Drawing.Size(911, 24);
      this.statusBar.ResumeLayout(false);
      this.statusBar.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.StatusStrip statusBar;
    private System.Windows.Forms.ToolStripStatusLabel ConnectionStatus;
    private System.Windows.Forms.ImageList ConnectionStatesSmall;
  }
}
