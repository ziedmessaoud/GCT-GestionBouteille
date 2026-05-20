using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Hakim.GestionBouteille.Auth;

namespace Hakim.GestionBouteille.Forms
{
  public partial class RoleManagementForm : XtraForm
  {
    // All known permission codes with friendly labels
    static readonly List<KeyValuePair<string, string>> AllPermissions =
      new List<KeyValuePair<string, string>>
      {
        new KeyValuePair<string,string>(PermissionCodes.ViewManufacturers, "View Manufacturers"),
        new KeyValuePair<string,string>(PermissionCodes.EditManufacturers, "Edit Manufacturers"),
        new KeyValuePair<string,string>(PermissionCodes.ViewFillers,       "View Fillers"),
        new KeyValuePair<string,string>(PermissionCodes.EditFillers,       "Edit Fillers"),
        new KeyValuePair<string,string>(PermissionCodes.ViewSites,         "View Sites"),
        new KeyValuePair<string,string>(PermissionCodes.EditSites,         "Edit Sites"),
        new KeyValuePair<string,string>(PermissionCodes.ViewBottleTypes,   "View Bottle Types"),
        new KeyValuePair<string,string>(PermissionCodes.EditBottleTypes,   "Edit Bottle Types"),
        new KeyValuePair<string,string>(PermissionCodes.ViewTerminals,     "View Terminals"),
        new KeyValuePair<string,string>(PermissionCodes.EditTerminals,     "Edit Terminals"),
        new KeyValuePair<string,string>(PermissionCodes.ViewOptions,       "View Options"),
        new KeyValuePair<string,string>(PermissionCodes.EditOptions,       "Edit Options"),
        new KeyValuePair<string,string>(PermissionCodes.ViewReadingData,   "View Reading Data"),
        new KeyValuePair<string,string>(PermissionCodes.AccessStatistics,  "Access Statistics"),
        new KeyValuePair<string,string>(PermissionCodes.AccessReports,     "Access Reports"),
        new KeyValuePair<string,string>(PermissionCodes.ProgramBottles,    "Program Bottles"),
        new KeyValuePair<string,string>(PermissionCodes.ManageUsers,       "Manage Users"),
        new KeyValuePair<string,string>(PermissionCodes.ManageRoles,       "Manage Roles"),
      };

    int _selectedRoleId = -1;

    public RoleManagementForm()
    {
      InitializeComponent();
      ApplyLanguage();
      PopulatePermissionList();
      LoadRoles();
    }

    private void ApplyLanguage()
    {
      this.Text               = Properties.Resources.Admin_RoleManagement;
      lblTitle.Text           = Properties.Resources.Admin_RoleManagement;
      grpRoles.Text           = Properties.Resources.Admin_Roles;
      txtNewRole.Properties.NullText = Properties.Resources.Admin_NewRoleName;
      btnAddRole.Text         = Properties.Resources.Admin_AddRole;
      btnDeleteRole.Text      = Properties.Resources.Admin_DeleteSelectedRole;
      grpPermissions.Text     = Properties.Resources.Admin_PermissionsForRole;
      btnSave.Text            = Properties.Resources.Admin_SavePermissions;
    }

    // ── Populate checkbox list ────────────────────────────────────

    void PopulatePermissionList()
    {
      clbPermissions.Items.Clear();
      foreach (var p in AllPermissions)
        clbPermissions.Items.Add(p, false);
    }

    // ── Load roles into listbox ───────────────────────────────────

