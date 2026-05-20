using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Services;

namespace Hakim.GestionBouteille.Forms
{
  public partial class ActiveSessionsForm : XtraForm
  {
    private System.Windows.Forms.Timer _refreshTimer;

    public ActiveSessionsForm()
    {
      InitializeComponent();
      ApplyLanguage();
    }

    private void ApplyLanguage()
    {
      this.Text          = Properties.Resources.ActiveSessions_Title;
      lblTitle.Text      = Properties.Resources.ActiveSessions_Title;
      lblSubtitle.Text   = Properties.Resources.ActiveSessions_Subtitle;
      btnRefresh.Text    = Properties.Resources.Admin_Refresh;
      btnForceLogout.Text = Properties.Resources.ActiveSessions_ForceLogout;
    }

    // ── Load ──────────────────────────────────────────────────────

    private void ActiveSessionsForm_Load(object sender, EventArgs e)
    {
      LoadSessions();

      _refreshTimer          = new System.Windows.Forms.Timer();
      _refreshTimer.Interval = 30_000; // auto-refresh every 30 s
      _refreshTimer.Tick    += (s, ev) => LoadSessions();
      _refreshTimer.Start();
    }

    // ── Data ──────────────────────────────────────────────────────

    private void LoadSessions()
    {
      var sessions = SessionService.GetActiveUsers();

      var dt = new DataTable();
      dt.Columns.Add("UserId",       typeof(int));
      dt.Columns.Add("Utilisateur",  typeof(string));
      dt.Columns.Add("Connexion",    typeof(string));
      dt.Columns.Add("Dernière act", typeof(string));
      dt.Columns.Add("Inactif (min)",typeof(int));
      dt.Columns.Add("Machine",      typeof(string));

      foreach (var s in sessions)
      {
        dt.Rows.Add(
          s.UserId,
          s.Username,
          s.LoginTime.ToString("dd/MM/yyyy HH:mm"),
          s.LastActivity.ToString("dd/MM/yyyy HH:mm:ss"),
          (int)(DateTime.Now - s.LastActivity).TotalMinutes,
          s.MachineName);
      }

      gridSessions.DataSource = dt;

      // Hide technical column
      if (gridSessions.Columns["UserId"] != null)
        gridSessions.Columns["UserId"].Visible = false;

      // Translate column headers
      if (gridSessions.Columns["Utilisateur"]    != null) gridSessions.Columns["Utilisateur"].HeaderText    = Properties.Resources.ActiveSessions_ColUser;
      if (gridSessions.Columns["Connexion"]      != null) gridSessions.Columns["Connexion"].HeaderText      = Properties.Resources.ActiveSessions_ColLogin;
      if (gridSessions.Columns["Dernière act"]   != null) gridSessions.Columns["Dernière act"].HeaderText   = Properties.Resources.ActiveSessions_ColLastActivity;
      if (gridSessions.Columns["Inactif (min)"]  != null) gridSessions.Columns["Inactif (min)"].HeaderText  = Properties.Resources.ActiveSessions_ColIdle;
      if (gridSessions.Columns["Machine"]        != null) gridSessions.Columns["Machine"].HeaderText        = Properties.Resources.ActiveSessions_ColMachine;

      // Column weights
      SetWeight("Utilisateur",   20);
      SetWeight("Connexion",     20);
      SetWeight("Dernière act",  22);
      SetWeight("Inactif (min)", 12);
      SetWeight("Machine",       26);

      // Color rows that are idle >= 10 min (approaching auto-logout)
      gridSessions.CellFormatting -= OnCellFormatting;
      gridSessions.CellFormatting += OnCellFormatting;
    }

    private void SetWeight(string col, int w)
    {
      if (gridSessions.Columns[col] != null)
        gridSessions.Columns[col].FillWeight = w;
    }

    // ── Row coloring ──────────────────────────────────────────────

    private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
      var idleCell = gridSessions.Rows[e.RowIndex].Cells["Inactif (min)"];
      if (idleCell.Value is int idle && idle >= 10)
      {
        gridSessions.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(211, 90, 0);
        gridSessions.Rows[e.RowIndex].DefaultCellStyle.Font      =
          new Font("Segoe UI", 9.5F, FontStyle.Bold);
      }
    }

    // ── Buttons ───────────────────────────────────────────────────

    private void BtnRefresh_Click(object sender, EventArgs e) => LoadSessions();

    private void BtnForceLogout_Click(object sender, EventArgs e)
    {
      if (gridSessions.CurrentRow == null) return;

      int    userId   = (int)gridSessions.CurrentRow.Cells["UserId"].Value;
      string username = gridSessions.CurrentRow.Cells["Utilisateur"].Value?.ToString();

      if (userId == SessionManager.UserId)
      {
        XtraMessageBox.Show(
          Properties.Resources.ActiveSessions_CannotLogoutSelf,
          Properties.Resources.ActiveSessions_NotAuthorized, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      var confirm = XtraMessageBox.Show(
        string.Format(Properties.Resources.ActiveSessions_ConfirmLogout, username),
        Properties.Resources.ActiveSessions_Confirm, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

      if (confirm != DialogResult.Yes) return;

      SessionService.EndSession(userId);
      AuditService.Log("FORCE_LOGOUT", "Sessions",
        $"Admin a forcé la déconnexion de '{username}'");

      LoadSessions();
    }

    // ── Cleanup ───────────────────────────────────────────────────

    private void ActiveSessionsForm_FormClosing(object sender, FormClosingEventArgs e)
    {
      _refreshTimer?.Stop();
      _refreshTimer?.Dispose();
    }
  }
}
