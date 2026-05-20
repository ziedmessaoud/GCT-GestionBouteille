using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Services;

namespace Hakim.GestionBouteille.Forms
{
  /// <summary>
  /// Admin-only form for creating, viewing, and deleting users.
  /// Accessible only when SessionManager.IsAdmin == true.
  /// </summary>
  public partial class UserManagementForm : XtraForm
  {
    // ── Constructor ───────────────────────────────────────────────

    public UserManagementForm()
    {
      InitializeComponent();
      ApplyLanguage();
      LoadRoles();
      LoadUsers();
      LoadLockedAccounts();
    }

    private void ApplyLanguage()
    {
      this.Text                                = Properties.Resources.Admin_UserManagement;
      lblTitle.Text                            = Properties.Resources.Admin_UserManagement;
      grpCreate.Text                           = Properties.Resources.Admin_CreateNewUser;
      lblUsername.Text                         = Properties.Resources.Admin_Username;
      lblPassword.Text                         = Properties.Resources.Admin_Password;
      lblRole.Text                             = Properties.Resources.Admin_Role;
      lookUpEditRole.Properties.NullText       = Properties.Resources.Admin_SelectRole;
      btnCreate.Text                           = Properties.Resources.Admin_CreateUser;
      grpUsers.Text                            = Properties.Resources.Admin_ExistingUsers;
      btnDelete.Text                           = Properties.Resources.Admin_DeleteUser;
      btnResetPassword.Text                    = Properties.Resources.Admin_ResetPassword;
      btnRefresh.Text                          = Properties.Resources.Admin_Refresh;
      grpLocked.Text                           = Properties.Resources.Admin_LockedAccounts;
      btnUnlock.Text                           = Properties.Resources.Admin_Unlock;
      btnRefreshLocked.Text                    = Properties.Resources.Admin_Refresh;
    }

    void LoadRoles()
    {
      try
      {
        string connStr = ConfigurationManager.AppSettings["dbConnection2"];
        using (var conn = new SqlConnection(connStr))
        {
          conn.Open();
          using (var cmd     = new SqlCommand("SELECT Id, Name FROM Roles ORDER BY Name", conn))
          using (var adapter = new SqlDataAdapter(cmd))
          {
            var dt = new DataTable();
            adapter.Fill(dt);
            lookUpEditRole.Properties.DataSource = dt;
          }
        }
      }
      catch { /* fallback — dropdown stays empty */ }
    }

    // ── Data ──────────────────────────────────────────────────────

