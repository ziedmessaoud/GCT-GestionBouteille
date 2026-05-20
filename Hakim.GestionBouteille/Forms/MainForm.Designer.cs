namespace Hakim.GestionBouteille.Forms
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
      this.components = new System.ComponentModel.Container();

      // ── Menu items (all preserved, wired identically) ─────────────────
      this.generalMenuStrip            = new System.Windows.Forms.MenuStrip();
      this.fileMenuItem                = new System.Windows.Forms.ToolStripMenuItem();
      this.exitMenuItem                = new System.Windows.Forms.ToolStripMenuItem();
      this.viewMenuItem                = new System.Windows.Forms.ToolStripMenuItem();
      this.dataToolbarMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
      this.statisticToolbarMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
      this.dataMenuItem                = new System.Windows.Forms.ToolStripMenuItem();
      this.manufacturersMenuItem       = new System.Windows.Forms.ToolStripMenuItem();
      this.fillersMenuItem             = new System.Windows.Forms.ToolStripMenuItem();
      this.sitesMenuItem               = new System.Windows.Forms.ToolStripMenuItem();
      this.bottleTypesMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
      this.terminalsMenuItem           = new System.Windows.Forms.ToolStripMenuItem();
      this.optionsMenuItem             = new System.Windows.Forms.ToolStripMenuItem();
      this.terminalMenuItem            = new System.Windows.Forms.ToolStripMenuItem();
      this.terminalDateTimeMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
      this.getAllTerminalsMenuItem      = new System.Windows.Forms.ToolStripMenuItem();
      this.getConnectedTerminalsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.readMenuItem                = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataAllMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataIncommingMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataOutCommingMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataRejectingInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataRejectingOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataPaintingInMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataPaintingOutMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataMaintenanceInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataMaintenanceOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataReplacementInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataReplacementOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataPressureTestMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showDataFillingMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
      this.statisticsMenuItem          = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsAllMenuItem         = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsIcommingMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsOutCommingMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsRejectingInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsRejectingOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsPaintingInMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsPaintingOutMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsMaintenanceInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsMaintenanceOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsReplacementInMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsReplacementOutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.showStatisticsPressureTestMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
      this.programMenuItem             = new System.Windows.Forms.ToolStripMenuItem();
      this.programBottleMenuItem       = new System.Windows.Forms.ToolStripMenuItem();
      this.programmedBottlesMenuItem   = new System.Windows.Forms.ToolStripMenuItem();
      this.traceabilityMenuItem        = new System.Windows.Forms.ToolStripMenuItem();
      this.graphiqueMenuItem           = new System.Windows.Forms.ToolStripMenuItem();
      this.etatsMenuItem               = new System.Windows.Forms.ToolStripMenuItem();
      this.bottlesEntitiesEtatsMenuItem  = new System.Windows.Forms.ToolStripMenuItem();
      this.operationEtatsMenuItem        = new System.Windows.Forms.ToolStripMenuItem();
      this.operationsEtatsTodayMenuItem  = new System.Windows.Forms.ToolStripMenuItem();

      // ── DevExpress structural controls ────────────────────────────────
      this.defaultLookAndFeel          = new DevExpress.LookAndFeel.DefaultLookAndFeel(this.components);
      this.pnlSidebar                  = new System.Windows.Forms.Panel();
      this.pnlSidebarBrand             = new System.Windows.Forms.Panel();
      this.lblBrandTitle               = new System.Windows.Forms.Label();
      this.lblBrandSub                 = new System.Windows.Forms.Label();
      this.accordionControl            = new DevExpress.XtraBars.Navigation.AccordionControl();
      this.pnlSidebarFooter            = new System.Windows.Forms.Panel();
      this.lblVersion                  = new System.Windows.Forms.Label();
      this.pnlMain                     = new System.Windows.Forms.Panel();
      this.pnlTopBar                   = new System.Windows.Forms.Panel();
      this.lblPageTitle                = new DevExpress.XtraEditors.LabelControl();
      this.pnlContent                  = new System.Windows.Forms.Panel();
      this.pnlDashboard                = new System.Windows.Forms.Panel();
      this.pnlWelcomeCard              = new System.Windows.Forms.Panel();
      this.lblWelcomeTitle             = new System.Windows.Forms.Label();
      this.lblWelcomeSub               = new System.Windows.Forms.Label();
      this.pnlKpiRow                   = new System.Windows.Forms.Panel();
      this.pnlActionsArea              = new System.Windows.Forms.Panel();
      this.lblActionsTitle             = new System.Windows.Forms.Label();
      this.pnlTileGrid                 = new System.Windows.Forms.Panel();
      this.MainToolStripPanel          = new System.Windows.Forms.ToolStripPanel();

      this.generalMenuStrip.SuspendLayout();
      this.pnlSidebar.SuspendLayout();
      this.pnlSidebarBrand.SuspendLayout();
      this.pnlSidebarFooter.SuspendLayout();
      this.pnlMain.SuspendLayout();
      this.pnlTopBar.SuspendLayout();
      this.pnlContent.SuspendLayout();
      this.pnlDashboard.SuspendLayout();
      this.pnlWelcomeCard.SuspendLayout();
      this.pnlActionsArea.SuspendLayout();
      this.SuspendLayout();

      // ================================================================
      // SKIN — applied before any control is shown
      // ================================================================
      this.defaultLookAndFeel.LookAndFeel.SkinName = "Office 2019 Colorful";

      // ================================================================
      // MenuStrip — hidden (all items preserved for backward compat)
      // ================================================================
      this.generalMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.fileMenuItem, this.viewMenuItem, this.dataMenuItem,
          this.terminalMenuItem, this.readMenuItem, this.statisticsMenuItem,
          this.programMenuItem, this.traceabilityMenuItem, this.etatsMenuItem });
      this.generalMenuStrip.Name     = "generalMenuStrip";
      this.generalMenuStrip.Size     = new System.Drawing.Size(1200, 24);
      this.generalMenuStrip.Visible  = false;   // hidden — accordion replaces it

      // fileMenuItem
      this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.exitMenuItem });
      this.fileMenuItem.Name = "fileMenuItem"; this.fileMenuItem.Text = "File";
      this.exitMenuItem.Name = "exitMenuItem"; this.exitMenuItem.Text = "Exit";
      this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);

      // viewMenuItem
      this.viewMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.dataToolbarMenuItem, this.statisticToolbarMenuItem });
      this.viewMenuItem.Name = "viewMenuItem"; this.viewMenuItem.Text = "View";
      this.dataToolbarMenuItem.Checked = true; this.dataToolbarMenuItem.CheckOnClick = true;
      this.dataToolbarMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.dataToolbarMenuItem.Name = "dataToolbarMenuItem"; this.dataToolbarMenuItem.Text = "Data toolbar";
      this.dataToolbarMenuItem.CheckedChanged += new System.EventHandler(this.dataToolbarMenuItem_CheckedChanged);
      this.statisticToolbarMenuItem.Checked = true; this.statisticToolbarMenuItem.CheckOnClick = true;
      this.statisticToolbarMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.statisticToolbarMenuItem.Name = "statisticToolbarMenuItem"; this.statisticToolbarMenuItem.Text = "Statistic toolbar";
      this.statisticToolbarMenuItem.CheckedChanged += new System.EventHandler(this.statisticToolbarMenuItem_CheckedChanged);

      // dataMenuItem
      this.dataMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.manufacturersMenuItem, this.fillersMenuItem, this.sitesMenuItem,
          this.bottleTypesMenuItem, this.terminalsMenuItem, this.optionsMenuItem });
      this.dataMenuItem.Name = "dataMenuItem"; this.dataMenuItem.Text = "Data";
      this.manufacturersMenuItem.Name = "manufacturersMenuItem"; this.manufacturersMenuItem.Text = "Manufacturers";
      this.manufacturersMenuItem.Click += new System.EventHandler(this.manufacturersMenuItem_Click);
      this.fillersMenuItem.Name = "fillersMenuItem"; this.fillersMenuItem.Text = "Fillers";
      this.fillersMenuItem.Click += new System.EventHandler(this.fillersMenuItem_Click);
      this.sitesMenuItem.Name = "sitesMenuItem"; this.sitesMenuItem.Text = "Sites";
      this.sitesMenuItem.Click += new System.EventHandler(this.sitesMenuItem_Click);
      this.bottleTypesMenuItem.Name = "bottleTypesMenuItem"; this.bottleTypesMenuItem.Text = "Bottle types";
      this.bottleTypesMenuItem.Click += new System.EventHandler(this.bottleTypesMenuItem_Click);
      this.terminalsMenuItem.Name = "terminalsMenuItem"; this.terminalsMenuItem.Text = "Terminals";
      this.terminalsMenuItem.Click += new System.EventHandler(this.terminalsMenuItem_Click);
      this.optionsMenuItem.Name = "optionsMenuItem"; this.optionsMenuItem.Text = "Options";
      this.optionsMenuItem.Click += new System.EventHandler(this.optionsMenuItem_Click);

      // terminalMenuItem
      this.terminalMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.terminalDateTimeMenuItem, this.getAllTerminalsMenuItem, this.getConnectedTerminalsMenuItem });
      this.terminalMenuItem.Name = "terminalMenuItem"; this.terminalMenuItem.Text = "Terminals";
      this.terminalDateTimeMenuItem.Name = "terminalDateTimeMenuItem"; this.terminalDateTimeMenuItem.Text = "Terminal date time";
      this.terminalDateTimeMenuItem.Click += new System.EventHandler(this.terminalDateTimeMenuItem_Click);
      this.getAllTerminalsMenuItem.Name = "getAllTerminalsMenuItem"; this.getAllTerminalsMenuItem.Text = "Get all terminals";
      this.getAllTerminalsMenuItem.Click += new System.EventHandler(this.getAllTerminalsMenuItem_Click);
      this.getConnectedTerminalsMenuItem.Name = "getConnectedTerminalsMenuItem"; this.getConnectedTerminalsMenuItem.Text = "Get connected terminals";
      this.getConnectedTerminalsMenuItem.Click += new System.EventHandler(this.getConnectedTerminalsMenuItem_Click);

      // readMenuItem
      this.readMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.showDataAllMenuItem, this.showDataIncommingMenuItem, this.showDataOutCommingMenuItem,
          this.showDataRejectingInMenuItem, this.showDataRejectingOutMenuItem,
          this.showDataPaintingInMenuItem, this.showDataPaintingOutMenuItem,
          this.showDataMaintenanceInMenuItem, this.showDataMaintenanceOutMenuItem,
          this.showDataReplacementInMenuItem, this.showDataReplacementOutMenuItem,
          this.showDataPressureTestMenuItem, this.showDataFillingMenuItem });
      this.readMenuItem.Name = "readMenuItem"; this.readMenuItem.Text = "Reading";
      this.showDataAllMenuItem.Name = "showDataAllMenuItem"; this.showDataAllMenuItem.Text = "All";
      this.showDataAllMenuItem.Click += new System.EventHandler(this.showDataAllMenuItem_Click);
      this.showDataIncommingMenuItem.Name = "showDataIncommingMenuItem";
      this.showDataIncommingMenuItem.Click += new System.EventHandler(this.showDataIncommingMenuItem_Click);
      this.showDataOutCommingMenuItem.Name = "showDataOutCommingMenuItem";
      this.showDataOutCommingMenuItem.Click += new System.EventHandler(this.showDataOutCommingMenuItem_Click);
      this.showDataRejectingInMenuItem.Name = "showDataRejectingInMenuItem";
      this.showDataRejectingInMenuItem.Click += new System.EventHandler(this.showDataRejectingInMenuItem_Click);
      this.showDataRejectingOutMenuItem.Name = "showDataRejectingOutMenuItem";
      this.showDataRejectingOutMenuItem.Click += new System.EventHandler(this.showDataRejectingOutMenuItem_Click);
      this.showDataPaintingInMenuItem.Name = "showDataPaintingInMenuItem";
      this.showDataPaintingInMenuItem.Click += new System.EventHandler(this.showDataPaintingInMenuItem_Click);
      this.showDataPaintingOutMenuItem.Name = "showDataPaintingOutMenuItem";
      this.showDataPaintingOutMenuItem.Click += new System.EventHandler(this.showDataPaintingOutMenuItem_Click);
      this.showDataMaintenanceInMenuItem.Name = "showDataMaintenanceInMenuItem";
      this.showDataMaintenanceInMenuItem.Click += new System.EventHandler(this.showDataMaintenanceInMenuItem_Click);
      this.showDataMaintenanceOutMenuItem.Name = "showDataMaintenanceOutMenuItem";
      this.showDataMaintenanceOutMenuItem.Click += new System.EventHandler(this.showDataMaintenanceOutMenuItem_Click);
      this.showDataReplacementInMenuItem.Name = "showDataReplacementInMenuItem";
      this.showDataReplacementInMenuItem.Click += new System.EventHandler(this.showDataReplacementInMenuItem_Click);
      this.showDataReplacementOutMenuItem.Name = "showDataReplacementOutMenuItem";
      this.showDataReplacementOutMenuItem.Click += new System.EventHandler(this.showDataReplacementOutMenuItem_Click);
      this.showDataPressureTestMenuItem.Name = "showDataPressureTestMenuItem";
      this.showDataPressureTestMenuItem.Click += new System.EventHandler(this.showDataPressureTestMenuItem_Click);
      this.showDataFillingMenuItem.Name = "showDataFillingMenuItem";
      this.showDataFillingMenuItem.Click += new System.EventHandler(this.showDataFillingMenuItem_Click);

      // statisticsMenuItem
      this.statisticsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.showStatisticsAllMenuItem, this.showStatisticsIcommingMenuItem,
          this.showStatisticsOutCommingMenuItem, this.showStatisticsRejectingInMenuItem,
          this.showStatisticsRejectingOutMenuItem, this.showStatisticsPaintingInMenuItem,
          this.showStatisticsPaintingOutMenuItem, this.showStatisticsMaintenanceInMenuItem,
          this.showStatisticsMaintenanceOutMenuItem, this.showStatisticsReplacementInMenuItem,
          this.showStatisticsReplacementOutMenuItem, this.showStatisticsPressureTestMenuItem });
      this.statisticsMenuItem.Name = "statisticsMenuItem"; this.statisticsMenuItem.Text = "Statistics";
      this.showStatisticsAllMenuItem.Name = "showStatisticsAllMenuItem"; this.showStatisticsAllMenuItem.Text = "All,All";
      this.showStatisticsAllMenuItem.Click += new System.EventHandler(this.showStatisticsAllMenuItem_Click);
      this.showStatisticsIcommingMenuItem.Name = "showStatisticsIcommingMenuItem"; this.showStatisticsIcommingMenuItem.Text = "All,Incomming";
      this.showStatisticsIcommingMenuItem.Click += new System.EventHandler(this.showStatisticsIcommingMenuItem_Click);
      this.showStatisticsOutCommingMenuItem.Name = "showStatisticsOutCommingMenuItem"; this.showStatisticsOutCommingMenuItem.Text = "All,Outcomming";
      this.showStatisticsOutCommingMenuItem.Click += new System.EventHandler(this.showStatisticsOutCommingMenuItem_Click);
      this.showStatisticsRejectingInMenuItem.Name = "showStatisticsRejectingInMenuItem"; this.showStatisticsRejectingInMenuItem.Text = "All,RejectingIn";
      this.showStatisticsRejectingInMenuItem.Click += new System.EventHandler(this.showStatisticsRejectingInMenuItem_Click);
      this.showStatisticsRejectingOutMenuItem.Name = "showStatisticsRejectingOutMenuItem"; this.showStatisticsRejectingOutMenuItem.Text = "All,RejectingOut";
      this.showStatisticsRejectingOutMenuItem.Click += new System.EventHandler(this.showStatisticsRejectingOutMenuItem_Click);
      this.showStatisticsPaintingInMenuItem.Name = "showStatisticsPaintingInMenuItem"; this.showStatisticsPaintingInMenuItem.Text = "All,PaintingIn";
      this.showStatisticsPaintingInMenuItem.Click += new System.EventHandler(this.showStatisticsPaintingInMenuItem_Click);
      this.showStatisticsPaintingOutMenuItem.Name = "showStatisticsPaintingOutMenuItem"; this.showStatisticsPaintingOutMenuItem.Text = "All,PaintingOut";
      this.showStatisticsPaintingOutMenuItem.Click += new System.EventHandler(this.showStatisticsPaintingOutMenuItem_Click);
      this.showStatisticsMaintenanceInMenuItem.Name = "showStatisticsMaintenanceInMenuItem"; this.showStatisticsMaintenanceInMenuItem.Text = "All,MaintenanceIn";
      this.showStatisticsMaintenanceInMenuItem.Click += new System.EventHandler(this.showStatisticsMaintenanceInMenuItem_Click);
      this.showStatisticsMaintenanceOutMenuItem.Name = "showStatisticsMaintenanceOutMenuItem"; this.showStatisticsMaintenanceOutMenuItem.Text = "All,MaintenanceOut";
      this.showStatisticsMaintenanceOutMenuItem.Click += new System.EventHandler(this.showStatisticsMaintenanceOutMenuItem_Click);
      this.showStatisticsReplacementInMenuItem.Name = "showStatisticsReplacementInMenuItem"; this.showStatisticsReplacementInMenuItem.Text = "All,ReplacementIn";
      this.showStatisticsReplacementInMenuItem.Click += new System.EventHandler(this.showStatisticsReplacementInMenuItem_Click);
      this.showStatisticsReplacementOutMenuItem.Name = "showStatisticsReplacementOutMenuItem"; this.showStatisticsReplacementOutMenuItem.Text = "All,ReplacementOut";
      this.showStatisticsReplacementOutMenuItem.Click += new System.EventHandler(this.showStatisticsReplacementOutMenuItem_Click);
      this.showStatisticsPressureTestMenuItem.Name = "showStatisticsPressureTestMenuItem"; this.showStatisticsPressureTestMenuItem.Text = "All,PressureTest";
      this.showStatisticsPressureTestMenuItem.Click += new System.EventHandler(this.showStatisticsPressureTestMenuItem_Click);

      // programMenuItem
      this.programMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.programBottleMenuItem, this.programmedBottlesMenuItem });
      this.programMenuItem.Name = "programMenuItem"; this.programMenuItem.Text = "Program";
      this.programBottleMenuItem.Name = "programBottleMenuItem"; this.programBottleMenuItem.Text = "Program bottle";
      this.programBottleMenuItem.Click += new System.EventHandler(this.programBottleMenuItem_Click);
      this.programmedBottlesMenuItem.Name = "programmedBottlesMenuItem"; this.programmedBottlesMenuItem.Text = "Programmed bottles";
      this.programmedBottlesMenuItem.Click += new System.EventHandler(this.programmedBottlesMenuItem_Click);

      // traceabilityMenuItem
      this.traceabilityMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.graphiqueMenuItem });
      this.traceabilityMenuItem.Name = "traceabilityMenuItem"; this.traceabilityMenuItem.Text = "Traceability of bottles";
      this.graphiqueMenuItem.Name = "graphiqueMenuItem"; this.graphiqueMenuItem.Text = "Graphic";
      this.graphiqueMenuItem.Click += new System.EventHandler(this.graphiqueMenuItem_Click);

      // etatsMenuItem
      this.etatsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
          this.bottlesEntitiesEtatsMenuItem, this.operationEtatsMenuItem,
          this.operationsEtatsTodayMenuItem });
      this.etatsMenuItem.Name = "etatsMenuItem"; this.etatsMenuItem.Text = "Reports";
      this.bottlesEntitiesEtatsMenuItem.Name = "bottlesEntitiesEtatsMenuItem"; this.bottlesEntitiesEtatsMenuItem.Text = "Historique des bouteilles";
      this.bottlesEntitiesEtatsMenuItem.Click += new System.EventHandler(this.etatsBottlesMenuItem_Click);
      this.operationEtatsMenuItem.Name = "operationEtatsMenuItem"; this.operationEtatsMenuItem.Text = "Historique d\'une bouteille";
      this.operationEtatsMenuItem.Click += new System.EventHandler(this.operationEtatsMenuItem_Click);
      this.operationsEtatsTodayMenuItem.Name = "operationsEtatsTodayMenuItem"; this.operationsEtatsTodayMenuItem.Text = "Historique du jour";
      this.operationsEtatsTodayMenuItem.Click += new System.EventHandler(this.operationsEtatsTodayMenuItem_Click);

      // ================================================================
      // SIDEBAR — left navigation, 240px wide, dark navy
      // ================================================================
      this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(22, 45, 88);
      this.pnlSidebar.Controls.Add(this.accordionControl);
      this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
      this.pnlSidebar.Controls.Add(this.pnlSidebarBrand);
      this.pnlSidebar.Dock     = System.Windows.Forms.DockStyle.Left;
      this.pnlSidebar.Name     = "pnlSidebar";
      this.pnlSidebar.Size     = new System.Drawing.Size(240, 900);
      this.pnlSidebar.TabIndex = 0;

      // Brand header (top of sidebar)
      this.pnlSidebarBrand.BackColor = System.Drawing.Color.FromArgb(12, 28, 60);
      this.pnlSidebarBrand.Controls.Add(this.lblBrandSub);
      this.pnlSidebarBrand.Controls.Add(this.lblBrandTitle);
      this.pnlSidebarBrand.Dock     = System.Windows.Forms.DockStyle.Top;
      this.pnlSidebarBrand.Name     = "pnlSidebarBrand";
      this.pnlSidebarBrand.Size     = new System.Drawing.Size(240, 68);

      this.lblBrandTitle.AutoSize  = true;
      this.lblBrandTitle.Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
      this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
      this.lblBrandTitle.Location  = new System.Drawing.Point(16, 10);
      this.lblBrandTitle.Name      = "lblBrandTitle";
      this.lblBrandTitle.Text      = "GCT Manager";

      this.lblBrandSub.AutoSize   = true;
      this.lblBrandSub.Font       = new System.Drawing.Font("Segoe UI", 8F);
      this.lblBrandSub.ForeColor  = System.Drawing.Color.FromArgb(140, 175, 225);
      this.lblBrandSub.Location   = new System.Drawing.Point(16, 36);
      this.lblBrandSub.Name       = "lblBrandSub";
      this.lblBrandSub.Text       = "Gas Cylinder Tracking";

      // AccordionControl — navigation items (built in MainForm.cs)
      this.accordionControl.AllowGlyphSkinning     = DevExpress.Utils.DefaultBoolean.True;
      this.accordionControl.BorderStyle            = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
      this.accordionControl.Dock                   = System.Windows.Forms.DockStyle.Fill;
      this.accordionControl.ExpandElementMode      = DevExpress.XtraBars.Navigation.ExpandElementMode.Multiple;
      this.accordionControl.Name                   = "accordionControl";
      this.accordionControl.ShowFilterControl      = DevExpress.XtraBars.Navigation.ShowFilterControl.Never;
      this.accordionControl.LookAndFeel.Style      = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.accordionControl.LookAndFeel.UseDefaultLookAndFeel = false;
      this.accordionControl.BackColor              = System.Drawing.Color.FromArgb(22, 45, 88);
      this.accordionControl.Appearance.AccordionControl.BackColor = System.Drawing.Color.FromArgb(22, 45, 88);
      this.accordionControl.Appearance.AccordionControl.ForeColor = System.Drawing.Color.FromArgb(200, 220, 255);
      this.accordionControl.Appearance.AccordionControl.Options.UseBackColor = true;
      this.accordionControl.Appearance.AccordionControl.Options.UseForeColor = true;
      // Items — 9.5pt for better readability in dark sidebar
      this.accordionControl.Appearance.Item.Normal.BackColor = System.Drawing.Color.FromArgb(22, 45, 88);
      this.accordionControl.Appearance.Item.Normal.ForeColor = System.Drawing.Color.FromArgb(205, 225, 255);
      this.accordionControl.Appearance.Item.Normal.Font      = new System.Drawing.Font("Segoe UI", 9.5F);
      this.accordionControl.Appearance.Item.Normal.Options.UseBackColor = true;
      this.accordionControl.Appearance.Item.Normal.Options.UseForeColor = true;
      this.accordionControl.Appearance.Item.Normal.Options.UseFont      = true;
      this.accordionControl.Appearance.Item.Hovered.BackColor = System.Drawing.Color.FromArgb(42, 75, 140);
      this.accordionControl.Appearance.Item.Hovered.ForeColor = System.Drawing.Color.White;
      this.accordionControl.Appearance.Item.Hovered.Options.UseBackColor = true;
      this.accordionControl.Appearance.Item.Hovered.Options.UseForeColor = true;
      // Group headers — slightly lighter so section labels are clearly readable
      this.accordionControl.Appearance.Group.Normal.BackColor = System.Drawing.Color.FromArgb(14, 32, 66);
      this.accordionControl.Appearance.Group.Normal.ForeColor = System.Drawing.Color.FromArgb(150, 190, 240);
      this.accordionControl.Appearance.Group.Normal.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
      this.accordionControl.Appearance.Group.Normal.Options.UseBackColor = true;
      this.accordionControl.Appearance.Group.Normal.Options.UseForeColor = true;
      this.accordionControl.Appearance.Group.Normal.Options.UseFont      = true;
      this.accordionControl.Appearance.Group.Hovered.BackColor = System.Drawing.Color.FromArgb(20, 42, 82);
      this.accordionControl.Appearance.Group.Hovered.Options.UseBackColor = true;
      this.accordionControl.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionControl_ElementClick);
      this.accordionControl.TabIndex      = 1;

      // Sidebar footer (version label)
      this.pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(12, 28, 60);
      this.pnlSidebarFooter.Controls.Add(this.lblVersion);
      this.pnlSidebarFooter.Dock     = System.Windows.Forms.DockStyle.Bottom;
      this.pnlSidebarFooter.Name     = "pnlSidebarFooter";
      this.pnlSidebarFooter.Size     = new System.Drawing.Size(240, 30);

      this.lblVersion.AutoSize   = true;
      this.lblVersion.Font       = new System.Drawing.Font("Segoe UI", 7.5F);
      this.lblVersion.ForeColor  = System.Drawing.Color.FromArgb(90, 130, 185);
      this.lblVersion.Location   = new System.Drawing.Point(16, 8);
      this.lblVersion.Name       = "lblVersion";
      this.lblVersion.Text       = "v2.0  •  GCT © 2025";

      // ================================================================
      // MAIN AREA — right of sidebar
      // ================================================================
      this.pnlMain.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.pnlMain.Controls.Add(this.pnlContent);
      this.pnlMain.Controls.Add(this.pnlTopBar);
      this.pnlMain.Dock      = System.Windows.Forms.DockStyle.Fill;
      this.pnlMain.Name      = "pnlMain";
      this.pnlMain.TabIndex  = 1;

      // Top bar — shows current section title
      this.pnlTopBar.BackColor = System.Drawing.Color.White;
      this.pnlTopBar.Controls.Add(this.lblPageTitle);
      this.pnlTopBar.Dock     = System.Windows.Forms.DockStyle.Top;
      this.pnlTopBar.Name     = "pnlTopBar";
      this.pnlTopBar.Size     = new System.Drawing.Size(960, 48);
      this.pnlTopBar.TabIndex = 0;
      this.pnlTopBar.Paint   += new System.Windows.Forms.PaintEventHandler(this.pnlTopBar_Paint);

      this.lblPageTitle.Appearance.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
      this.lblPageTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(26, 40, 70);
      this.lblPageTitle.Appearance.Options.UseFont      = true;
      this.lblPageTitle.Appearance.Options.UseForeColor = true;
      this.lblPageTitle.Location  = new System.Drawing.Point(46, 12);   // shifted right — icon added at runtime
      this.lblPageTitle.Name      = "lblPageTitle";
      this.lblPageTitle.Text      = "Dashboard";

      // Content area — holds Dashboard panel (and legacy ToolStripPanel for ToolStrip compat)
      this.pnlContent.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
      this.pnlContent.Controls.Add(this.pnlDashboard);
      this.pnlContent.Controls.Add(this.MainToolStripPanel);
      this.pnlContent.Dock      = System.Windows.Forms.DockStyle.Fill;
      this.pnlContent.Name      = "pnlContent";
      this.pnlContent.TabIndex  = 1;

      // Legacy ToolStripPanel — kept hidden; HandleToolStrip() still works
      this.MainToolStripPanel.BackColor   = System.Drawing.Color.Transparent;
      this.MainToolStripPanel.Dock        = System.Windows.Forms.DockStyle.Right;
      this.MainToolStripPanel.Name        = "MainToolStripPanel";
      this.MainToolStripPanel.Orientation = System.Windows.Forms.Orientation.Vertical;
      this.MainToolStripPanel.RowMargin   = new System.Windows.Forms.Padding(0, 3, 0, 0);
      this.MainToolStripPanel.Size        = new System.Drawing.Size(0, 900);  // zero-width — hidden from view
      this.MainToolStripPanel.Visible     = false;

      // ================================================================
      // DASHBOARD — fills content area on startup
      // ================================================================
      this.pnlDashboard.AutoScroll = true;
      this.pnlDashboard.BackColor  = System.Drawing.Color.FromArgb(245, 246, 248);
      this.pnlDashboard.Dock       = System.Windows.Forms.DockStyle.Fill;
      this.pnlDashboard.Name       = "pnlDashboard";
      this.pnlDashboard.Padding    = new System.Windows.Forms.Padding(24, 20, 24, 20);
      this.pnlDashboard.TabIndex   = 0;

      // Welcome card (top of dashboard) — clean white header, no colored banner
      this.pnlWelcomeCard.BackColor = System.Drawing.Color.White;
      this.pnlWelcomeCard.Dock      = System.Windows.Forms.DockStyle.Top;
      this.pnlWelcomeCard.Controls.Add(this.lblWelcomeSub);
      this.pnlWelcomeCard.Controls.Add(this.lblWelcomeTitle);
      this.pnlWelcomeCard.Name      = "pnlWelcomeCard";
      this.pnlWelcomeCard.Padding   = new System.Windows.Forms.Padding(20, 14, 20, 14);
      this.pnlWelcomeCard.Size      = new System.Drawing.Size(960, 72);
      this.pnlWelcomeCard.Paint    += new System.Windows.Forms.PaintEventHandler(this.pnlWelcomeCard_Paint);

      this.lblWelcomeTitle.AutoSize  = true;
      this.lblWelcomeTitle.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
      this.lblWelcomeTitle.ForeColor = System.Drawing.Color.FromArgb(26, 32, 44);
      this.lblWelcomeTitle.Location  = new System.Drawing.Point(20, 12);
      this.lblWelcomeTitle.Name      = "lblWelcomeTitle";
      this.lblWelcomeTitle.Text      = "Gas Cylinder Management";

      this.lblWelcomeSub.AutoSize   = true;
      this.lblWelcomeSub.Font       = new System.Drawing.Font("Segoe UI", 9F);
      this.lblWelcomeSub.ForeColor  = System.Drawing.Color.FromArgb(100, 110, 130);
      this.lblWelcomeSub.Location   = new System.Drawing.Point(20, 40);
      this.lblWelcomeSub.Name       = "lblWelcomeSub";
      this.lblWelcomeSub.Text       = "RFID Tracking System  —  " + System.DateTime.Now.ToString("dddd, MMMM d, yyyy");

      // KPI row — populated in MainForm.cs BuildDashboard()
      this.pnlKpiRow.AutoSize     = true;
      this.pnlKpiRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
      this.pnlKpiRow.BackColor    = System.Drawing.Color.Transparent;
      this.pnlKpiRow.Dock         = System.Windows.Forms.DockStyle.Top;
      this.pnlKpiRow.Name         = "pnlKpiRow";
      this.pnlKpiRow.Padding      = new System.Windows.Forms.Padding(0, 16, 0, 0);
      this.pnlKpiRow.Size         = new System.Drawing.Size(960, 116);

      // Quick Actions area
      this.pnlActionsArea.BackColor = System.Drawing.Color.Transparent;
      this.pnlActionsArea.Controls.Add(this.pnlTileGrid);
      this.pnlActionsArea.Controls.Add(this.lblActionsTitle);
      this.pnlActionsArea.Dock      = System.Windows.Forms.DockStyle.Top;
      this.pnlActionsArea.Name      = "pnlActionsArea";
      this.pnlActionsArea.Padding   = new System.Windows.Forms.Padding(0, 16, 0, 0);
      this.pnlActionsArea.Size      = new System.Drawing.Size(960, 220);

      this.lblActionsTitle.AutoSize  = true;
      this.lblActionsTitle.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
      this.lblActionsTitle.ForeColor = System.Drawing.Color.FromArgb(50, 60, 80);
      this.lblActionsTitle.Location  = new System.Drawing.Point(0, 16);
      this.lblActionsTitle.Name      = "lblActionsTitle";
      this.lblActionsTitle.Text      = "Quick Actions";

      this.pnlTileGrid.BackColor    = System.Drawing.Color.Transparent;
      this.pnlTileGrid.Location     = new System.Drawing.Point(0, 40);
      this.pnlTileGrid.Name         = "pnlTileGrid";
      this.pnlTileGrid.Size         = new System.Drawing.Size(960, 170);

      // Add sub-panels in correct docking order
      // (bottom → top order for DockStyle.Top processing)
      this.pnlDashboard.Controls.Add(this.pnlActionsArea);
      this.pnlDashboard.Controls.Add(this.pnlKpiRow);
      this.pnlDashboard.Controls.Add(this.pnlWelcomeCard);

      // ================================================================
      // MainForm (XtraForm)
      // ================================================================
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor           = System.Drawing.Color.FromArgb(245, 246, 248);
      this.ClientSize          = new System.Drawing.Size(1240, 800);
      this.Controls.Add(this.pnlMain);
      this.Controls.Add(this.pnlSidebar);
      this.Controls.Add(this.generalMenuStrip);
      this.DoubleBuffered      = true;
      this.Font                = new System.Drawing.Font("Segoe UI", 9F);
      this.MainMenuStrip       = this.generalMenuStrip;
      this.MinimumSize         = new System.Drawing.Size(900, 600);
      this.Name                = "MainForm";
      this.Text                = "GCT – Gas Cylinder Management";
      this.WindowState         = System.Windows.Forms.FormWindowState.Maximized;
      this.Load               += new System.EventHandler(this.MainForm_Load);

      this.generalMenuStrip.ResumeLayout(false);
      this.generalMenuStrip.PerformLayout();
      this.pnlSidebar.ResumeLayout(false);
      this.pnlSidebarBrand.ResumeLayout(false);
      this.pnlSidebarFooter.ResumeLayout(false);
      this.pnlMain.ResumeLayout(false);
      this.pnlTopBar.ResumeLayout(false);
      this.pnlContent.ResumeLayout(false);
      this.pnlDashboard.ResumeLayout(false);
      this.pnlWelcomeCard.ResumeLayout(false);
      this.pnlActionsArea.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    // ── MenuStrip + all original items ───────────────────────────────────
    private System.Windows.Forms.MenuStrip                              generalMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem                      fileMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      exitMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      viewMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      dataToolbarMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      statisticToolbarMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      dataMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      manufacturersMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      fillersMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      sitesMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      bottleTypesMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      terminalsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      optionsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      terminalMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      terminalDateTimeMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      getAllTerminalsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      getConnectedTerminalsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      readMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataAllMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataIncommingMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataOutCommingMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataRejectingInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataRejectingOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataPaintingInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataPaintingOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataMaintenanceInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataMaintenanceOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataReplacementInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataReplacementOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataPressureTestMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showDataFillingMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      statisticsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsAllMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsIcommingMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsOutCommingMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsRejectingInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsRejectingOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsPaintingInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsPaintingOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsMaintenanceInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsMaintenanceOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsReplacementInMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsReplacementOutMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      showStatisticsPressureTestMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      programMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      programBottleMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      programmedBottlesMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      traceabilityMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      graphiqueMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      etatsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      bottlesEntitiesEtatsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      operationEtatsMenuItem;
    private System.Windows.Forms.ToolStripMenuItem                      operationsEtatsTodayMenuItem;
    // ── DevExpress + structural ──────────────────────────────────────────
    private DevExpress.LookAndFeel.DefaultLookAndFeel                   defaultLookAndFeel;
    private System.Windows.Forms.Panel                                  pnlSidebar;
    private System.Windows.Forms.Panel                                  pnlSidebarBrand;
    private System.Windows.Forms.Label                                  lblBrandTitle;
    private System.Windows.Forms.Label                                  lblBrandSub;
    private DevExpress.XtraBars.Navigation.AccordionControl             accordionControl;
    private System.Windows.Forms.Panel                                  pnlSidebarFooter;
    private System.Windows.Forms.Label                                  lblVersion;
    private System.Windows.Forms.Panel                                  pnlMain;
    private System.Windows.Forms.Panel                                  pnlTopBar;
    private DevExpress.XtraEditors.LabelControl                         lblPageTitle;
    private System.Windows.Forms.Panel                                  pnlContent;
    private System.Windows.Forms.Panel                                  pnlDashboard;
    private System.Windows.Forms.Panel                                  pnlWelcomeCard;
    private System.Windows.Forms.Label                                  lblWelcomeTitle;
    private System.Windows.Forms.Label                                  lblWelcomeSub;
    private System.Windows.Forms.Panel                                  pnlKpiRow;
    private System.Windows.Forms.Panel                                  pnlActionsArea;
    private System.Windows.Forms.Label                                  lblActionsTitle;
    private System.Windows.Forms.Panel                                  pnlTileGrid;
    private System.Windows.Forms.ToolStripPanel                         MainToolStripPanel;
  }
}
