namespace Hakim.GestionBouteille.Server
{
  partial class MainForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.lblServerIcon = new System.Windows.Forms.Label();
            this.panelTopSep = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lvwNavTerminals = new System.Windows.Forms.ListView();
            this.txtNavSearch = new System.Windows.Forms.TextBox();
            this.labelNavHeader = new System.Windows.Forms.Label();
            this.pnlNavFooter = new System.Windows.Forms.Panel();
            this.lblNavFooter = new System.Windows.Forms.Label();
            this.panelLeftSep = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.pnlViewContainer = new System.Windows.Forms.Panel();
            this.panelDetailsView = new System.Windows.Forms.Panel();
            this.gridDetails = new System.Windows.Forms.DataGridView();
            this.panelIconView = new System.Windows.Forms.Panel();
            this.flowIconView = new System.Windows.Forms.FlowLayoutPanel();
            this.panelListView = new System.Windows.Forms.Panel();
            this.lbxListView = new System.Windows.Forms.ListBox();
            this.pnlViewBar = new System.Windows.Forms.Panel();
            this.btnViewList = new DevExpress.XtraEditors.SimpleButton();
            this.btnViewIcons = new DevExpress.XtraEditors.SimpleButton();
            this.btnViewDetails = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefreshConnection = new DevExpress.XtraEditors.SimpleButton();
            this.btnRefresh = new DevExpress.XtraEditors.SimpleButton();
            this.mainStatusStrip = new System.Windows.Forms.StatusStrip();
            this.tsslServer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslConnections = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslSpacer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.pnlNavFooter.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.pnlViewContainer.SuspendLayout();
            this.panelDetailsView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).BeginInit();
            this.panelIconView.SuspendLayout();
            this.panelListView.SuspendLayout();
            this.pnlViewBar.SuspendLayout();
            this.mainStatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(42)))), ((int)(((byte)(58)))));
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Controls.Add(this.lblServerIcon);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1060, 52);
            this.panelTop.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(50, 15);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(225, 20);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Bottle Management  —  Server";
            // 
            // lblServerIcon
            // 
            this.lblServerIcon.AutoSize = true;
            this.lblServerIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServerIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(160)))));
            this.lblServerIcon.Location = new System.Drawing.Point(14, 11);
            this.lblServerIcon.Name = "lblServerIcon";
            this.lblServerIcon.Size = new System.Drawing.Size(34, 24);
            this.lblServerIcon.TabIndex = 0;
            this.lblServerIcon.Text = "";
            // 
            // panelTopSep
            // 
            this.panelTopSep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(22)))), ((int)(((byte)(33)))));
            this.panelTopSep.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopSep.Location = new System.Drawing.Point(0, 52);
            this.panelTopSep.Name = "panelTopSep";
            this.panelTopSep.Size = new System.Drawing.Size(1060, 1);
            this.panelTopSep.TabIndex = 1;
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(42)))), ((int)(((byte)(56)))));
            this.panelLeft.Controls.Add(this.lvwNavTerminals);
            this.panelLeft.Controls.Add(this.txtNavSearch);
            this.panelLeft.Controls.Add(this.labelNavHeader);
            this.panelLeft.Controls.Add(this.pnlNavFooter);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 53);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(228, 587);
            this.panelLeft.TabIndex = 2;
            // 
            // lvwNavTerminals
            // 
            this.lvwNavTerminals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(42)))), ((int)(((byte)(56)))));
            this.lvwNavTerminals.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvwNavTerminals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwNavTerminals.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lvwNavTerminals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lvwNavTerminals.FullRowSelect = true;
            this.lvwNavTerminals.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvwNavTerminals.HideSelection = false;
            this.lvwNavTerminals.Location = new System.Drawing.Point(0, 51);
            this.lvwNavTerminals.MultiSelect = false;
            this.lvwNavTerminals.Name = "lvwNavTerminals";
            this.lvwNavTerminals.ShowItemToolTips = true;
            this.lvwNavTerminals.Size = new System.Drawing.Size(228, 508);
            this.lvwNavTerminals.TabIndex = 2;
            this.lvwNavTerminals.UseCompatibleStateImageBehavior = false;
            this.lvwNavTerminals.View = System.Windows.Forms.View.Details;
            // 
            // txtNavSearch
            // 
            this.txtNavSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.txtNavSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNavSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNavSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNavSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(190)))));
            this.txtNavSearch.Location = new System.Drawing.Point(0, 28);
            this.txtNavSearch.Name = "txtNavSearch";
            this.txtNavSearch.Size = new System.Drawing.Size(228, 23);
            this.txtNavSearch.TabIndex = 1;
            this.txtNavSearch.Text = "Search...";
            this.txtNavSearch.TextChanged += new System.EventHandler(this.TxtNavSearch_TextChanged);
            this.txtNavSearch.Enter += new System.EventHandler(this.TxtNavSearch_Enter);
            this.txtNavSearch.Leave += new System.EventHandler(this.TxtNavSearch_Leave);
            // 
            // labelNavHeader
            // 
            this.labelNavHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.labelNavHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelNavHeader.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNavHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(155)))), ((int)(((byte)(190)))));
            this.labelNavHeader.Location = new System.Drawing.Point(0, 0);
            this.labelNavHeader.Name = "labelNavHeader";
            this.labelNavHeader.Padding = new System.Windows.Forms.Padding(10, 7, 0, 0);
            this.labelNavHeader.Size = new System.Drawing.Size(228, 28);
            this.labelNavHeader.TabIndex = 0;
            this.labelNavHeader.Text = "TERMINALS";
            // 
            // pnlNavFooter
            // 
            this.pnlNavFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.pnlNavFooter.Controls.Add(this.lblNavFooter);
            this.pnlNavFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNavFooter.Location = new System.Drawing.Point(0, 559);
            this.pnlNavFooter.Name = "pnlNavFooter";
            this.pnlNavFooter.Size = new System.Drawing.Size(228, 28);
            this.pnlNavFooter.TabIndex = 3;
            // 
            // lblNavFooter
            // 
            this.lblNavFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNavFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNavFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(170)))), ((int)(((byte)(190)))));
            this.lblNavFooter.Location = new System.Drawing.Point(0, 0);
            this.lblNavFooter.Name = "lblNavFooter";
            this.lblNavFooter.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0);
            this.lblNavFooter.Size = new System.Drawing.Size(228, 28);
            this.lblNavFooter.TabIndex = 0;
            this.lblNavFooter.Text = "0 / 0 connected";
            // 
            // panelLeftSep
            // 
            this.panelLeftSep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(22)))), ((int)(((byte)(33)))));
            this.panelLeftSep.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeftSep.Location = new System.Drawing.Point(228, 53);
            this.panelLeftSep.Name = "panelLeftSep";
            this.panelLeftSep.Size = new System.Drawing.Size(1, 587);
            this.panelLeftSep.TabIndex = 3;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panelContent.Controls.Add(this.pnlViewContainer);
            this.panelContent.Controls.Add(this.pnlViewBar);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(229, 53);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(831, 563);
            this.panelContent.TabIndex = 4;
            // 
            // pnlViewContainer
            // 
            this.pnlViewContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlViewContainer.Controls.Add(this.panelDetailsView);
            this.pnlViewContainer.Controls.Add(this.panelIconView);
            this.pnlViewContainer.Controls.Add(this.panelListView);
            this.pnlViewContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlViewContainer.Location = new System.Drawing.Point(0, 46);
            this.pnlViewContainer.Name = "pnlViewContainer";
            this.pnlViewContainer.Size = new System.Drawing.Size(831, 517);
            this.pnlViewContainer.TabIndex = 1;
            // 
            // panelDetailsView
            // 
            this.panelDetailsView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panelDetailsView.Controls.Add(this.gridDetails);
            this.panelDetailsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetailsView.Location = new System.Drawing.Point(0, 0);
            this.panelDetailsView.Name = "panelDetailsView";
            this.panelDetailsView.Size = new System.Drawing.Size(831, 517);
            this.panelDetailsView.TabIndex = 0;
            // 
            // gridDetails
            // 
            this.gridDetails.AllowUserToAddRows = false;
            this.gridDetails.AllowUserToDeleteRows = false;
            this.gridDetails.AllowUserToResizeRows = false;
            this.gridDetails.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.gridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(230)))), ((int)(((byte)(234)))));
            this.gridDetails.Location = new System.Drawing.Point(0, 0);
            this.gridDetails.MultiSelect = false;
            this.gridDetails.Name = "gridDetails";
            this.gridDetails.ReadOnly = true;
            this.gridDetails.RowHeadersVisible = false;
            this.gridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetails.Size = new System.Drawing.Size(831, 517);
            this.gridDetails.TabIndex = 0;
            // 
            // panelIconView
            // 
            this.panelIconView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panelIconView.Controls.Add(this.flowIconView);
            this.panelIconView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIconView.Location = new System.Drawing.Point(0, 0);
            this.panelIconView.Name = "panelIconView";
            this.panelIconView.Size = new System.Drawing.Size(831, 517);
            this.panelIconView.TabIndex = 1;
            this.panelIconView.Visible = false;
            // 
            // flowIconView
            // 
            this.flowIconView.AutoScroll = true;
            this.flowIconView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.flowIconView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowIconView.Location = new System.Drawing.Point(0, 0);
            this.flowIconView.Name = "flowIconView";
            this.flowIconView.Padding = new System.Windows.Forms.Padding(8);
            this.flowIconView.Size = new System.Drawing.Size(831, 517);
            this.flowIconView.TabIndex = 0;
            // 
            // panelListView
            // 
            this.panelListView.BackColor = System.Drawing.Color.White;
            this.panelListView.Controls.Add(this.lbxListView);
            this.panelListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelListView.Location = new System.Drawing.Point(0, 0);
            this.panelListView.Name = "panelListView";
            this.panelListView.Size = new System.Drawing.Size(831, 517);
            this.panelListView.TabIndex = 2;
            this.panelListView.Visible = false;
            // 
            // lbxListView
            // 
            this.lbxListView.BackColor = System.Drawing.Color.White;
            this.lbxListView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbxListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbxListView.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lbxListView.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lbxListView.ItemHeight = 44;
            this.lbxListView.Location = new System.Drawing.Point(0, 0);
            this.lbxListView.Name = "lbxListView";
            this.lbxListView.Size = new System.Drawing.Size(831, 517);
            this.lbxListView.TabIndex = 0;
            this.lbxListView.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.LbxListView_DrawItem);
            // 
            // pnlViewBar
            // 
            this.pnlViewBar.BackColor = System.Drawing.Color.White;
            this.pnlViewBar.Controls.Add(this.btnViewList);
            this.pnlViewBar.Controls.Add(this.btnViewIcons);
            this.pnlViewBar.Controls.Add(this.btnViewDetails);
            this.pnlViewBar.Controls.Add(this.btnRefreshConnection);
            this.pnlViewBar.Controls.Add(this.btnRefresh);
            this.pnlViewBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlViewBar.Location = new System.Drawing.Point(0, 0);
            this.pnlViewBar.Name = "pnlViewBar";
            this.pnlViewBar.Size = new System.Drawing.Size(831, 46);
            this.pnlViewBar.TabIndex = 0;
            this.pnlViewBar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlViewBar_Paint);
            // 
            // btnViewList
            // 
            this.btnViewList.Location = new System.Drawing.Point(10, 8);
            this.btnViewList.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnViewList.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnViewList.Name = "btnViewList";
            this.btnViewList.Size = new System.Drawing.Size(88, 30);
            this.btnViewList.TabIndex = 0;
            this.btnViewList.Text = "☰  List";
            this.btnViewList.Click += new System.EventHandler(this.BtnViewList_Click);
            // 
            // btnViewIcons
            // 
            this.btnViewIcons.Location = new System.Drawing.Point(104, 8);
            this.btnViewIcons.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnViewIcons.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnViewIcons.Name = "btnViewIcons";
            this.btnViewIcons.Size = new System.Drawing.Size(88, 30);
            this.btnViewIcons.TabIndex = 1;
            this.btnViewIcons.Text = "⊞  Icons";
            this.btnViewIcons.Click += new System.EventHandler(this.BtnViewIcons_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Location = new System.Drawing.Point(198, 8);
            this.btnViewDetails.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnViewDetails.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(88, 30);
            this.btnViewDetails.TabIndex = 2;
            this.btnViewDetails.Text = "≡  Details";
            this.btnViewDetails.Click += new System.EventHandler(this.BtnViewDetails_Click);
            // 
            // btnRefreshConnection
            // 
            this.btnRefreshConnection.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefreshConnection.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(160)))));
            this.btnRefreshConnection.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnRefreshConnection.Appearance.Options.UseBackColor = true;
            this.btnRefreshConnection.Appearance.Options.UseForeColor = true;
            this.btnRefreshConnection.Location = new System.Drawing.Point(617, 8);
            this.btnRefreshConnection.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnRefreshConnection.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefreshConnection.Name = "btnRefreshConnection";
            this.btnRefreshConnection.Size = new System.Drawing.Size(112, 30);
            this.btnRefreshConnection.TabIndex = 4;
            this.btnRefreshConnection.Text = "↺  Reconnect";
            this.btnRefreshConnection.Click += new System.EventHandler(this.BtnRefreshConnection_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefresh.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.btnRefresh.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.btnRefresh.Appearance.Options.UseBackColor = true;
            this.btnRefresh.Appearance.Options.UseForeColor = true;
            this.btnRefresh.Location = new System.Drawing.Point(735, 8);
            this.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(108, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "↻  Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // mainStatusStrip
            // 
            this.mainStatusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.mainStatusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mainStatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslServer,
            this.tsslConnections,
            this.tsslSpacer,
            this.tsslTime});
            this.mainStatusStrip.Location = new System.Drawing.Point(229, 616);
            this.mainStatusStrip.Name = "mainStatusStrip";
            this.mainStatusStrip.Size = new System.Drawing.Size(831, 24);
            this.mainStatusStrip.SizingGrip = false;
            this.mainStatusStrip.TabIndex = 5;
            // 
            // tsslServer
            // 
            this.tsslServer.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tsslServer.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tsslServer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.tsslServer.Name = "tsslServer";
            this.tsslServer.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.tsslServer.Size = new System.Drawing.Size(116, 19);
            this.tsslServer.Text = "Server: RUNNING";
            // 
            // tsslConnections
            // 
            this.tsslConnections.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tsslConnections.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tsslConnections.Name = "tsslConnections";
            this.tsslConnections.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.tsslConnections.Size = new System.Drawing.Size(121, 19);
            this.tsslConnections.Text = "Connections: 0 / 0";
            // 
            // tsslSpacer
            // 
            this.tsslSpacer.Name = "tsslSpacer";
            this.tsslSpacer.Size = new System.Drawing.Size(530, 19);
            this.tsslSpacer.Spring = true;
            // 
            // tsslTime
            // 
            this.tsslTime.Name = "tsslTime";
            this.tsslTime.Size = new System.Drawing.Size(49, 19);
            this.tsslTime.Text = "10:03:33";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.mainStatusStrip);
            this.Controls.Add(this.panelLeftSep);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTopSep);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(780, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bottle Management Server";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.pnlNavFooter.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.pnlViewContainer.ResumeLayout(false);
            this.panelDetailsView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetails)).EndInit();
            this.panelIconView.ResumeLayout(false);
            this.panelListView.ResumeLayout(false);
            this.pnlViewBar.ResumeLayout(false);
            this.mainStatusStrip.ResumeLayout(false);
            this.mainStatusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    // top bar
    private System.Windows.Forms.Panel                       panelTop;
    private System.Windows.Forms.Label                       lblServerIcon;
    private System.Windows.Forms.Label                       labelTitle;
    private System.Windows.Forms.Panel                       panelTopSep;
    // left sidebar
    private System.Windows.Forms.Panel                       panelLeft;
    private System.Windows.Forms.Label                       labelNavHeader;
    private System.Windows.Forms.TextBox                     txtNavSearch;
    private System.Windows.Forms.ListView                    lvwNavTerminals;
    private System.Windows.Forms.Panel                       pnlNavFooter;
    private System.Windows.Forms.Label                       lblNavFooter;
    private System.Windows.Forms.Panel                       panelLeftSep;
    // content area
    private System.Windows.Forms.Panel                       panelContent;
    private System.Windows.Forms.Panel                       pnlViewBar;
    private DevExpress.XtraEditors.SimpleButton              btnViewList;
    private DevExpress.XtraEditors.SimpleButton              btnViewIcons;
    private DevExpress.XtraEditors.SimpleButton              btnViewDetails;
    private DevExpress.XtraEditors.SimpleButton              btnRefreshConnection;
    private DevExpress.XtraEditors.SimpleButton              btnRefresh;
    private System.Windows.Forms.Panel                       pnlViewContainer;
    // details view
    private System.Windows.Forms.Panel                       panelDetailsView;
    private System.Windows.Forms.DataGridView                gridDetails;
    // icon view — FIXED: BringToFront + RefreshIconView on switch
    private System.Windows.Forms.Panel                       panelIconView;
    private System.Windows.Forms.FlowLayoutPanel             flowIconView;
    // list view — minimal owner-drawn ListBox
    private System.Windows.Forms.Panel                       panelListView;
    private System.Windows.Forms.ListBox                     lbxListView;
    // status strip
    private System.Windows.Forms.StatusStrip                 mainStatusStrip;
    private System.Windows.Forms.ToolStripStatusLabel        tsslServer;
    private System.Windows.Forms.ToolStripStatusLabel        tsslConnections;
    private System.Windows.Forms.ToolStripStatusLabel        tsslSpacer;
    private System.Windows.Forms.ToolStripStatusLabel        tsslTime;
  }
}
