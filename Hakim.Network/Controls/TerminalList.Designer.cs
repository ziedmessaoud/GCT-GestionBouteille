namespace Hakim.Network.Controls
{
  partial class TerminalList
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TerminalList));
      this.TerminalIconSmall = new System.Windows.Forms.ImageList(this.components);
      this.TerminalsListView = new System.Windows.Forms.ListView();
      this.TerminalIconLarge = new System.Windows.Forms.ImageList(this.components);
      this.DisplayButton = new System.Windows.Forms.ToolStripDropDownButton();
      this.ViewAsIcon = new System.Windows.Forms.ToolStripMenuItem();
      this.ViewAsList = new System.Windows.Forms.ToolStripMenuItem();
      this.ViewAsDetails = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTerminalsBoard = new System.Windows.Forms.ToolStrip();
      this.toolStripTerminalsBoard.SuspendLayout();
      this.SuspendLayout();
      // 
      // TerminalIconSmall
      // 
      this.TerminalIconSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("TerminalIconSmall.ImageStream")));
      this.TerminalIconSmall.TransparentColor = System.Drawing.Color.Transparent;
      this.TerminalIconSmall.Images.SetKeyName(0, "Terminal16.bmp");
      // 
      // TerminalsListView
      // 
      this.TerminalsListView.AllowColumnReorder = true;
      this.TerminalsListView.Dock = System.Windows.Forms.DockStyle.Fill;
      this.TerminalsListView.FullRowSelect = true;
      this.TerminalsListView.GridLines = true;
      this.TerminalsListView.LargeImageList = this.TerminalIconLarge;
      this.TerminalsListView.Location = new System.Drawing.Point(0, 25);
      this.TerminalsListView.Name = "TerminalsListView";
      this.TerminalsListView.Scrollable = false;
      this.TerminalsListView.Size = new System.Drawing.Size(514, 185);
      this.TerminalsListView.SmallImageList = this.TerminalIconSmall;
      this.TerminalsListView.TabIndex = 1;
      this.TerminalsListView.UseCompatibleStateImageBehavior = false;
      this.TerminalsListView.View = System.Windows.Forms.View.List;
      // 
      // TerminalIconLarge
      // 
      this.TerminalIconLarge.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("TerminalIconLarge.ImageStream")));
      this.TerminalIconLarge.TransparentColor = System.Drawing.Color.Transparent;
      this.TerminalIconLarge.Images.SetKeyName(0, "Terminal32.bmp");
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
      this.ViewAsIcon.Size = new System.Drawing.Size(106, 22);
      this.ViewAsIcon.Text = "Icônes";
      this.ViewAsIcon.Click += new System.EventHandler(this.ViewAsIcon_Click);
      // 
      // ViewAsList
      // 
      this.ViewAsList.Name = "ViewAsList";
      this.ViewAsList.Size = new System.Drawing.Size(106, 22);
      this.ViewAsList.Text = "Liste";
      this.ViewAsList.Click += new System.EventHandler(this.ViewAsList_Click);
      // 
      // ViewAsDetails
      // 
      this.ViewAsDetails.Name = "ViewAsDetails";
      this.ViewAsDetails.Size = new System.Drawing.Size(106, 22);
      this.ViewAsDetails.Text = "Détails";
      this.ViewAsDetails.Click += new System.EventHandler(this.ViewAsDetails_Click);
      // 
      // toolStripTerminalsBoard
      // 
      this.toolStripTerminalsBoard.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DisplayButton});
      this.toolStripTerminalsBoard.Location = new System.Drawing.Point(0, 0);
      this.toolStripTerminalsBoard.Name = "toolStripTerminalsBoard";
      this.toolStripTerminalsBoard.Size = new System.Drawing.Size(514, 25);
      this.toolStripTerminalsBoard.TabIndex = 0;
      this.toolStripTerminalsBoard.Text = "ToolBar";
      // 
      // TerminalList
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.TerminalsListView);
      this.Controls.Add(this.toolStripTerminalsBoard);
      this.Name = "TerminalList";
      this.Size = new System.Drawing.Size(514, 210);
      this.Load += new System.EventHandler(this.TerminalList_Load);
      this.toolStripTerminalsBoard.ResumeLayout(false);
      this.toolStripTerminalsBoard.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ImageList TerminalIconSmall;
    private System.Windows.Forms.ListView TerminalsListView;
    private System.Windows.Forms.ToolStripDropDownButton DisplayButton;
    private System.Windows.Forms.ToolStripMenuItem ViewAsIcon;
    private System.Windows.Forms.ToolStripMenuItem ViewAsList;
    private System.Windows.Forms.ToolStripMenuItem ViewAsDetails;
    private System.Windows.Forms.ToolStrip toolStripTerminalsBoard;
    private System.Windows.Forms.ImageList TerminalIconLarge;
  }
}