    void LoadUsers()
    {
      try
      {
        string connStr = ConfigurationManager.AppSettings["dbConnection2"];
        using (var conn = new SqlConnection(connStr))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            @"SELECT u.Id, u.Name, r.Name AS Role
              FROM Users u
              INNER JOIN Roles r ON r.Id = u.RoleId
              ORDER BY u.Name", conn))
          using (var adapter = new SqlDataAdapter(cmd))
          {
            var dt = new DataTable();
            adapter.Fill(dt);
            gridUsers.DataSource = dt;
          }
        }

        // Hide Id, translate visible headers
        if (gridUsers.Columns["Id"] != null)
          gridUsers.Columns["Id"].Visible = false;
        if (gridUsers.Columns["Name"] != null)
          gridUsers.Columns["Name"].HeaderText = Properties.Resources.Admin_Username;
        if (gridUsers.Columns["Role"] != null)
          gridUsers.Columns["Role"].HeaderText = Properties.Resources.Admin_Role;
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Failed to load users: " + ex.Message,
          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // ── Create user ───────────────────────────────────────────────

    private void BtnCreate_Click(object sender, EventArgs e)
    {
      string username = txtNewUsername.Text.Trim();
      string password = txtNewPassword.Text;

      if (lookUpEditRole.EditValue == null || lookUpEditRole.EditValue == DBNull.Value)
      {
        XtraMessageBox.Show("Please select a role.", "Validation",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      string role = lookUpEditRole.EditValue.ToString();

      string error = AuthService.CreateUser(username, password, role);
      if (error != null)
      {
        XtraMessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      XtraMessageBox.Show(
        $"User '{username}' created successfully.",
        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

      txtNewUsername.Text   = "";
      txtNewPassword.Text   = "";
      lookUpEditRole.EditValue = null;
      LoadUsers();
    }

    // ── Delete user ───────────────────────────────────────────────

    private void BtnDelete_Click(object sender, EventArgs e)
    {
      var dt  = gridUsers.DataSource as DataTable;
      if (dt == null || gridUsers.CurrentRow == null) return;

      int    id   = (int)gridUsers.CurrentRow.Cells["Id"].Value;
      string name = gridUsers.CurrentRow.Cells["Name"].Value?.ToString();

      if (id == SessionManager.UserId)
      {
        XtraMessageBox.Show("You cannot delete your own account.",
          "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      var confirm = XtraMessageBox.Show(
        $"Delete user '{name}'?",
        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

      if (confirm != DialogResult.Yes) return;

      string error = AuthService.DeleteUser(id);
      if (error != null)
        XtraMessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      else
        LoadUsers();
    }

    // ── Reset password ────────────────────────────────────────────

    private void BtnResetPassword_Click(object sender, EventArgs e)
    {
      if (gridUsers.CurrentRow == null) return;

      int    id   = (int)gridUsers.CurrentRow.Cells["Id"].Value;
      string name = gridUsers.CurrentRow.Cells["Name"].Value?.ToString();

      using (var dlg = new ResetPasswordDialog(name))
      {
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        string error = AuthService.ChangePassword(id, dlg.NewPassword);
        if (error != null)
          XtraMessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        else
          XtraMessageBox.Show("Password updated.", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
    }

    // ── Refresh ───────────────────────────────────────────────────

    private void BtnRefresh_Click(object sender, EventArgs e) => LoadUsers();

    // ── Locked accounts ───────────────────────────────────────────

    private void LoadLockedAccounts()
    {
      try
      {
        string connStr = ConfigurationManager.AppSettings["dbConnection2"];
        using (var conn = new SqlConnection(connStr))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            @"SELECT Username,
                     AttemptCount,
                     LastAttempt,
                     DATEDIFF(MINUTE, LastAttempt, GETDATE()) AS MinLocked,
                     DATEADD(MINUTE, 10, LastAttempt)         AS UnlockAt
              FROM LoginAttempts
              WHERE IsLocked = 1
                AND DATEDIFF(MINUTE, LastAttempt, GETDATE()) < 10
              ORDER BY LastAttempt DESC", conn))
          using (var adapter = new SqlDataAdapter(cmd))
          {
            var dt = new DataTable();
            adapter.Fill(dt);
            gridLocked.DataSource = dt;
          }
        }

        if (gridLocked.Columns["Username"] != null)
        { gridLocked.Columns["Username"].HeaderText = Properties.Resources.Admin_Username; gridLocked.Columns["Username"].FillWeight = 25; }
        if (gridLocked.Columns["AttemptCount"] != null)
        { gridLocked.Columns["AttemptCount"].HeaderText = Properties.Resources.Admin_ColAttempts; gridLocked.Columns["AttemptCount"].FillWeight = 12; }
        if (gridLocked.Columns["LastAttempt"] != null)
        { gridLocked.Columns["LastAttempt"].HeaderText = Properties.Resources.Admin_ColLastAttempt; gridLocked.Columns["LastAttempt"].FillWeight = 22; }
        if (gridLocked.Columns["MinLocked"] != null)
        { gridLocked.Columns["MinLocked"].HeaderText = Properties.Resources.Admin_ColMinLocked; gridLocked.Columns["MinLocked"].FillWeight = 15; }
        if (gridLocked.Columns["UnlockAt"] != null)
        { gridLocked.Columns["UnlockAt"].HeaderText = Properties.Resources.Admin_ColUnlockAt; gridLocked.Columns["UnlockAt"].FillWeight = 22; }
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Erreur chargement comptes verrouillés : " + ex.Message,
          "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void BtnUnlock_Click(object sender, EventArgs e)
    {
      if (gridLocked.CurrentRow == null)
      {
        XtraMessageBox.Show("Sélectionnez un compte à déverrouiller.",
          "Sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      string username = gridLocked.CurrentRow.Cells["Username"].Value?.ToString();
      if (string.IsNullOrEmpty(username)) return;

      string error = AuthService.UnlockAccount(username);
      if (error != null)
      {
        XtraMessageBox.Show(error, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      AuditService.Log("UNLOCK", "Security",
        $"Admin a déverrouillé manuellement le compte '{username}'");

      XtraMessageBox.Show(
        $"Le compte '{username}' a été déverrouillé.",
        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

      LoadLockedAccounts();
    }

    private void BtnRefreshLocked_Click(object sender, EventArgs e) => LoadLockedAccounts();
  }
}
