using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using Hakim.GestionBouteille.Localization;
using Hakim.GestionBouteille.Shared;
using Hakim.GestionBouteille.Dialogs;
using Hakim.GestionBouteille.Dialogs.Test;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Services;
using DevExpress.XtraBars.Navigation;

namespace Hakim.GestionBouteille.Forms
{
  public partial class MainForm : DevExpress.XtraEditors.XtraForm
  {
    #region Fields

    // Legacy ToolStrip fields — kept for full backward compatibility
    ToolStrip DataToolsStrip      = new ToolStrip();
    ToolStrip StatisticsToolStrip = new ToolStrip();

    // Color palette — aligned with AppTheme design system
    static readonly Color NavyDark    = AppTheme.PrimaryDark;             // (30,42,58)
    static readonly Color NavyMid     = AppTheme.PrimaryMid;              // (42,60,82)
    static readonly Color NavyLight   = Color.FromArgb(42,  75, 140);     // sidebar active highlight
    static readonly Color CardBg      = AppTheme.Surface;                 // White
    static readonly Color ContentBg   = AppTheme.Background;              // (245,246,250)
    static readonly Color CardBorder  = AppTheme.BorderColor;             // (226,230,234)
    static readonly Color TextPrimary = AppTheme.TextPrimary;             // (26,32,44)

    // Sidebar active-item tracking
    DevExpress.XtraBars.Navigation.AccordionControlElement _activeNavItem = null;

    // Convenience accessor for the resource manager
    static string Res(string key) =>
      Properties.Resources.ResourceManager.GetString(key) ?? key;

    // Brand logo — loaded once, used in patent card
    private Image _brandLogo;

    // Session tracking & auto-logout
    private LoginForm _loginForm;
    private System.Windows.Forms.Timer _inactivityTimer;
    private bool _isAutoLogout;
    private const int INACTIVITY_LIMIT_MINUTES = 15;

    #endregion

    #region Constructor

    public MainForm(LoginForm loginForm = null)
    {
      _loginForm = loginForm;
      InitializeComponent();
      InitHeaderEnhancements();
      BuildSidebar();
      BuildKpiCards();
      BuildQuickActionTiles();
      BuildPatentCard();
      InitDataToolStrip();
      InitStatisticsToolStrip();
      Closing += new CancelEventHandler(MainForm_Closing);
      InitInactivityTimer();
    }

    #endregion

    #region Sidebar — AccordionControl

