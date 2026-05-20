using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Hakim.GestionBouteille.Server.Localization;
using Hakim.Network;
using Hakim.Network.Controls;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Shared;
using DevExpress.XtraEditors;

namespace Hakim.GestionBouteille.Server
{
  public partial class MainForm : Form
  {
    // =========================================================
    // Inner types
    // =========================================================

    enum ViewMode { List, Icons, Details }

    class TerminalRow
    {
      public string UniqueId;
      public string Name;
      public string Ip;
      public string Port;
      public int    State;
      public string StateName;
    }

    // =========================================================
    // Fields
    // =========================================================

    TerminalMonitor terminalMonitor;
    Servers         servers;

    System.Windows.Forms.Timer clockTimer;
    ImageList                  navStatusIcons;

    readonly Dictionary<string, TerminalRow> _terminals = new Dictionary<string, TerminalRow>();
    ViewMode _currentView = ViewMode.Details;

    int totalTerminals     = 0;
    int connectedTerminals = 0;

    static readonly Color[] StateColors =
    {
      Color.FromArgb(198,  40,  40),   // 0 Disconnected
      Color.FromArgb(237, 108,   2),   // 1 Connecting
      Color.FromArgb( 46, 125,  50),   // 2 Connected
    };

    // Convenience accessor for the resource manager
    static string Res(string key) =>
      Properties.Resources.ResourceManager.GetString(key) ?? key;

    // StateNames loaded from Resources so they update with the active language
    static string[] GetStateNames() => new[]
    {
      Properties.Resources.ResourceManager.GetString("State_Disconnected") ?? "Disconnected",
      Properties.Resources.ResourceManager.GetString("State_Connecting")   ?? "Connecting",
      Properties.Resources.ResourceManager.GetString("State_Connected")    ?? "Connected",
    };

    static string SearchPlaceholder =>
      Properties.Resources.ResourceManager.GetString("Server_SearchPlaceholder") ?? "Search...";

    // =========================================================
    // Constructor
    // =========================================================

    public MainForm()
    {
      InitializeComponent();

      // Build status dot images (16 px — crisp at tile scale)
      navStatusIcons = BuildStatusDotIcons(16);
      lvwNavTerminals.SmallImageList = navStatusIcons;
      lvwNavTerminals.Columns.Add("Terminal", 186);

      // Details view grid
      InitDetailsGrid();

      // List view columns
      InitListView();

      // Default view: Details
      SwitchView(ViewMode.Details);

      // Clock timer (1 s)
      clockTimer          = new System.Windows.Forms.Timer();
      clockTimer.Interval = 1000;
      clockTimer.Tick    += ClockTimer_Tick;
      clockTimer.Start();

      // TerminalMonitor — kept for its 30 s refresh timer.
      // Bounds = 0 so it occupies no space, Visible=true so Load fires.
      terminalMonitor         = new TerminalMonitor();
      terminalMonitor.Bounds  = new Rectangle(0, 0, 0, 0);
      terminalMonitor.Visible = true;
      terminalMonitor.RefreshTerminals += new EventHandler(TerminalMonitor_RefreshTerminals);
      panelContent.Controls.Add(terminalMonitor);

      // Server back-end
      servers = new Servers();
      servers.TerminalStateChanged += new TerminalEventHandler(Servers_TerminalStateChanged);

      // Language switcher buttons in the header
      BuildLanguageButtons();
    }

    // =========================================================
    // Form events
    // =========================================================

    private void MainForm_Load(object sender, EventArgs e)
    {
      ApplyLanguage();
      AddTerminals();
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (MessageBox.Show(Properties.Resources.Quit, Text,
          MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question,
          MessageBoxDefaultButton.Button2) != DialogResult.Yes)
      {
        e.Cancel = true;
        return;
      }

      clockTimer.Stop();
      clockTimer.Dispose();

      if (terminalMonitor != null)
        terminalMonitor.Close();

      if (servers != null)
        servers.Close(1000);

      Application.DoEvents();
    }

    // =========================================================
    // Language switcher
    // =========================================================

