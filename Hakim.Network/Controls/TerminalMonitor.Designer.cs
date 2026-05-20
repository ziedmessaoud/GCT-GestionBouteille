namespace Hakim.Network.Controls
{
  partial class TerminalMonitor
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TerminalMonitor));
      this.TerminalStatesSmall = new System.Windows.Forms.ImageList(this.components);
      this.toolStripTerminalsBoard = new System.Windows.Forms.ToolStrip();
      this.DisplayButton = new System.Windows.Forms.ToolStripDropDownButton();
      this.ViewAsIcon = new System.Windows.Forms.ToolStripMenuItem();
      this.ViewAsList = new System.Windows.Forms.ToolStripMenuItem();
      this.ViewAsDetails = new System.Windows.Forms.ToolStripMenuItem();
      this.TerminalsListView = new System.Windows.Forms.ListView();
      this.TerminalStatesLarge = new System.Windows.Forms.ImageList(this.components);
      this.RefreshButton = new System.Windows.Forms.ToolStripButton();
      this.toolStripTerminalsBoard.SuspendLayout();
      this.SuspendLayout();
      // 
      // TerminalStatesSmall
      // 
      this.TerminalStatesSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("TerminalStatesSmall.ImageStream")));
      this.TerminalStatesSmall.TransparentColor = System.Drawing.Color.Transparent;
      this.TerminalStatesSmall.Images.SetKeyName(0, "");
      this.TerminalStatesSmall.Images.SetKeyName(1, "");
      this.TerminalStatesSmall.Images.SetKeyName(2, "");
      // 
      // toolStripTerminalsBoard
      // 
      this.toolStripTerminalsBoard.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DisplayButton,
            this.RefreshButton});
      this.toolStripTerminalsBoard.Location = new System.Drawing.Point(0, 0);
      this.toolStripTerminalsBoard.Name = "toolStripTerminalsBoard";
      this.toolStripTerminalsBoard.Size = new System.Drawing.Size(514, 25);
      this.toolStripTerminalsBoard.TabIndex = 0;
      this.toolStripTerminalsBoard.Text = "ToolBar";
      // 
      // DisplayButton
      // 
      this.DisplayButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.DisplayButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ViewAsIcon,
            this.ViewAsList,
            this.ViewAsDetails});
      this.DisplayButton.Image = ((System.Drawing.Image)(resources.GetObject("DisplayButton.Image")));
      this.DisplayButton.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.DisplayButton.Name = "DisplayButton";
      this.DisplayButton.Size = new System.Drawing.Size(29, 22);
      this.DisplayButton.ToolTipText = "View";
      // 
      // ViewAsIcon
      // 
      this.ViewAsIcon.Name = "ViewAsIcon";
      this.ViewAsIcon.Size = new System.Drawing.Size(152, 22);
      this.ViewAsIcon.Text = "Icônes";
      this.ViewAsIcon.Click += new System.EventHandler(this.ViewAsIcon_Click);
      // 
      // ViewAsList
      // 
      this.ViewAsList.Name = "ViewAsList";
      this.ViewAsList.Size = new System.Drawing.Size(152, 22);
      this.ViewAsList.Text = "Liste";
      this.ViewAsList.Click += new System.EventHandler(this.ViewAsList_Click);
      // 
      // ViewAsDetails
      // 
      this.ViewAsDetails.Name = "ViewAsDetails";
      this.ViewAsDetails.Size = new System.Drawing.Size(152, 22);
      this.ViewAsDetails.Text = "Détails";
      this.ViewAsDetails.Click += new System.EventHandler(this.ViewAsDetails_Click);
      // 
      // TerminalsListView
      // 
      this.TerminalsListView.AllowColumnReorder = true;
      this.TerminalsListView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.TerminalsListView.FullRowSelect = true;
      this.TerminalsListView.GridLines = true;
      this.TerminalsListView.LargeImageList = this.TerminalStatesLarge;
      this.TerminalsListView.Location = new System.Drawing.Point(0, 25);
      this.TerminalsListView.Name = "TerminalsListView";
      this.TerminalsListView.Scrollable = false;
      this.TerminalsListView.Size = new System.Drawing.Size(514, 185);
      this.TerminalsListView.SmallImageList = this.TerminalStatesSmall;
      this.TerminalsListView.TabIndex = 1;
      this.TerminalsListView.UseCompatibleStateImageBehavior = false;
      this.TerminalsListView.View = System.Windows.Forms.View.List;
      // 
      // TerminalStatesLarge
      // 
      this.TerminalStatesLarge.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("TerminalStatesLarge.ImageStream")));
      this.TerminalStatesLarge.TransparentColor = System.Drawing.Color.Transparent;
      this.TerminalStatesLarge.Images.SetKeyName(0, "Disconnected.bmp");
      this.TerminalStatesLarge.Images.SetKeyName(1, "Connecting.bmp");
      this.TerminalStatesLarge.Images.SetKeyName(2, "Connected.bmp");
      // 
      // RefreshButton
      // 
      this.RefreshButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.RefreshButton.Image = ((System.Drawing.Image)(resources.GetObject("RefreshButton.Image")));
      this.RefreshButton.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.RefreshButton.Name = "RefreshButton";
      this.RefreshButton.Size = new System.Drawing.Size(23, 22);
      this.RefreshButton.ToolTipText = "Refresh";
      this.RefreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
      // 
      // TerminalMonitor
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.TerminalsListView);
      this.Controls.Add(this.toolStripTerminalsBoard);
      this.Name = "TerminalMonitor";
      this.Size = new System.Drawing.Size(514, 210);
      this.Load += new System.EventHandler(this.TerminalMonitor_Load);
      this.toolStripTerminalsBoard.ResumeLayout(false);
      this.toolStripTerminalsBoard.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ImageList TerminalStatesSmall;
    private System.Windows.Forms.ToolStrip toolStripTerminalsBoard;
    private System.Windows.Forms.ToolStripDropDownButton DisplayButton;
    private System.Windows.Forms.ToolStripMenuItem ViewAsIcon;
    private System.Windows.Forms.ToolStripMenuItem ViewAsList;
    private System.Windows.Forms.ToolStripMenuItem ViewAsDetails;
    private System.Windows.Forms.ListView TerminalsListView;
    private System.Windows.Forms.ImageList TerminalStatesLarge;
    private System.Windows.Forms.ToolStripButton RefreshButton;
  }
}