    private void BuildSidebar()
    {
      accordionControl.BeginUpdate();
      accordionControl.Elements.Clear();

      // ── Dashboard (top-level item) ────────────────────────────────────
      string dashText = Res("Nav_Dashboard");
      var elDash = NavItem("  " + dashText, null);
      elDash.Click += (s, e) => { lblPageTitle.Text = dashText; pnlDashboard.BringToFront(); };
      accordionControl.Elements.Add(elDash);

      // ── Administration (Admin only) ───────────────────────────────────
      if (SessionManager.IsAdmin || PermissionService.Has(PermissionCodes.ManageUsers)
                                 || PermissionService.Has(PermissionCodes.ManageRoles))
      {
        var grpAdmin = NavGroup(Res("Nav_Administration"));
        if (PermissionService.Has(PermissionCodes.ManageUsers))
        {
          var elUsers = NavItem("  " + Res("Nav_ManageUsers"), null);
          elUsers.Click += (s, e) =>
          {
            using (var frm = new UserManagementForm()) frm.ShowDialog(this);
          };
          grpAdmin.Elements.Add(elUsers);
        }
        if (PermissionService.Has(PermissionCodes.ManageRoles))
        {
          var elRoles = NavItem("  " + Res("Nav_ManageRoles"), null);
          elRoles.Click += (s, e) =>
          {
            using (var frm = new RoleManagementForm()) frm.ShowDialog(this);
          };
          grpAdmin.Elements.Add(elRoles);
        }
        if (SessionManager.IsAdmin)
        {
          var elAudit = NavItem("  " + Res("Nav_AuditLogs"), null);
          elAudit.Click += (s, e) =>
          {
            using (var frm = new AuditLogsForm()) frm.ShowDialog(this);
          };
          grpAdmin.Elements.Add(elAudit);

          var elSessions = NavItem("  " + Res("Nav_ActiveSessions"), null);
          elSessions.Click += (s, e) =>
          {
            SessionService.UpdateActivity(Auth.SessionManager.UserId);
            using (var frm = new ActiveSessionsForm()) frm.ShowDialog(this);
          };
          grpAdmin.Elements.Add(elSessions);
        }

        if (grpAdmin.Elements.Count > 0)
          accordionControl.Elements.Add(grpAdmin);
      }

      // ── Data Management ───────────────────────────────────────────────
      var grpData = NavGroup(Res("Nav_DataManagement"));
      if (PermissionService.Has(PermissionCodes.ViewManufacturers))
        grpData.Elements.Add(NavItem("  " + Res("Nav_Manufacturers"), manufacturersMenuItem_Click));
      if (PermissionService.Has(PermissionCodes.ViewFillers))
        grpData.Elements.Add(NavItem("  " + Res("Nav_Fillers"),       fillersMenuItem_Click));
      if (PermissionService.Has(PermissionCodes.ViewSites))
        grpData.Elements.Add(NavItem("  " + Res("Nav_Sites"),         sitesMenuItem_Click));
      if (PermissionService.Has(PermissionCodes.ViewBottleTypes))
        grpData.Elements.Add(NavItem("  " + Res("Nav_BottleTypes"),   bottleTypesMenuItem_Click));
      if (PermissionService.Has(PermissionCodes.ViewTerminals))
        grpData.Elements.Add(NavItem("  " + Res("Nav_Terminals"),     terminalsMenuItem_Click));
      if (PermissionService.Has(PermissionCodes.ViewOptions))
        grpData.Elements.Add(NavItem("  " + Res("Nav_Options"),       optionsMenuItem_Click));
      if (grpData.Elements.Count > 0)
        accordionControl.Elements.Add(grpData);

      // ── Terminal Operations ───────────────────────────────────────────
      if (PermissionService.Has(PermissionCodes.ViewTerminals))
      {
        var grpTerm = NavGroup(Res("Nav_TerminalsGroup"));
        grpTerm.Elements.Add(NavItem("  " + Res("Nav_TerminalDateTime"),  terminalDateTimeMenuItem_Click));
        grpTerm.Elements.Add(NavItem("  " + Res("Nav_GetAllTerminals"),   getAllTerminalsMenuItem_Click));
        grpTerm.Elements.Add(NavItem("  " + Res("Nav_ConnectedTerminals"), getConnectedTerminalsMenuItem_Click));
        accordionControl.Elements.Add(grpTerm);
      }

      // ── Reading / Operations ──────────────────────────────────────────
      if (PermissionService.Has(PermissionCodes.ViewReadingData))
      {
        var grpRead = NavGroup(Res("Nav_Reading"));
        grpRead.Elements.Add(NavItem("  " + Res("Nav_AllData"),                     showDataAllMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_Incomming,  showDataIncommingMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_Outcomming, showDataOutCommingMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_RejectingIn,    showDataRejectingInMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_RejectingOut,   showDataRejectingOutMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_PaintingIn,     showDataPaintingInMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_PaintingOut,    showDataPaintingOutMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_MaintenanceIn,  showDataMaintenanceInMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_MaintenanceOut, showDataMaintenanceOutMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_ReplacementIn,  showDataReplacementInMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_ReplacementOut, showDataReplacementOutMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_PressureTest,   showDataPressureTestMenuItem_Click));
        grpRead.Elements.Add(NavItem("  " + Properties.Resources.Operation_Filling,        showDataFillingMenuItem_Click));
        accordionControl.Elements.Add(grpRead);
      }

      // ── Statistics ────────────────────────────────────────────────────
      if (PermissionService.Has(PermissionCodes.AccessStatistics))
      {
        var grpStats = NavGroup(Res("Nav_Statistics"));
        grpStats.Elements.Add(NavItem("  " + Res("Nav_StatisticsChart"),                         showStatisticsChartMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Res("Nav_All"),                                    showStatisticsAllMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Res("Nav_Incoming"),                               showStatisticsIcommingMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Res("Nav_Outcoming"),                              showStatisticsOutCommingMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_RejectingIn,        showStatisticsRejectingInMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_RejectingOut,       showStatisticsRejectingOutMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_PaintingIn,         showStatisticsPaintingInMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_PaintingOut,        showStatisticsPaintingOutMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_MaintenanceIn,      showStatisticsMaintenanceInMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_MaintenanceOut,     showStatisticsMaintenanceOutMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_ReplacementIn,      showStatisticsReplacementInMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_ReplacementOut,     showStatisticsReplacementOutMenuItem_Click));
        grpStats.Elements.Add(NavItem("  " + Properties.Resources.Operation_PressureTest,       showStatisticsPressureTestMenuItem_Click));
        accordionControl.Elements.Add(grpStats);
      }

      // ── Program ───────────────────────────────────────────────────────
      if (PermissionService.Has(PermissionCodes.ProgramBottles))
      {
        var grpProg = NavGroup(Res("Nav_Program"));
        grpProg.Elements.Add(NavItem("  " + Res("Nav_ProgramBottle"),     programBottleMenuItem_Click));
        grpProg.Elements.Add(NavItem("  " + Res("Nav_ProgrammedBottles"), programmedBottlesMenuItem_Click));
        accordionControl.Elements.Add(grpProg);
      }

      // ── Reports & Traceability ────────────────────────────────────────
      if (PermissionService.Has(PermissionCodes.AccessReports))
      {
        var grpRep = NavGroup(Res("Nav_ReportsGroup"));
        grpRep.Elements.Add(NavItem("  " + Res("Nav_BottleHistory"),       etatsBottlesMenuItem_Click));
        grpRep.Elements.Add(NavItem("  " + Res("Nav_SingleBottle"),        operationEtatsMenuItem_Click));
        grpRep.Elements.Add(NavItem("  " + Res("Nav_TodaysOperations"),    operationsEtatsTodayMenuItem_Click));
        grpRep.Elements.Add(NavItem("  " + Res("Nav_TraceabilityGraphic"), graphiqueMenuItem_Click));
        accordionControl.Elements.Add(grpRep);
      }

      // ── Exit ─────────────────────────────────────────────────────────
      var elExit = NavItem("  " + Res("Nav_Exit"), exitMenuItem_Click);
      accordionControl.Elements.Add(elExit);

      accordionControl.EndUpdate();
    }

    private AccordionControlElement NavGroup(string text)
    {
      return new AccordionControlElement
      {
        Text     = text,
        Style    = ElementStyle.Group,
        Expanded = false,
      };
    }

    private AccordionControlElement NavItem(string text, EventHandler onClick)
    {
      var el = new AccordionControlElement
      {
        Text  = text,
        Style = ElementStyle.Item,
      };
      if (onClick != null)
        el.Click += onClick;
      return el;
    }

