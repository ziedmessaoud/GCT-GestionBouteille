namespace Hakim.GestionBouteille.Forms
{
  partial class RoleManagementForm
  {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
      if (disposing && components != null) components.Dispose();
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();

      this.lblTitle       = new DevExpress.XtraEditors.LabelControl();
      this.pnlSeparator   = new System.Windows.Forms.Panel();

      // Left panel — roles
      this.grpRoles       = new DevExpress.XtraEditors.GroupControl();
      this.lbRoles        = new System.Windows.Forms.ListBox();
      this.txtNewRole     = new DevExpress.XtraEditors.TextEdit();
      this.btnAddRole     = new DevExpress.XtraEditors.SimpleButton();
      this.btnDeleteRole  = new DevExpress.XtraEditors.SimpleButton();

      // Right panel — permissions
      this.grpPermissions = new DevExpress.XtraEditors.GroupControl();
      this.clbPermissions = new DevExpress.XtraEditors.CheckedListBoxControl();
      this.btnSave        = new DevExpress.XtraEditors.SimpleButton();

      ((System.ComponentModel.ISupportInitialize)(this.grpRoles)).BeginInit();
      this.grpRoles.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.txtNewRole.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpPermissions)).BeginInit();
      this.grpPermissions.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.clbPermissions)).BeginInit();
      this.SuspendLayout();

      // ── Title ─────────────────────────────────────────────────
      this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F,
        System.Drawing.FontStyle.Bold);
      this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(30, 42, 58);
      this.lblTitle.Location = new System.Drawing.Point(20, 16);
      this.lblTitle.Name = "lblTitle";
      this.lblTitle.Text = "Role Management";

      // ── Separator ─────────────────────────────────────────────
      this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(220, 225, 232);
      this.pnlSeparator.Location = new System.Drawing.Point(20, 44);
      this.pnlSeparator.Size = new System.Drawing.Size(820, 1);
      this.pnlSeparator.Name = "pnlSeparator";

      // ── Roles Group ───────────────────────────────────────────
      this.grpRoles.Text = "Roles";
      this.grpRoles.Location = new System.Drawing.Point(20, 55);
      this.grpRoles.Name = "grpRoles";
      this.grpRoles.Size = new System.Drawing.Size(240, 490);
      this.grpRoles.Controls.Add(this.lbRoles);
      this.grpRoles.Controls.Add(this.txtNewRole);
      this.grpRoles.Controls.Add(this.btnAddRole);
      this.grpRoles.Controls.Add(this.btnDeleteRole);

      // lbRoles
      this.lbRoles.Location = new System.Drawing.Point(10, 28);
      this.lbRoles.Name = "lbRoles";
      this.lbRoles.Size = new System.Drawing.Size(220, 360);
      this.lbRoles.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.lbRoles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.lbRoles.SelectedIndexChanged += new System.EventHandler(this.LbRoles_SelectedIndexChanged);

      // txtNewRole
      this.txtNewRole.Location = new System.Drawing.Point(10, 398);
      this.txtNewRole.Name = "txtNewRole";
      this.txtNewRole.Size = new System.Drawing.Size(220, 30);
      this.txtNewRole.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.txtNewRole.Properties.Appearance.Options.UseFont = true;
      this.txtNewRole.Properties.NullText = "New role name...";
      this.txtNewRole.Properties.NullValuePromptShowForEmptyValue = true;

      // btnAddRole
      this.btnAddRole.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.btnAddRole.Appearance.Options.UseBackColor = true;
      this.btnAddRole.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnAddRole.Appearance.Options.UseForeColor = true;
      this.btnAddRole.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnAddRole.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnAddRole.Location = new System.Drawing.Point(10, 436);
      this.btnAddRole.Name = "btnAddRole";
      this.btnAddRole.Size = new System.Drawing.Size(220, 18);
      this.btnAddRole.Text = "+ Add Role";
      this.btnAddRole.Click += new System.EventHandler(this.BtnAddRole_Click);

      // btnDeleteRole
      this.btnDeleteRole.Appearance.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
      this.btnDeleteRole.Appearance.Options.UseBackColor = true;
      this.btnDeleteRole.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnDeleteRole.Appearance.Options.UseForeColor = true;
      this.btnDeleteRole.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnDeleteRole.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnDeleteRole.Location = new System.Drawing.Point(10, 462);
      this.btnDeleteRole.Name = "btnDeleteRole";
      this.btnDeleteRole.Size = new System.Drawing.Size(220, 18);
      this.btnDeleteRole.Text = "Delete Selected Role";
      this.btnDeleteRole.Enabled = false;
      this.btnDeleteRole.Click += new System.EventHandler(this.BtnDeleteRole_Click);

      // ── Permissions Group ─────────────────────────────────────
      this.grpPermissions.Text = "Permissions for selected role";
      this.grpPermissions.Location = new System.Drawing.Point(275, 55);
      this.grpPermissions.Name = "grpPermissions";
      this.grpPermissions.Size = new System.Drawing.Size(565, 490);
      this.grpPermissions.Controls.Add(this.clbPermissions);
      this.grpPermissions.Controls.Add(this.btnSave);

      // clbPermissions
      this.clbPermissions.Location = new System.Drawing.Point(10, 28);
      this.clbPermissions.Name = "clbPermissions";
      this.clbPermissions.Size = new System.Drawing.Size(545, 400);
      this.clbPermissions.Enabled = false;
      this.clbPermissions.ItemHeight = 28;
      this.clbPermissions.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.clbPermissions.Appearance.Options.UseFont = true;

      // btnSave
      this.btnSave.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
      this.btnSave.Appearance.Options.UseBackColor = true;
      this.btnSave.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnSave.Appearance.Options.UseForeColor = true;
      this.btnSave.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F,
        System.Drawing.FontStyle.Bold);
      this.btnSave.Appearance.Options.UseFont = true;
      this.btnSave.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnSave.Location = new System.Drawing.Point(10, 440);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new System.Drawing.Size(545, 40);
      this.btnSave.Text = "Save Permissions";
      this.btnSave.Enabled = false;
      this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

      // ── Form ──────────────────────────────────────────────────
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(860, 570);
      this.MinimumSize = new System.Drawing.Size(860, 570);
      this.Name = "RoleManagementForm";
      this.Text = "Role Management";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

      this.Controls.Add(this.lblTitle);
      this.Controls.Add(this.pnlSeparator);
      this.Controls.Add(this.grpRoles);
      this.Controls.Add(this.grpPermissions);

      ((System.ComponentModel.ISupportInitialize)(this.grpRoles)).EndInit();
      this.grpRoles.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.txtNewRole.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpPermissions)).EndInit();
      this.grpPermissions.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.clbPermissions)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl           lblTitle;
    private System.Windows.Forms.Panel                    pnlSeparator;

    private DevExpress.XtraEditors.GroupControl           grpRoles;
    private System.Windows.Forms.ListBox                  lbRoles;
    private DevExpress.XtraEditors.TextEdit               txtNewRole;
    private DevExpress.XtraEditors.SimpleButton           btnAddRole;
    private DevExpress.XtraEditors.SimpleButton           btnDeleteRole;

    private DevExpress.XtraEditors.GroupControl           grpPermissions;
    private DevExpress.XtraEditors.CheckedListBoxControl  clbPermissions;
    private DevExpress.XtraEditors.SimpleButton           btnSave;
  }
}