    void BuildLanguageButtons()
    {
      // Container panel docked to the right of panelTop
      var pnlLang = new Panel
      {
        Dock      = DockStyle.Right,
        Width     = 120,
        BackColor = Color.Transparent,
      };

      var langs = new[] { ("EN", "en"), ("FR", "fr"), ("\u0639", "ar") };
      int x = 8;
      foreach (var (label, code) in langs)
      {
        string capturedCode = code;
        var btn = new DevExpress.XtraEditors.SimpleButton
        {
          Text     = label,
          Name     = "btnLang_" + code,
          Size     = new Size(32, 26),
          Location = new Point(x, (panelTop.Height - 26) / 2),
          LookAndFeel = { UseDefaultLookAndFeel = false,
                          Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat },
        };
        btn.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        btn.Appearance.Options.UseFont = true;
        btn.Click += (s, e) =>
        {
          LanguageManager.SetLanguage(capturedCode);
          ApplyLanguage();
        };
        pnlLang.Controls.Add(btn);
        x += 36;
      }

      panelTop.Controls.Add(pnlLang);
      UpdateLangButtonColors();
    }

    void UpdateLangButtonColors()
    {
      foreach (Control c in panelTop.Controls)
      {
        if (!(c is Panel pnl)) continue;
        foreach (Control item in pnl.Controls)
        {
          if (!(item is DevExpress.XtraEditors.SimpleButton btn)) continue;
          if (!btn.Name.StartsWith("btnLang_")) continue;

          bool active = btn.Name == "btnLang_" + LanguageManager.Current;
          btn.Appearance.BackColor = active
            ? Color.FromArgb(14, 165, 160)   // teal accent
            : Color.FromArgb(22, 35, 50);    // dark panel
          btn.Appearance.Options.UseBackColor = true;
          btn.Appearance.ForeColor = Color.White;
          btn.Appearance.Options.UseForeColor = true;
        }
      }
    }

    void ApplyLanguage()
    {
      labelTitle.Text            = Res("Server_Title");
      labelNavHeader.Text        = Res("Server_Terminals");
      tsslServer.Text            = Res("Server_Running");
      btnViewList.Text           = Res("Server_ViewList");
      btnViewIcons.Text          = Res("Server_ViewIcons");
      btnViewDetails.Text        = Res("Server_ViewDetails");
      btnRefreshConnection.Text  = Res("Server_Reconnect");
      btnRefresh.Text            = Res("Server_Refresh");

      // Update search placeholder if it is still showing a placeholder (not a real query)
      string t = txtNavSearch.Text;
      if (t == "Search..." || t == "Rechercher..." || t == "\u0628\u062d\u062b..." || string.IsNullOrWhiteSpace(t))
        txtNavSearch.Text = SearchPlaceholder;

      // Re-translate state names stored in each terminal row
      var stateNames = GetStateNames();
      foreach (var row in _terminals.Values)
      {
        if (row.State >= 0 && row.State < stateNames.Length)
          row.StateName = stateNames[row.State];
      }

      // Refresh all views and the connections status label with the new language
      RefreshConnectionLabel();
      RefreshDetailsGrid();
      RefreshListView();
      RefreshIconView();

      // RTL mirroring for Arabic
      RightToLeft       = LanguageManager.IsRTL ? RightToLeft.Yes : RightToLeft.No;
      RightToLeftLayout = LanguageManager.IsRTL;

      UpdateLangButtonColors();
      Refresh();
    }

    // =========================================================
    // TerminalMonitor 30-second refresh
    // =========================================================

    void TerminalMonitor_RefreshTerminals(object sender, EventArgs e)
    {
      AddTerminals();
    }

    // =========================================================
    // Server state change
    // =========================================================

    void Servers_TerminalStateChanged(object sender, TerminalEventArgs e)
    {
      UpdateAllViews(e);
    }

    // =========================================================
    // View initialisation
    // =========================================================

    void InitDetailsGrid()
    {
      var cs = gridDetails.DefaultCellStyle;
      cs.Font               = new Font("Segoe UI", 9f);
      cs.SelectionBackColor = Color.FromArgb(14, 165, 160);
      cs.SelectionForeColor = Color.White;
      cs.BackColor          = Color.White;
      cs.ForeColor          = Color.FromArgb(30, 42, 58);

      var hs = gridDetails.ColumnHeadersDefaultCellStyle;
      hs.BackColor = Color.FromArgb(30, 42, 58);
      hs.ForeColor = Color.White;
      hs.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);

      gridDetails.EnableHeadersVisualStyles   = false;
      gridDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
      gridDetails.ColumnHeadersHeight         = 32;
      gridDetails.RowTemplate.Height          = 30;
      gridDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);