    /// <summary>
    /// Loads the company logo, wires it into the sidebar brand area, adds the gas-pump
    /// icon to the top bar, and places a domain icon beside the welcome card title.
    /// Runs once after InitializeComponent().
    /// </summary>
    private void InitHeaderEnhancements()
    {
      // ── 1. Top bar: gas-pump icon (Segoe MDL2 Assets) ─────────────────
      var lblTopIcon = new Label
      {
        Text      = "\uF592",                     // MDL2 "GasStation" glyph
        Font      = new Font("Segoe MDL2 Assets", 15F),
        ForeColor = Color.FromArgb(0, 114, 198),
        AutoSize  = false,
        Size      = new Size(28, 28),
        Location  = new Point(14, 10),
        TextAlign = ContentAlignment.MiddleCenter,
        Name      = "lblTopBarGasIcon",
      };
      pnlTopBar.Controls.Add(lblTopIcon);
      lblTopIcon.BringToFront();
      lblPageTitle.Location = new Point(46, 12);

      // ── 2. Sidebar brand: white background so the logo PNG is clean ────
      pnlSidebarBrand.BackColor = Color.White;
      // Thin separator between the white brand strip and the dark nav below
      pnlSidebarBrand.Paint += (s, pe) =>
      {
        var p = (Panel)s;
        using (var pen = new Pen(Color.FromArgb(210, 218, 230)))
          pe.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
      };

      // Company logo — PictureBox, Zoom so aspect ratio is preserved
      var pbLogo = new PictureBox
      {
        SizeMode  = PictureBoxSizeMode.Zoom,
        Size      = new Size(46, 46),
        Location  = new Point(8, 10),
        BackColor = Color.White,
        Name      = "pbCompanyLogo",
      };
      // Load from Resources\logo.png beside the executable (copied by build)
      try
      {
        var logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png");
        if (File.Exists(logoPath))
          pbLogo.Image = Image.FromStream(
            new MemoryStream(File.ReadAllBytes(logoPath)));  // load into memory → no file lock
      }
      catch { /* non-critical — PictureBox stays blank if file is missing */ }

      pnlSidebarBrand.Controls.Add(pbLogo);
      pbLogo.BringToFront();

      // Brand text labels — switch to dark colors now that background is white
      lblBrandTitle.ForeColor = Color.FromArgb(22, 45, 88);
      lblBrandTitle.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
      lblBrandTitle.Location  = new Point(60, 8);

      lblBrandSub.ForeColor   = Color.FromArgb(80, 100, 135);
      lblBrandSub.Location    = new Point(60, 32);

      // ── 3. Welcome card: gas-pump icon to the left of the title ────────
      var lblWcIcon = new Label
      {
        Text      = "\uF592",
        Font      = new Font("Segoe MDL2 Assets", 16F),
        ForeColor = Color.FromArgb(0, 114, 198),
        AutoSize  = false,
        Size      = new Size(26, 26),
        Location  = new Point(20, 14),
        TextAlign = ContentAlignment.MiddleCenter,
        Name      = "lblWelcomeGasIcon",
      };
      pnlWelcomeCard.Controls.Add(lblWcIcon);
      lblWcIcon.BringToFront();
      // Shift title text right to give the icon room
      lblWelcomeTitle.Location = new Point(50, 12);
    }

    private void accordionControl_ElementClick(object sender, ElementClickEventArgs e)
    {
      if (e.Element == null || e.Element.Style != ElementStyle.Item) return;

      SessionService.UpdateActivity(Auth.SessionManager.UserId);

      // Clear previous active highlight
      if (_activeNavItem != null)
      {
        _activeNavItem.Appearance.Normal.BackColor = Color.Empty;
        _activeNavItem.Appearance.Normal.ForeColor = Color.Empty;
        _activeNavItem.Appearance.Normal.Options.UseBackColor = false;
        _activeNavItem.Appearance.Normal.Options.UseForeColor = false;
      }
      // Apply new active highlight — brighter blue + white text
      _activeNavItem = e.Element;
      _activeNavItem.Appearance.Normal.BackColor = Color.FromArgb(42, 75, 140);
      _activeNavItem.Appearance.Normal.ForeColor = Color.White;
      _activeNavItem.Appearance.Normal.Options.UseBackColor = true;
      _activeNavItem.Appearance.Normal.Options.UseForeColor = true;

      lblPageTitle.Text = e.Element.Text.Trim();
    }

    #endregion

    #region Dashboard — KPI Cards

    private void BuildKpiCards()
    {
      var kpis = new[]
      {
        // id, translated label, accent, icon
        new { Id = "kpi_total",       Title = Res("Dashboard_TotalBottles"),  Value = "—", Accent = AppTheme.Accent,  Icon = "\uF593" },
        new { Id = "kpi_scans",       Title = Res("Dashboard_TodaysScans"),   Value = "—", Accent = AppTheme.Success, Icon = "\uE8A7" },
        new { Id = "kpi_maintenance", Title = Res("Dashboard_InMaintenance"), Value = "—", Accent = AppTheme.Warning, Icon = "\uE90F" },
      };

      int x = 0;
      foreach (var k in kpis)
      {
        var card = MakeKpiCard(k.Id, k.Title, k.Value, k.Accent, k.Icon);
        card.Location = new Point(x, 0);
        pnlKpiRow.Controls.Add(card);
        x += card.Width + 12;
      }
    }

    private Panel MakeKpiCard(string id, string title, string value, Color accent, string iconChar)
    {
      const int W = 200, H = 92;
      var card = new Panel
      {
        BackColor = CardBg,
        Size      = new Size(W, H),
        Tag       = id,
      };
      // Left accent bar + border
      card.Paint += (s, e) =>
      {
        var pnl = (Panel)s;
        e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, 4, pnl.Height);
        using (var pen = new Pen(CardBorder))
          e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
      };