    void LoadRoles()
    {
      lbRoles.Items.Clear();
      _selectedRoleId = -1;
      clbPermissions.Enabled = false;
      btnSave.Enabled        = false;
      btnDeleteRole.Enabled  = false;

      try
      {
        using (var conn = new SqlConnection(AuthService.ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand("SELECT Id, Name FROM Roles ORDER BY Name", conn))
          using (var r = cmd.ExecuteReader())
            while (r.Read())
              lbRoles.Items.Add(new RoleItem { Id = r.GetInt32(0), Name = r.GetString(1) });
        }
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Error loading roles: " + ex.Message, "Error",
          MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // ── Role selected ─────────────────────────────────────────────

    private void LbRoles_SelectedIndexChanged(object sender, EventArgs e)
    {
      var role = lbRoles.SelectedItem as RoleItem;
      if (role == null) return;

      _selectedRoleId = role.Id;
      clbPermissions.Enabled = true;
      btnSave.Enabled        = true;
      btnDeleteRole.Enabled  = role.Name != "Admin"; // protect Admin role

      LoadRolePermissions(role.Id);
    }

    void LoadRolePermissions(int roleId)
    {
      var granted = new HashSet<string>();
      try
      {
        using (var conn = new SqlConnection(AuthService.ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            "SELECT PermissionCode FROM RolePermissions WHERE RoleId = @rid", conn))
          {
            cmd.Parameters.AddWithValue("@rid", roleId);
            using (var r = cmd.ExecuteReader())
              while (r.Read())
                granted.Add(r.GetString(0));
          }
        }
      }
      catch { }

      for (int i = 0; i < clbPermissions.Items.Count; i++)
      {
        var item = (KeyValuePair<string,string>)clbPermissions.Items[i].Value;
        clbPermissions.Items[i].CheckState =
          granted.Contains(item.Key) ? CheckState.Checked : CheckState.Unchecked;
      }
    }

    // ── Save permissions ──────────────────────────────────────────

    private void BtnSave_Click(object sender, EventArgs e)
    {
      if (_selectedRoleId < 0) return;

      try
      {
        using (var conn = new SqlConnection(AuthService.ConnectionString))
        {
          conn.Open();
          using (var tx = conn.BeginTransaction())
          {
            // Delete existing
            using (var del = new SqlCommand(
              "DELETE FROM RolePermissions WHERE RoleId = @rid", conn, tx))
            {
              del.Parameters.AddWithValue("@rid", _selectedRoleId);
              del.ExecuteNonQuery();
            }

            // Insert selected
            foreach (DevExpress.XtraEditors.Controls.CheckedListBoxItem item in clbPermissions.Items)
            {
              if (item.CheckState != CheckState.Checked) continue;
              var p = (KeyValuePair<string,string>)item.Value;
              using (var ins = new SqlCommand(
                "INSERT INTO RolePermissions (RoleId, PermissionCode) VALUES (@rid, @code)",
                conn, tx))
              {
                ins.Parameters.AddWithValue("@rid",  _selectedRoleId);
                ins.Parameters.AddWithValue("@code", p.Key);
                ins.ExecuteNonQuery();
              }
            }

            tx.Commit();
          }
        }

        XtraMessageBox.Show("Permissions saved successfully.", "Saved",
          MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Error saving permissions: " + ex.Message, "Error",
          MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // ── Add role ──────────────────────────────────────────────────

    private void BtnAddRole_Click(object sender, EventArgs e)
    {
      string name = txtNewRole.Text.Trim();
      if (string.IsNullOrEmpty(name))
      {
        XtraMessageBox.Show("Enter a role name.", "Validation",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      try
      {
        using (var conn = new SqlConnection(AuthService.ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            "INSERT INTO Roles (Name) VALUES (@n)", conn))
          {
            cmd.Parameters.AddWithValue("@n", name);
            cmd.ExecuteNonQuery();
          }
        }
        txtNewRole.Text = "";
        LoadRoles();
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Error: " + ex.Message, "Error",
          MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // ── Delete role ───────────────────────────────────────────────

    private void BtnDeleteRole_Click(object sender, EventArgs e)
    {
      var role = lbRoles.SelectedItem as RoleItem;
      if (role == null) return;

      var confirm = XtraMessageBox.Show(
        $"Delete role '{role.Name}'? All users with this role will lose access.",
        "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
      if (confirm != DialogResult.Yes) return;

      try
      {
        using (var conn = new SqlConnection(AuthService.ConnectionString))
        {
          conn.Open();
          using (var cmd = new SqlCommand(
            "DELETE FROM RolePermissions WHERE RoleId = @rid", conn))
          {
            cmd.Parameters.AddWithValue("@rid", role.Id);
            cmd.ExecuteNonQuery();
          }
          using (var cmd = new SqlCommand("DELETE FROM Roles WHERE Id = @rid", conn))
          {
            cmd.Parameters.AddWithValue("@rid", role.Id);
            cmd.ExecuteNonQuery();
          }
        }
        LoadRoles();
        PopulatePermissionList();
      }
      catch (Exception ex)
      {
        XtraMessageBox.Show("Error: " + ex.Message, "Error",
          MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    // ── Helper type ───────────────────────────────────────────────

    class RoleItem
    {
      public int    Id   { get; set; }
      public string Name { get; set; }
      public override string ToString() => Name;
    }
  }
}