      // Status dot column (custom painted)
      var colDot = new DataGridViewTextBoxColumn
      {
        Name      = "colStatus",
        HeaderText = "",
        Width     = 32,
        ReadOnly  = true,
        Resizable = DataGridViewTriState.False,
        SortMode  = DataGridViewColumnSortMode.NotSortable,
      };
      gridDetails.Columns.Add(colDot);

      gridDetails.Columns.Add(MakeCol("colName",  "Name",  180));
      gridDetails.Columns.Add(MakeCol("colIp",    "IP",    130));
      gridDetails.Columns.Add(MakeCol("colPort",  "Port",   70));

      var colState = MakeCol("colState", "State", 120);
      colState.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
      gridDetails.Columns.Add(colState);

      gridDetails.CellPainting += GridDetails_CellPainting;
    }

    static DataGridViewTextBoxColumn MakeCol(string name, string header, int width)
    {
      return new DataGridViewTextBoxColumn
      {
        Name       = name,
        HeaderText = header,
        Width      = width,
        ReadOnly   = true,
        SortMode   = DataGridViewColumnSortMode.NotSortable,
      };
    }

    void InitListView()
    {
      // ListBox is owner-drawn — nothing to initialise here.
      // All rendering is handled in LbxListView_DrawItem.
    }

    // =========================================================
    // View switching — FIXED: BringToFront + refresh on switch
    // =========================================================

    void SwitchView(ViewMode mode)
    {
      _currentView = mode;

      // Hide all first
      panelDetailsView.Visible = false;
      panelIconView.Visible    = false;
      panelListView.Visible    = false;

      switch (mode)
      {
        case ViewMode.Details:
          panelDetailsView.Visible = true;
          panelDetailsView.BringToFront();
          break;

        case ViewMode.Icons:
          // Always refresh before showing so data is current
          RefreshIconView();
          panelIconView.Visible = true;
          panelIconView.BringToFront();
          break;

        case ViewMode.List:
          panelListView.Visible = true;
          panelListView.BringToFront();
          break;
      }

      MarkViewButton(mode);
    }

    void MarkViewButton(ViewMode mode)
    {
      Color activeBg = Color.FromArgb(14, 165, 160);
      Color activeFg = Color.White;
      Color idleBg   = Color.FromArgb(242, 242, 245);
      Color idleFg   = Color.FromArgb(60, 60, 70);

      ApplyViewButtonStyle(btnViewList,    mode == ViewMode.List,    activeBg, activeFg, idleBg, idleFg);
      ApplyViewButtonStyle(btnViewIcons,   mode == ViewMode.Icons,   activeBg, activeFg, idleBg, idleFg);
      ApplyViewButtonStyle(btnViewDetails, mode == ViewMode.Details, activeBg, activeFg, idleBg, idleFg);
    }

    static void ApplyViewButtonStyle(SimpleButton btn, bool active,
      Color activeBg, Color activeFg, Color idleBg, Color idleFg)
    {
      btn.Appearance.BackColor = active ? activeBg : idleBg;
      btn.Appearance.Options.UseBackColor = true;
      btn.Appearance.ForeColor = active ? activeFg : idleFg;
      btn.Appearance.Options.UseForeColor = true;
    }

    // =========================================================
    // View bar — 1 px bottom separator
    // =========================================================

    private void PnlViewBar_Paint(object sender, PaintEventArgs e)
    {
      using (var pen = new Pen(Color.FromArgb(226, 230, 234)))
        e.Graphics.DrawLine(pen, 0, pnlViewBar.Height - 1, pnlViewBar.Width, pnlViewBar.Height - 1);
    }

    // =========================================================
    // View button click handlers
    // =========================================================

    private void BtnViewList_Click(object sender, EventArgs e)    { SwitchView(ViewMode.List);    }
    private void BtnViewIcons_Click(object sender, EventArgs e)   { SwitchView(ViewMode.Icons);   }
    private void BtnViewDetails_Click(object sender, EventArgs e) { SwitchView(ViewMode.Details); }

    private void BtnRefresh_Click(object sender, EventArgs e)
    {
      AddTerminals();
    }

    private void BtnRefreshConnection_Click(object sender, EventArgs e)
    {
      if (servers == null) return;
      var toReconnect = new List<Terminal>();
      foreach (var t in _terminals.Values)
      {
        if (t.State != 2)   // not already connected
        {
          int port;
          if (int.TryParse(t.Port, out port) && port > 0)
            toReconnect.Add(new Terminal(t.Name, t.Ip, port));
        }
      }
      if (toReconnect.Count > 0)
        servers.AddTerminals(toReconnect);
      else
        AddTerminals();
    }

    // =========================================================
    // UpdateAllViews — marshalled to UI thread
    // =========================================================

    void UpdateAllViews(TerminalEventArgs e)
    {
      if (e.Terminal == null) return;
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          try
          {
            string uid = e.Terminal.UniqueId;   // "ip:port"

            if (e.RemoveTerminal)
            {
              _terminals.Remove(uid);
            }
            else
            {
              int colon = uid.LastIndexOf(':');
              string ip   = colon > 0 ? uid.Substring(0, colon)     : uid;
              string port = colon > 0 ? uid.Substring(colon + 1) : "";

              int state = (int)e.Terminal.State;
              var stateNames = GetStateNames();
              _terminals[uid] = new TerminalRow
              {
                UniqueId  = uid,
                Name      = e.Terminal.Name,
                Ip        = ip,
                Port      = port,
                State     = state,
                StateName = state >= 0 && state < stateNames.Length
                            ? stateNames[state]
                            : e.Terminal.State.ToString()
              };
            }

            UpdateNavPanelUI(e);
            RefreshDetailsGrid();
            RefreshListView();
            if (_currentView == ViewMode.Icons)
              RefreshIconView();
          }
          catch { }
        }));
      }
      catch { }
    }

    // =========================================================
    // Refresh individual views
    // =========================================================

    void RefreshDetailsGrid()
    {
      gridDetails.SuspendLayout();
      gridDetails.Rows.Clear();
      foreach (var t in _terminals.Values)
      {
        int idx = gridDetails.Rows.Add();
        var row = gridDetails.Rows[idx];
        row.Cells["colStatus"].Value = t.State;
        row.Cells["colName"].Value   = t.Name;
        row.Cells["colIp"].Value     = t.Ip;
        row.Cells["colPort"].Value   = t.Port;
        row.Cells["colState"].Value  = t.StateName;
      }
      gridDetails.ResumeLayout();
    }

    void RefreshListView()
    {
      lbxListView.BeginUpdate();
      lbxListView.Items.Clear();
      foreach (var t in _terminals.Values)
        lbxListView.Items.Add(t);   // TerminalRow stored directly; drawn in LbxListView_DrawItem
      lbxListView.EndUpdate();
    }

    // =========================================================
    // List view — owner-drawn ListBox  (● Name only)
    // =========================================================

    private void LbxListView_DrawItem(object sender, DrawItemEventArgs e)
    {
      if (e.Index < 0) return;

      var t = lbxListView.Items[e.Index] as TerminalRow;
      if (t == null) return;

      bool selected = (e.State & DrawItemState.Selected) != 0;
      bool oddRow   = (e.Index % 2 == 1);

      // ── Row background ────────────────────────────────────
      Color bg = selected
        ? Color.FromArgb(14, 165, 160)                      // teal selection
        : (oddRow ? Color.FromArgb(248, 249, 252) : Color.White);

      using (var bgBrush = new SolidBrush(bg))
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

      // ── Subtle bottom separator (non-selected rows) ───────
      if (!selected)
      {
        using (var sep = new Pen(Color.FromArgb(232, 235, 240)))
          e.Graphics.DrawLine(sep,
            e.Bounds.Left,  e.Bounds.Bottom - 1,
            e.Bounds.Right, e.Bounds.Bottom - 1);
      }

      // ── Status dot ───────────────────────────────────────
      Color dotColor = t.State >= 0 && t.State < StateColors.Length
        ? StateColors[t.State] : StateColors[0];

      const int DotSize = 13;
      const int DotLeft = 20;
      int dotY = e.Bounds.Top + (e.Bounds.Height - DotSize) / 2;

      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
      using (var dotBrush = new SolidBrush(dotColor))
        e.Graphics.FillEllipse(dotBrush, DotLeft, dotY, DotSize, DotSize);
      e.Graphics.SmoothingMode = SmoothingMode.Default;

      // ── Terminal name ─────────────────────────────────────
      Color textColor = selected ? Color.White : Color.FromArgb(28, 40, 55);

      using (var nameFont = new Font("Segoe UI", 10.5f))
      {
        int textX = DotLeft + DotSize + 14;
        int textY = e.Bounds.Top + (e.Bounds.Height - nameFont.Height) / 2;
        TextRenderer.DrawText(
          e.Graphics, t.Name, nameFont,
          new Point(textX, textY), textColor,
          TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
      }
    }

    // =========================================================
    // Icon view — FlowLayoutPanel with custom cards  ⚠️ FIXED
    // =========================================================

    void RefreshIconView()
    {
      flowIconView.SuspendLayout();
      flowIconView.Controls.Clear();
      foreach (var t in _terminals.Values)
        flowIconView.Controls.Add(MakeIconCard(t.Name, t.UniqueId, t.State));
      flowIconView.ResumeLayout();
    }

    Panel MakeIconCard(string name, string uid, int state)
    {
      Color stateColor = state >= 0 && state < StateColors.Length ? StateColors[state] : StateColors[0];
      var   _sn        = GetStateNames();
      string stateName = state >= 0 && state < _sn.Length ? _sn[state] : "?";

      var card = new Panel();
      card.Size      = new Size(154, 114);
      card.Margin    = new Padding(8);
      card.BackColor = Color.White;
      card.Cursor    = Cursors.Hand;
      card.Tag       = uid;

      card.Paint += (s, e) =>
      {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Card border
        using (var pen = new Pen(Color.FromArgb(226, 230, 234)))
          g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);

        // Computer icon (MDL2 \uE770)
        using (var iconFont  = new Font("Segoe MDL2 Assets", 28F))
        using (var iconBrush = new SolidBrush(Color.FromArgb(30, 42, 58)))
        {
          var sf = new StringFormat
          {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
          };
          g.DrawString("\uE770", iconFont, iconBrush,
            new RectangleF(0, 6, card.Width, 56), sf);
        }

        // Status dot (top-right)
        using (var dotBrush = new SolidBrush(stateColor))
          g.FillEllipse(dotBrush, card.Width - 18, 8, 11, 11);

        // Terminal name
        using (var nameFont  = new Font("Segoe UI", 8.5F, FontStyle.Bold))
        using (var nameBrush = new SolidBrush(Color.FromArgb(30, 42, 58)))
        {
          var sf = new StringFormat
          {
            Alignment = StringAlignment.Center,
            Trimming  = StringTrimming.EllipsisCharacter,
          };
          g.DrawString(name, nameFont, nameBrush,
            new RectangleF(4, 64, card.Width - 8, 20), sf);
        }

        // State badge (rounded rectangle)
        var badgeRect = new RectangleF(10, 87, card.Width - 20, 18);
        using (var gp = new GraphicsPath())
        {
          float x = badgeRect.X, y = badgeRect.Y,
                w = badgeRect.Width, h = badgeRect.Height, r = 4f;
          gp.AddArc(x,             y,             r * 2, r * 2, 180, 90);
          gp.AddArc(x + w - r * 2, y,             r * 2, r * 2, 270, 90);
          gp.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2,   0, 90);
          gp.AddArc(x,             y + h - r * 2, r * 2, r * 2,  90, 90);
          gp.CloseFigure();
          using (var badgeBrush = new SolidBrush(stateColor))
            g.FillPath(badgeBrush, gp);
        }
        using (var textFont  = new Font("Segoe UI", 7.5F))
        using (var textBrush = new SolidBrush(Color.White))
        {
          var sf = new StringFormat
          {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
          };
          g.DrawString(stateName, textFont, textBrush, badgeRect, sf);
        }
      };

      return card;
    }

    // =========================================================
    // DataGridView — custom paint status dot in column 0
    // =========================================================

    void GridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
      if (e.ColumnIndex != 0 || e.RowIndex < 0) return;

      e.Paint(e.ClipBounds,
        DataGridViewPaintParts.Background        |
        DataGridViewPaintParts.Border            |
        DataGridViewPaintParts.SelectionBackground);

      int st = (e.Value is int) ? (int)e.Value : 0;
      Color c = st >= 0 && st < StateColors.Length ? StateColors[st] : StateColors[0];

      int cx = e.CellBounds.Left + e.CellBounds.Width  / 2;
      int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;

      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
      using (var b = new SolidBrush(c))
        e.Graphics.FillEllipse(b, cx - 5, cy - 5, 10, 10);

      e.Handled = true;
    }

    // =========================================================
    // Left nav panel (UI thread)
    // =========================================================

    void UpdateNavPanelUI(TerminalEventArgs e)
    {
      try
      {
        string uid = e.Terminal.UniqueId;
        foreach (ListViewItem item in lvwNavTerminals.Items)
        {
          if ((string)item.Tag == uid)
          {
            if (e.RemoveTerminal)
            {
              if (item.ImageIndex == 2) connectedTerminals = Math.Max(0, connectedTerminals - 1);
              totalTerminals = Math.Max(0, totalTerminals - 1);
              item.Remove();
            }
            else
            {
              int prev = item.ImageIndex;
              int next = (int)e.Terminal.State;
              item.ImageIndex  = Math.Min(next, navStatusIcons.Images.Count - 1);
              item.ToolTipText = e.Terminal.State.ToString();
              if      (prev == 2 && next != 2) connectedTerminals = Math.Max(0, connectedTerminals - 1);
              else if (prev != 2 && next == 2) connectedTerminals++;
            }
            RefreshConnectionLabel();
            ApplyNavFilter();
            return;
          }
        }

        // New terminal — add to nav list
        var nav = new ListViewItem(e.Terminal.Name);
        nav.ImageIndex  = Math.Min((int)e.Terminal.State, navStatusIcons.Images.Count - 1);
        nav.Tag         = uid;
        nav.ToolTipText = e.Terminal.State.ToString();
        lvwNavTerminals.Items.Add(nav);
        totalTerminals++;
        if ((int)e.Terminal.State == 2) connectedTerminals++;
        RefreshConnectionLabel();
        ApplyNavFilter();
      }
      catch { }
    }

    void RefreshConnectionLabel()
    {
      string text = string.Format("{0} / {1}", connectedTerminals, totalTerminals);
      string fmt  = Properties.Resources.ResourceManager.GetString("Server_Connections") ?? "Connections: {0}";
      tsslConnections.Text = string.Format(fmt, text);
      lblNavFooter.Text    = text;
    }

    void ApplyNavFilter()
    {
      string q = txtNavSearch.Text.Trim().ToLower();
      bool filtering = q.Length > 0 && q != SearchPlaceholder.ToLower();

      Color match  = Color.FromArgb(205, 220, 230);   // light on dark sidebar
      Color hidden = Color.FromArgb(80, 100, 115);

      foreach (ListViewItem item in lvwNavTerminals.Items)
      {
        item.ForeColor = (!filtering || item.Text.ToLower().Contains(q))
          ? match : hidden;
      }
    }

    // =========================================================
    // Terminal loading from DB
    // =========================================================

    void AddTerminals()
    {
      if (servers == null) return;

      Terminals terminals = new Terminals();
      var toAdd    = new List<Terminal>();
      var toRemove = new List<Terminal>();

      if (terminals.LoadAll())
      {
        do
        {
          var terminal = new Terminal(terminals.s_Name, terminals.s_Ip, terminals.Port);
          if (terminals.ManageByServer)
            toAdd.Add(terminal);
          else
            toRemove.Add(terminal);
        }
        while (terminals.MoveNext());

        servers.AddTerminals(toAdd);
        servers.RemoveTerminals(toRemove);
      }
    }

    // =========================================================
    // Status dot ImageList builder
    // =========================================================

    static ImageList BuildStatusDotIcons(int size)
    {
      var il = new ImageList();
      il.ImageSize  = new Size(size, size);
      il.ColorDepth = ColorDepth.Depth32Bit;

      foreach (Color c in StateColors)
      {
        var bmp = new Bitmap(size, size);
        using (var g = Graphics.FromImage(bmp))
        {
          g.SmoothingMode = SmoothingMode.AntiAlias;
          g.Clear(Color.Transparent);
          using (var b = new SolidBrush(c))
            g.FillEllipse(b, 1, 1, size - 2, size - 2);
        }
        il.Images.Add(bmp);
      }
      return il;
    }

    // =========================================================
    // Left-panel search events
    // =========================================================

    private void TxtNavSearch_Enter(object sender, EventArgs e)
    {
      if (txtNavSearch.Text == SearchPlaceholder)
      {
        txtNavSearch.Text      = string.Empty;
        txtNavSearch.ForeColor = Color.FromArgb(195, 215, 225);
      }
    }

    private void TxtNavSearch_Leave(object sender, EventArgs e)
    {
      if (string.IsNullOrWhiteSpace(txtNavSearch.Text))
      {
        txtNavSearch.Text      = SearchPlaceholder;
        txtNavSearch.ForeColor = Color.FromArgb(120, 150, 170);
      }
    }

    private void TxtNavSearch_TextChanged(object sender, EventArgs e)
    {
      ApplyNavFilter();
    }

    // =========================================================
    // Clock timer
    // =========================================================

    void ClockTimer_Tick(object sender, EventArgs e)
    {
      tsslTime.Text = DateTime.Now.ToString("HH:mm:ss");
    }
  }
}