      // Domain icon — top-right, muted accent color
      var lblIcon = new Label
      {
        Text      = iconChar,
        Font      = new Font("Segoe MDL2 Assets", 15F),
        ForeColor = Color.FromArgb(
          (int)(accent.R * 0.55 + 255 * 0.45),
          (int)(accent.G * 0.55 + 255 * 0.45),
          (int)(accent.B * 0.55 + 255 * 0.45)),  // washed-out version of accent
        AutoSize  = false,
        Size      = new Size(28, 28),
        Location  = new Point(W - 34, 6),
        TextAlign = ContentAlignment.MiddleCenter,
      };

      // Large KPI value — Name uses the stable id, not the translated title
      var lblVal = new Label
      {
        Text      = value,
        Font      = new Font("Segoe UI", 22F, FontStyle.Bold),
        ForeColor = TextPrimary,
        AutoSize  = true,
        Location  = new Point(18, 6),
        Name      = "kpiVal_" + id,
      };

      // Title label below value
      var lblLbl = new Label
      {
        Text      = title,
        Font      = new Font("Segoe UI", 8.5F),
        ForeColor = Color.FromArgb(100, 110, 130),
        AutoSize  = true,
        Location  = new Point(18, 58),
      };

      card.Controls.Add(lblIcon);
      card.Controls.Add(lblVal);
      card.Controls.Add(lblLbl);
      return card;
    }

    /// <summary>Updates the three KPI card values on the dashboard.</summary>
    public void RefreshKpis(int total, int todayScans, int inMaintenance)
    {
      UpdateKpi("kpi_total",       total);
      UpdateKpi("kpi_scans",       todayScans);
      UpdateKpi("kpi_maintenance", inMaintenance);
    }

    /// <summary>
    /// Loads live counts from the database and pushes them to the KPI cards.
    /// Runs on a background thread so it never blocks the UI.
    /// </summary>
    private void RefreshDashboard()
    {
      System.Threading.ThreadPool.QueueUserWorkItem(_ =>
      {
        int total       = StatisticsService.GetTotalBottles();
        int circulation = StatisticsService.GetCirculationCount();
        int maintenance = StatisticsService.GetMaintenanceCount();

        // Marshal back to the UI thread
        if (IsHandleCreated)
          BeginInvoke(new Action(() => RefreshKpis(total, circulation, maintenance)));
      });
    }

    private void UpdateKpi(string title, int value)
    {
      var found = pnlKpiRow.Controls.Find("kpiVal_" + title, true);
      if (found.Length > 0) found[0].Text = value.ToString();
    }

    #endregion

    #region Dashboard — Quick Action Tiles

    private void BuildQuickActionTiles()
    {
      // (label, accent color, MDL2 icon char, click handler)
      var tiles = new (string Text, Color Accent, string Icon, EventHandler Handler)[]
      {
        (Res("Tile_Entry"),         AppTheme.Accent,   "\uE8B5", showDataIncommingMenuItem_Click),
        (Res("Tile_Exit"),          AppTheme.Accent,   "\uE8B6", showDataOutCommingMenuItem_Click),
        (Res("Tile_Filling"),       AppTheme.Success,  "\uE7F4", showDataFillingMenuItem_Click),
        (Res("Tile_Maintenance"),   AppTheme.Danger,   "\uE90F", showDataMaintenanceInMenuItem_Click),
        (Res("Tile_Painting"),      AppTheme.Warning,  "\uE70F", showDataPaintingInMenuItem_Click),
        (Res("Tile_Replacement"),   AppTheme.Accent,   "\uE8AB", showDataReplacementInMenuItem_Click),
        (Res("Tile_Rejection"),     AppTheme.Danger,   "\uE711", showDataRejectingInMenuItem_Click),
        (Res("Tile_PressureTest"),  AppTheme.Warning,  "\uEC92", showDataPressureTestMenuItem_Click),
        (Res("Tile_Statistics"),    AppTheme.Accent,   "\uE9D2", showStatisticsAllMenuItem_Click),
        (Res("Tile_Traceability"),  AppTheme.Accent,   "\uEADF", graphiqueMenuItem_Click),
        (Res("Tile_ProgramBottle"), AppTheme.Info,     "\uEA37", programBottleMenuItem_Click),
        (Res("Tile_Reports"),       AppTheme.Info,     "\uE8A1", etatsBottlesMenuItem_Click),
      };

      int col = 0, row = 0;
      const int TW = 130, TH = 78, GAP = 10;

      foreach (var t in tiles)
      {
        var tile = MakeTile(t.Text, t.Accent, t.Icon);
        tile.Location = new Point(col * (TW + GAP), row * (TH + GAP));
        tile.Click   += t.Handler;
        foreach (Control c in tile.Controls) c.Click += t.Handler;
        pnlTileGrid.Controls.Add(tile);
        col++;
        if (col >= 6) { col = 0; row++; }
      }
    }

    private Panel MakeTile(string text, Color accent, string iconChar)
    {
      const int TW = 130, TH = 78;
      var tile = new Panel
      {
        BackColor = Color.White,
        Size      = new Size(TW, TH),
        Cursor    = Cursors.Hand,
        Tag       = accent,
      };
      // 3px left accent bar + 1px border
      tile.Paint += (s, e) =>
      {
        var pnl = (Panel)s;
        e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, 3, pnl.Height);
        using (var pen = new Pen(CardBorder))
          e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
      };

