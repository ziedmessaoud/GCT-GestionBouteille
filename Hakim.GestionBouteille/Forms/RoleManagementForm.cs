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
    // All known permission codes (labels come from resources — see GetPermissionLabel)
    static readonly string[] _allPermissionCodes =
    {
      PermissionCodes.ViewManufacturers,
      PermissionCodes.EditManufacturers,
      PermissionCodes.ViewFillers,
      PermissionCodes.EditFillers,
      PermissionCodes.ViewSites,
      PermissionCodes.EditSites,
      PermissionCodes.ViewBottleTypes,
      PermissionCodes.EditBottleTypes,
      PermissionCodes.ViewTerminals,
      PermissionCodes.EditTerminals,
      PermissionCodes.ViewOptions,
      PermissionCodes.EditOptions,
      PermissionCodes.ViewReadingData,
      PermissionCodes.AccessStatistics,
      PermissionCodes.AccessReports,
      PermissionCodes.ProgramBottles,
      PermissionCodes.ManageUsers,
      PermissionCodes.ManageRoles,
    };

    static string GetPermissionLabel(string code)
    {
      switch (code)
      {
        case PermissionCodes.ViewManufacturers: return Properties.Resources.Perm_ViewManufacturers;
        case PermissionCodes.EditManufacturers: return Properties.Resources.Perm_EditManufacturers;
        case PermissionCodes.ViewFillers:       return Properties.Resources.Perm_ViewFillers;
        case PermissionCodes.EditFillers:       return Properties.Resources.Perm_EditFillers;
        case PermissionCodes.ViewSites:         return Properties.Resources.Perm_ViewSites;
        case PermissionCodes.EditSites:         return Properties.Resources.Perm_EditSites;
        case PermissionCodes.ViewBottleTypes:   return Properties.Resources.Perm_ViewBottleTypes;
        case PermissionCodes.EditBottleTypes:   return Properties.Resources.Perm_EditBottleTypes;
        case PermissionCodes.ViewTerminals:     return Properties.Resources.Perm_ViewTerminals;
        case PermissionCodes.EditTerminals:     return Properties.Resources.Perm_EditTerminals;
        case PermissionCodes.ViewOptions:       return Properties.Resources.Perm_ViewOptions;
        case PermissionCodes.EditOptions:       return Properties.Resources.Perm_EditOptions;
        case PermissionCodes.ViewReadingData:   return Properties.Resources.Perm_ViewReadingData;
        case PermissionCodes.AccessStatistics:  return Properties.Resources.Perm_AccessStatistics;
        case PermissionCodes.AccessReports:     return Properties.Resources.Perm_AccessReports;
        case PermissionCodes.ProgramBottles:    return Properties.Resources.Perm_ProgramBottles;
        case PermissionCodes.ManageUsers:       return Properties.Resources.Perm_ManageUsers;
        case PermissionCodes.ManageRoles:       return Properties.Resources.Perm_ManageRoles;
        default:                                return code;
      }
    }

    int _selectedRoleId = -1;

    public RoleManagementForm()
    {
      InitializeComponent();
      ApplyLanguage();   // also calls PopulatePermissionList()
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
      PopulatePermissionList();
    }

    // ── Populate checkbox list (rebuilds labels from current language) ────

    void PopulatePermissionList()
    {
      // Preserve current check states across language changes
      var checkedCodes = new HashSet<string>();
      for (int i = 0; i < clbPermissions.Items.Count; i++)
        if (clbPermissions.Items[i].CheckState == CheckState.Checked)
        {
          var pi = clbPermissions.Items[i].Value as PermItem;
          if (pi != null) checkedCodes.Add(pi.Code);
        }

      clbPermissions.Items.Clear();
      foreach (var code in _allPermissionCodes)
        clbPermissions.Items.Add(new PermItem(code, GetPermissionLabel(code)), false);

      // Restore check states
      if (checkedCodes.Count > 0)
        for (int i = 0; i < clbPermissions.Items.Count; i++)
        {
          var pi = clbPermissions.Items[i].Value as PermItem;
          if (pi != null && checkedCodes.Contains(pi.Code))
            clbPermissions.Items[i].CheckState = CheckState.Checked;
        }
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
        var pi = clbPermissions.Items[i].Value as PermItem;
        if (pi == null) continue;
        clbPermissions.Items[i].CheckState =
          granted.Contains(pi.Code) ? CheckState.Checked : CheckState.Unchecked;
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
              var pi = item.Value as PermItem;
              if (pi == null) continue;
              using (var ins = new SqlCommand(
                "INSERT INTO RolePermissions (RoleId, PermissionCode) VALUES (@rid, @code)",
                conn, tx))
              {
                ins.Parameters.AddWithValue("@rid",  _selectedRoleId);
                ins.Parameters.AddWithValue("@code", pi.Code);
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

    // ── Helper types ──────────────────────────────────────────────

    class RoleItem
    {
      public int    Id   { get; set; }
      public string Name { get; set; }
      public override string ToString() => Name;
    }

    class PermItem
    {
      public string Code  { get; }
      public string Label { get; }
      public PermItem(string code, string label) { Code = code; Label = label; }
      public override string ToString() => Label;
    }
  }
}