      // Icon — Segoe MDL2 Assets, colored, upper half
      var lblIcon = new Label
      {
        Text      = iconChar,
        Font      = new Font("Segoe MDL2 Assets", 16F),
        ForeColor = accent,
        AutoSize  = false,
        Size      = new Size(TW - 4, 36),
        Location  = new Point(4, 5),
        TextAlign = ContentAlignment.BottomCenter,
      };

      // Label — below icon
      var lblText = new Label
      {
        Text      = text,
        Font      = new Font("Segoe UI", 8F, FontStyle.Bold),
        ForeColor = Color.FromArgb(40, 50, 70),
        AutoSize  = false,
        Size      = new Size(TW - 4, 26),
        Location  = new Point(4, 44),
        TextAlign = ContentAlignment.TopCenter,
      };

      Color hoverBg = Color.FromArgb(244, 247, 252);
      Action<bool> hover = on =>
      {
        tile.BackColor = on ? hoverBg : Color.White;
        tile.Invalidate();
      };
      tile.MouseEnter    += (s, e) => hover(true);
      tile.MouseLeave    += (s, e) => hover(false);
      lblIcon.MouseEnter += (s, e) => hover(true);
      lblIcon.MouseLeave += (s, e) => hover(false);
      lblText.MouseEnter += (s, e) => hover(true);
      lblText.MouseLeave += (s, e) => hover(false);

      tile.Controls.Add(lblIcon);
      tile.Controls.Add(lblText);
      return tile;
    }

    #endregion

    #region Separator line painters

    private void pnlTopBar_Paint(object sender, PaintEventArgs e)
    {
      var p = (Panel)sender;
      using (var pen = new Pen(Color.FromArgb(218, 222, 232)))
        e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
    }

    private void pnlWelcomeCard_Paint(object sender, PaintEventArgs e)
    {
      var p = (Panel)sender;
      using (var pen = new Pen(CardBorder))
        e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
    }

    #endregion

    #region MenuStrip handlers (ALL preserved — called from accordion too)

    private void exitMenuItem_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void manufacturersMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Manufacturers", "Opened Manufacturers");
      new Dialogs.Fabricants().ShowDialog(this);
    }

    private void fillersMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Fillers", "Opened Fillers");
      new Dialogs.Emplisseurs().ShowDialog(this);
    }

    private void bottleTypesMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "BottleTypes", "Opened Bottle Types");
      new Dialogs.TypesBouteilles().ShowDialog(this);
    }

    private void sitesMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Sites", "Opened Sites");
      new Dialogs.Sites().ShowDialog(this);
    }

    private void optionsMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Options", "Opened Options");
      new Dialogs.Options().ShowDialog(this);
    }

    private void programmedBottlesMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Program", "Viewed Programmed Bottles");
      new Dialogs.Bouteilles().ShowDialog(this);
    }

    private void terminalsMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Terminals", "Opened Terminals");
      new Dialogs.Terminaux().ShowDialog(this);
    }

    private void etatsBottlesMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Reports", "Opened Bottle History report");
      new BottlesHistory().ShowDialog(this);
    }

    private void operationEtatsMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Reports", "Opened Single Bottle report");
      new BottleHistory().ShowDialog(this);
    }

    private void operationsEtatsTodayMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Reports", "Opened Today's Operations report");
      new BottlesHistoryToday().ShowDialog(this);
    }


    private void terminalDateTimeMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Terminals", "Opened Terminal Date/Time");
      new Hakim.Network.Dialogs.TerminalDateTime(
        Configurations.ClientServerHost, Configurations.ClientServerPort).Show(this);
    }

    private void getAllTerminalsMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Terminals", "Viewed All Terminals");
      new Hakim.Network.Dialogs.GetAllTerminals(
        Configurations.ClientServerHost, Configurations.ClientServerPort).Show(this);
    }

    private void getConnectedTerminalsMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Terminals", "Viewed Connected Terminals");
      new Hakim.Network.Dialogs.GetConnectedTerminals(
        Configurations.ClientServerHost, Configurations.ClientServerPort).Show(this);
    }

    private void showDataAllMenuItem_Click(object sender, EventArgs e)       { AuditService.Log("VIEW", "Reading", "Viewed All Data"); new BottlesForm().Show(this); }
    private void showDataIncommingMenuItem_Click(object sender, EventArgs e)  { AuditService.Log("VIEW", "Reading", "Viewed Incoming"); new BottleForm((ushort)UserTerminalCommands.ScanModeInComming).Show(this); }
    private void showDataOutCommingMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Reading", "Viewed Outcoming"); new BottleForm((ushort)UserTerminalCommands.ScanModeOutComming).Show(this); }
    private void showDataRejectingInMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Reading", "Viewed Rejecting In"); new BottleForm((ushort)UserTerminalCommands.ScanModeRejectingIn).Show(this); }
    private void showDataRejectingOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Reading", "Viewed Rejecting Out"); new BottleForm((ushort)UserTerminalCommands.ScanModeRejectingOut).Show(this); }
    private void showDataPaintingInMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Reading", "Viewed Painting In"); new BottleForm((ushort)UserTerminalCommands.ScanModePaintingIn).Show(this); }
    private void showDataPaintingOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Reading", "Viewed Painting Out"); new BottleForm((ushort)UserTerminalCommands.ScanModePaintingOut).Show(this); }
    private void showDataMaintenanceInMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Reading", "Viewed Maintenance In"); new BottleForm((ushort)UserTerminalCommands.ScanModeMaintenanceIn).Show(this); }
    private void showDataMaintenanceOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Reading", "Viewed Maintenance Out"); new BottleForm((ushort)UserTerminalCommands.ScanModeMaintenanceOut).Show(this); }
    private void showDataReplacementInMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Reading", "Viewed Replacement In"); new BottleForm((ushort)UserTerminalCommands.ScanModeReplacementIn).Show(this); }
    private void showDataReplacementOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Reading", "Viewed Replacement Out"); new BottleForm((ushort)UserTerminalCommands.ScanModeReplacementOut).Show(this); }
    private void showDataPressureTestMenuItem_Click(object sender, EventArgs e)  { AuditService.Log("VIEW", "Reading", "Viewed Pressure Test"); new BottleForm((ushort)UserTerminalCommands.ScanModePressureTest).Show(this); }
    private void showDataFillingMenuItem_Click(object sender, EventArgs e)       { AuditService.Log("VIEW", "Reading", "Viewed Filling"); new BottleForm((ushort)UserTerminalCommands.ScanModeFilling).Show(this); }

    private void showStatisticsChartMenuItem_Click(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Statistics", "Opened Statistics Charts");
      using (var frm = new StatisticsChartForm()) frm.ShowDialog(this);
    }

    private void showStatisticsAllMenuItem_Click(object sender, EventArgs e)           { AuditService.Log("VIEW", "Statistics", "Opened Statistics - All"); ShowStatisticForm(0, 0); }
    private void showStatisticsIcommingMenuItem_Click(object sender, EventArgs e)      { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Incoming"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeInComming); }
    private void showStatisticsOutCommingMenuItem_Click(object sender, EventArgs e)    { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Outcoming"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeOutComming); }
    private void showStatisticsRejectingInMenuItem_Click(object sender, EventArgs e)   { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Rejecting In"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeRejectingIn); }
    private void showStatisticsRejectingOutMenuItem_Click(object sender, EventArgs e)  { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Rejecting Out"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeRejectingOut); }
    private void showStatisticsPaintingInMenuItem_Click(object sender, EventArgs e)    { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Painting In"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModePaintingIn); }
    private void showStatisticsPaintingOutMenuItem_Click(object sender, EventArgs e)   { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Painting Out"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModePaintingOut); }
    private void showStatisticsMaintenanceInMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Maintenance In"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeMaintenanceIn); }
    private void showStatisticsMaintenanceOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Statistics", "Opened Statistics - Maintenance Out"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeMaintenanceOut); }
    private void showStatisticsReplacementInMenuItem_Click(object sender, EventArgs e) { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Replacement In"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeReplacementIn); }
    private void showStatisticsReplacementOutMenuItem_Click(object sender, EventArgs e){ AuditService.Log("VIEW", "Statistics", "Opened Statistics - Replacement Out"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModeReplacementOut); }
    private void showStatisticsPressureTestMenuItem_Click(object sender, EventArgs e)  { AuditService.Log("VIEW", "Statistics", "Opened Statistics - Pressure Test"); ShowStatisticForm(0, (ushort)UserTerminalCommands.ScanModePressureTest); }

    private void programBottleMenuItem_Click(object sender, EventArgs e)  { AuditService.Log("VIEW", "Program", "Opened Program Bottle"); new ProgramChip().ShowDialog(this); }
    private void graphiqueMenuItem_Click(object sender, EventArgs e)       { AuditService.Log("VIEW", "Reports", "Opened Traceability Graphic"); ShowGeneralStatisticForm(0, 0); }

    void ShowStatisticForm(byte type, ushort command)       { new Statistic(type, command, true).ShowDialog(this); }
    void ShowGeneralStatisticForm(byte type, ushort command){ new GeneralStatistics(type, command, true).ShowDialog(this); }

    #endregion

    #region Dashboard — Patent Card

    private void BuildPatentCard()
    {
      // Load brand logo once (same file used by sidebar)
      try
      {
        var logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png");
        if (File.Exists(logoPath))
          _brandLogo = Image.FromStream(new MemoryStream(File.ReadAllBytes(logoPath)));
      }
      catch { /* non-critical */ }

      var card = new Panel
      {
        Name      = "pnlPatentCard",
        Dock      = DockStyle.Bottom,
        Height    = 150,
        BackColor = Color.White,
      };

        card.Paint += PatentCard_Paint;
      // Add to pnlContent (parent of pnlDashboard), not to pnlDashboard itself.
      // pnlDashboard has AutoScroll=true — anything docked inside it can scroll off screen.
      // By docking to pnlContent instead, the card is permanently pinned to the bottom
      // of the visible area while pnlDashboard fills and scrolls above it.
      pnlContent.Controls.Add(card);
    }

    private void PatentCard_Paint(object sender, PaintEventArgs e)
    {
      var card = (Panel)sender;
      var g    = e.Graphics;
      g.SmoothingMode     = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
      g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

      int w = card.Width;
      int h = card.Height;

      // ── Background ───────────────────────────────────────────────────────
      using (var b = new SolidBrush(Color.White))
        g.FillRectangle(b, 0, 0, w, h);

      // ── Top hairline separator (divides card from dashboard above) ────────
      using (var pen = new Pen(Color.FromArgb(220, 226, 234), 1f))
        g.DrawLine(pen, 0, 0, w, 0);

      // ── 3 px blue accent strip at very top ───────────────────────────────
      using (var b = new SolidBrush(Color.FromArgb(0, 114, 198)))
        g.FillRectangle(b, 0, 0, w, 3);

      // ── Layout constants ─────────────────────────────────────────────────
      const int leftZoneW  = 116;   // logo column width
      const int sepX       = leftZoneW + 1;
      const int rightX     = sepX + 14;  // text starts here
      const int topY       = 12;    // inside card body (below accent strip)

      // ── Left zone: logo or monogram ───────────────────────────────────────
      const int logoSize = 48;
      int logoX = (leftZoneW - logoSize) / 2;
      int logoY = topY + 6;

      if (_brandLogo != null)
      {
        // Circular clip
        var logoRect = new Rectangle(logoX, logoY, logoSize, logoSize);
        using (var path = new System.Drawing.Drawing2D.GraphicsPath())
        {
          path.AddEllipse(logoRect);
          g.SetClip(path);
          g.DrawImage(_brandLogo, logoRect);
          g.ResetClip();
        }
        // Subtle circle rim
        using (var pen = new Pen(Color.FromArgb(210, 220, 235), 1.2f))
          g.DrawEllipse(pen, logoRect);
      }
      else
      {
        // Fallback: monogram "HT" in a soft blue circle
        var logoRect = new Rectangle(logoX, logoY, logoSize, logoSize);
        using (var b = new SolidBrush(Color.FromArgb(225, 237, 252)))
          g.FillEllipse(b, logoRect);
        using (var pen = new Pen(Color.FromArgb(180, 210, 240), 1.2f))
          g.DrawEllipse(pen, logoRect);
        using (var f = new Font("Segoe UI", 15F, FontStyle.Bold))
        using (var b = new SolidBrush(Color.FromArgb(0, 114, 198)))
        {
          var sf = new StringFormat
          {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
          };
          g.DrawString("HT", f, b, new RectangleF(logoRect.X, logoRect.Y, logoRect.Width, logoRect.Height), sf);
        }
      }

      // Company name beneath logo, left-column centered
      using (var f = new Font("Segoe UI", 7.5F, FontStyle.Regular))
      using (var b = new SolidBrush(Color.FromArgb(140, 150, 165)))
      {
        var sf = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString("Hakim Technologie", f, b,
          new RectangleF(0, logoY + logoSize + 5, leftZoneW, 14), sf);
      }

      // ── Vertical separator ────────────────────────────────────────────────
      using (var pen = new Pen(Color.FromArgb(220, 226, 235), 1f))
        g.DrawLine(pen, sepX, topY, sepX, h - 16);

      // ── Right zone: title + rule + description + copyright ────────────────
      int textW = w - rightX - 20;
      float cy  = topY + 2f;

      // Title
      using (var f = new Font("Segoe UI", 11F, FontStyle.Bold))
      using (var b = new SolidBrush(Color.FromArgb(22, 36, 66)))
      {
        g.DrawString(Res("Patent_Title"),
          f, b, new RectangleF(rightX, cy, textW, 22f));
      }

      cy += 24f;

      // Partial underline accent (left-pinned, under title only)
      using (var pen = new Pen(Color.FromArgb(0, 114, 198), 2f))
        g.DrawLine(pen, rightX, cy, rightX + 56f, cy);

      cy += 10f;

      // Description
      string desc = Res("Patent_Description");

      using (var f = new Font("Segoe UI", 9F))
      using (var b = new SolidBrush(Color.FromArgb(100, 110, 125)))
      {
        var sf = new StringFormat
        {
          Alignment     = StringAlignment.Near,
          LineAlignment = StringAlignment.Near,
          Trimming      = StringTrimming.Word,
        };
        g.DrawString(desc, f, b, new RectangleF(rightX, cy, textW, 44f), sf);
      }

      cy += 50f;

      // Copyright — right-aligned within the right zone
      using (var f = new Font("Segoe UI", 8F, FontStyle.Italic))
      using (var b = new SolidBrush(Color.FromArgb(175, 182, 195)))
      {
        var sf = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString(Res("Patent_Copyright"),
          f, b, new RectangleF(rightX, cy, textW, 14f), sf);
      }
    }

    #endregion

    #region ToolStrip (legacy — kept for View > Data toolbar / Statistic toolbar menu items)

    private void InitDataToolStrip()
    {
      InitToolStrip(DataToolsStrip, Properties.Resources.ToolStrips_Data, DataToolStripButton_Click);
    }

    private void InitStatisticsToolStrip()
    {
      InitToolStrip(StatisticsToolStrip, Properties.Resources.ToolStrips_Statistics, StatisticsToolStripButton_Click);
    }

    private void InitToolStrip(ToolStrip toolStrip, string labeltext, EventHandler onClick)
    {
      toolStrip.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
      ToolStripLabel label  = new ToolStripLabel(labeltext);
      label.Font = new Font(label.Font, FontStyle.Bold);
      toolStrip.Items.Add(label);
      toolStrip.LayoutStyle = ToolStripLayoutStyle.Table;
      foreach (KeyValuePair<ushort, string> kvp in App.OperationList(false))
      {
        ToolStripButton item = new ToolStripButton();
        item.Text      = kvp.Value;
        item.Tag       = kvp.Key;
        item.TextAlign = ContentAlignment.MiddleLeft;
        item.Click    += onClick;
        toolStrip.Items.Add(item);
        if (item.Text == "") toolStrip.Items.Remove(item);
      }
    }

    private void DataToolStripButton_Click(object sender, EventArgs e)
    {
      ToolStripItem item = sender as ToolStripItem;
      if (item != null) new BottleForm(item.Tag != null ? (ushort)item.Tag : (ushort)0).Show(this);
    }

    private void StatisticsToolStripButton_Click(object sender, EventArgs e)
    {
      ToolStripItem item = sender as ToolStripItem;
      if (item != null) new Statistic(item.Tag != null ? (ushort)item.Tag : (ushort)0).Show(this);
    }

    private void dataToolbarMenuItem_CheckedChanged(object sender, EventArgs e)
    {
      HandleToolStrip(DataToolsStrip, dataToolbarMenuItem.Checked);
    }

    private void statisticToolbarMenuItem_CheckedChanged(object sender, EventArgs e)
    {
      HandleToolStrip(StatisticsToolStrip, statisticToolbarMenuItem.Checked);
    }

    void HandleToolStrip(ToolStrip toolStrip, bool add)
    {
      if (add)
      {
        MainToolStripPanel.Controls.Add(toolStrip);
        toolStrip.Visible = true;
      }
      else
      {
        MainToolStripPanel.Controls.Remove(toolStrip);
        toolStrip.Visible = false;
      }
    }

    #endregion

    #region Form events

    private void MainForm_Load(object sender, EventArgs e)
    {
      HandleToolStrip(DataToolsStrip, true);
      HandleToolStrip(StatisticsToolStrip, true);

      // Set localised operation names (same as original)
      showDataIncommingMenuItem.Text   = Properties.Resources.Operation_Incomming;
      showDataOutCommingMenuItem.Text  = Properties.Resources.Operation_Outcomming;
      showDataRejectingInMenuItem.Text = Properties.Resources.Operation_RejectingIn;
      showDataRejectingOutMenuItem.Text= Properties.Resources.Operation_RejectingOut;
      showDataPaintingInMenuItem.Text  = Properties.Resources.Operation_PaintingIn;
      showDataPaintingOutMenuItem.Text = Properties.Resources.Operation_PaintingOut;
      showDataMaintenanceInMenuItem.Text  = Properties.Resources.Operation_MaintenanceIn;
      showDataMaintenanceOutMenuItem.Text = Properties.Resources.Operation_MaintenanceOut;
      showDataReplacementInMenuItem.Text  = Properties.Resources.Operation_ReplacementIn;
      showDataReplacementOutMenuItem.Text = Properties.Resources.Operation_ReplacementOut;
      showDataPressureTestMenuItem.Text   = Properties.Resources.Operation_PressureTest;
      showDataFillingMenuItem.Text        = Properties.Resources.Operation_Filling;

      // Translate hidden etats (reports) menu items
      bottlesEntitiesEtatsMenuItem.Text  = Res("Nav_BottleHistory");
      operationEtatsMenuItem.Text        = Res("Nav_SingleBottle");
      operationsEtatsTodayMenuItem.Text  = Res("Nav_TodaysOperations");

      // Translate dashboard static labels
      lblWelcomeTitle.Text  = Res("Login_Title");
      lblActionsTitle.Text  = Res("Dashboard_QuickActions");

      RefreshDashboard();
    }

    // ── Inactivity timer ──────────────────────────────────────────────────

    private void InitInactivityTimer()
    {
      _inactivityTimer          = new System.Windows.Forms.Timer();
      _inactivityTimer.Interval = 15_000; // check every 15 seconds
      _inactivityTimer.Tick    += InactivityTimer_Tick;
      _inactivityTimer.Start();
    }

    private void InactivityTimer_Tick(object sender, EventArgs e)
    {
      if (!Auth.SessionManager.IsAuthenticated) return;

      // If an admin ended this session, log out immediately
      if (!SessionService.IsSessionActive(Auth.SessionManager.UserId))
      {
        ForceLogout("Session terminée par un administrateur.", "FORCE_LOGOUT");
        return;
      }

      DateTime last = SessionService.GetLastActivity(Auth.SessionManager.UserId);
      if ((DateTime.Now - last).TotalMinutes >= INACTIVITY_LIMIT_MINUTES)
        ForceLogout("Déconnexion automatique pour inactivité (15 min).");
    }

    private void ForceLogout(string reason, string auditAction = "AUTO_LOGOUT")
    {
      _isAutoLogout = true;
      _inactivityTimer.Stop();

      SessionService.EndSession(Auth.SessionManager.UserId);
      AuditService.Log(auditAction, "Auth", reason);
      Auth.SessionManager.Clear();

      if (auditAction == "FORCE_LOGOUT")
      {
        MessageBox.Show(
          Properties.Resources.ResourceManager.GetString("ForceLogout_Message") ?? "An administrator has terminated your session.",
          Properties.Resources.ResourceManager.GetString("ForceLogout_Title")   ?? "Session Terminated",
          MessageBoxButtons.OK,
          MessageBoxIcon.Warning);
      }

      if (_loginForm != null)
      {
        _loginForm.ResetForReLogin();
        _loginForm.Show();
      }

      this.Close();
    }

    // Reading group is index 3 in accordion (0=Dashboard,1=Data,2=Terminals,3=Reading)
    private void UpdateNavItemText(int grpRead, int idx, string text)
    {
      try
      {
        // grpRead=1 means "READING" group which is at Elements index 3
        var readGroup = accordionControl.Elements[3];
        if (idx < readGroup.Elements.Count)
          readGroup.Elements[idx].Text = "  " + text;
      }
      catch { /* non-critical */ }
    }

    void MainForm_Closing(object sender, CancelEventArgs e)
    {
      if (!_isAutoLogout)
      {
        if (MessageBox.Show(Properties.Resources.FormCaption_Quit, Text,
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
          e.Cancel = true;
          return;
        }
        SessionService.EndSession(Auth.SessionManager.UserId);
        AuditService.Log("LOGOUT", "Auth", "User logged out");
      }
    }

    #endregion
  }
}
