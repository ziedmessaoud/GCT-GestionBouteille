namespace Hakim.GestionBouteille.Forms
{
  partial class UserManagementForm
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

      // ── Controls ──────────────────────────────────────────────
      this.lblTitle          = new DevExpress.XtraEditors.LabelControl();
      this.pnlSeparator      = new System.Windows.Forms.Panel();

      // Create user section
      this.grpCreate         = new DevExpress.XtraEditors.GroupControl();
      this.lblUsername       = new DevExpress.XtraEditors.LabelControl();
      this.txtNewUsername    = new DevExpress.XtraEditors.TextEdit();
      this.lblPassword       = new DevExpress.XtraEditors.LabelControl();
      this.txtNewPassword    = new DevExpress.XtraEditors.TextEdit();
      this.lblRole           = new DevExpress.XtraEditors.LabelControl();
      this.lookUpEditRole    = new DevExpress.XtraEditors.LookUpEdit();
      this.btnCreate         = new DevExpress.XtraEditors.SimpleButton();

      // Users grid
      this.grpUsers          = new DevExpress.XtraEditors.GroupControl();
      this.gridUsers         = new System.Windows.Forms.DataGridView();
      this.pnlGridButtons    = new System.Windows.Forms.Panel();
      this.btnDelete         = new DevExpress.XtraEditors.SimpleButton();
      this.btnResetPassword  = new DevExpress.XtraEditors.SimpleButton();
      this.btnRefresh        = new DevExpress.XtraEditors.SimpleButton();

      // Locked accounts section
      this.grpLocked         = new DevExpress.XtraEditors.GroupControl();
      this.gridLocked        = new System.Windows.Forms.DataGridView();
      this.pnlLockedButtons  = new System.Windows.Forms.Panel();
      this.btnUnlock         = new DevExpress.XtraEditors.SimpleButton();
      this.btnRefreshLocked  = new DevExpress.XtraEditors.SimpleButton();

      ((System.ComponentModel.ISupportInitialize)(this.grpCreate)).BeginInit();
      this.grpCreate.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.txtNewUsername.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtNewPassword.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.lookUpEditRole.Properties)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpUsers)).BeginInit();
      this.grpUsers.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpLocked)).BeginInit();
      this.grpLocked.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.gridLocked)).BeginInit();
      this.SuspendLayout();

      // ── Title ────────────────────────────────────────────────
      this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F,
        System.Drawing.FontStyle.Bold);
      this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(30, 42, 58);
      this.lblTitle.Location = new System.Drawing.Point(20, 16);
      this.lblTitle.Name = "lblTitle";
      this.lblTitle.Text = "User Management";

      // ── Separator ────────────────────────────────────────────
      this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(220, 225, 232);
      this.pnlSeparator.Location = new System.Drawing.Point(20, 44);
      this.pnlSeparator.Size = new System.Drawing.Size(760, 1);
      this.pnlSeparator.Name = "pnlSeparator";

      // ── Create Group ─────────────────────────────────────────
      this.grpCreate.Text = "Create New User";
      this.grpCreate.Location = new System.Drawing.Point(20, 55);
      this.grpCreate.Name = "grpCreate";
      this.grpCreate.Size = new System.Drawing.Size(760, 100);
      this.grpCreate.Controls.Add(this.lblUsername);
      this.grpCreate.Controls.Add(this.txtNewUsername);
      this.grpCreate.Controls.Add(this.lblPassword);
      this.grpCreate.Controls.Add(this.txtNewPassword);
      this.grpCreate.Controls.Add(this.lblRole);
      this.grpCreate.Controls.Add(this.lookUpEditRole);
      this.grpCreate.Controls.Add(this.btnCreate);

      // lblUsername
      this.lblUsername.Location = new System.Drawing.Point(10, 34);
      this.lblUsername.Text = "Username";
      this.lblUsername.Name = "lblUsername";

      // txtNewUsername
      this.txtNewUsername.Location = new System.Drawing.Point(10, 52);
      this.txtNewUsername.Name = "txtNewUsername";
      this.txtNewUsername.Size = new System.Drawing.Size(200, 30);
      this.txtNewUsername.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.txtNewUsername.Properties.Appearance.Options.UseFont = true;

      // lblPassword
      this.lblPassword.Location = new System.Drawing.Point(224, 34);
      this.lblPassword.Text = "Password";
      this.lblPassword.Name = "lblPassword";

      // txtNewPassword
      this.txtNewPassword.Location = new System.Drawing.Point(224, 52);
      this.txtNewPassword.Name = "txtNewPassword";
      this.txtNewPassword.Size = new System.Drawing.Size(200, 30);
      this.txtNewPassword.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.txtNewPassword.Properties.Appearance.Options.UseFont = true;
      this.txtNewPassword.Properties.PasswordChar = '\u2022';

      // lblRole
      this.lblRole.Location = new System.Drawing.Point(438, 34);
      this.lblRole.Text = "Role";
      this.lblRole.Name = "lblRole";

      // lookUpEditRole
      this.lookUpEditRole.Location = new System.Drawing.Point(438, 52);
      this.lookUpEditRole.Name = "lookUpEditRole";
      this.lookUpEditRole.Size = new System.Drawing.Size(150, 30);
      this.lookUpEditRole.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.lookUpEditRole.Properties.Appearance.Options.UseFont = true;
      this.lookUpEditRole.Properties.DisplayMember = "Name";
      this.lookUpEditRole.Properties.ValueMember = "Name";
      this.lookUpEditRole.Properties.NullText = "Select role...";
      this.lookUpEditRole.Properties.ShowHeader = false;
      this.lookUpEditRole.Properties.TextEditStyle =
        DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

      // btnCreate
      this.btnCreate.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      this.btnCreate.Appearance.Options.UseBackColor = true;
      this.btnCreate.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnCreate.Appearance.Options.UseForeColor = true;
      this.btnCreate.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F,
        System.Drawing.FontStyle.Bold);
      this.btnCreate.Appearance.Options.UseFont = true;
      this.btnCreate.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnCreate.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnCreate.Location = new System.Drawing.Point(602, 48);
      this.btnCreate.Name = "btnCreate";
      this.btnCreate.Size = new System.Drawing.Size(140, 34);
      this.btnCreate.Text = "Create User";
      this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);

      // ── Users Group ──────────────────────────────────────────
      this.grpUsers.Text = "Existing Users";
      this.grpUsers.Location = new System.Drawing.Point(20, 168);
      this.grpUsers.Name = "grpUsers";
      this.grpUsers.Size = new System.Drawing.Size(760, 220);
      this.grpUsers.Controls.Add(this.gridUsers);
      this.grpUsers.Controls.Add(this.pnlGridButtons);

      // gridUsers
      this.gridUsers.AllowUserToAddRows    = false;
      this.gridUsers.AllowUserToDeleteRows = false;
      this.gridUsers.ReadOnly              = true;
      this.gridUsers.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridUsers.MultiSelect           = false;
      this.gridUsers.ColumnHeadersHeightSizeMode =
        System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
      this.gridUsers.Name = "gridUsers";
      this.gridUsers.RowHeadersVisible = false;
      this.gridUsers.AutoSizeColumnsMode =
        System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridUsers.Font = new System.Drawing.Font("Segoe UI", 10F);
      this.gridUsers.BackgroundColor = System.Drawing.Color.White;
      this.gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;

      // pnlGridButtons
      this.pnlGridButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.pnlGridButtons.Height = 46;
      this.pnlGridButtons.Name = "pnlGridButtons";
      this.pnlGridButtons.Controls.Add(this.btnDelete);
      this.pnlGridButtons.Controls.Add(this.btnResetPassword);
      this.pnlGridButtons.Controls.Add(this.btnRefresh);

      // btnDelete
      this.btnDelete.Appearance.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
      this.btnDelete.Appearance.Options.UseBackColor = true;
      this.btnDelete.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnDelete.Appearance.Options.UseForeColor = true;
      this.btnDelete.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnDelete.Location = new System.Drawing.Point(6, 7);
      this.btnDelete.Name = "btnDelete";
      this.btnDelete.Size = new System.Drawing.Size(120, 32);
      this.btnDelete.Text = "Delete User";
      this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

      // btnResetPassword
      this.btnResetPassword.Appearance.BackColor = System.Drawing.Color.FromArgb(245, 124, 0);
      this.btnResetPassword.Appearance.Options.UseBackColor = true;
      this.btnResetPassword.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnResetPassword.Appearance.Options.UseForeColor = true;
      this.btnResetPassword.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnResetPassword.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnResetPassword.Location = new System.Drawing.Point(134, 7);
      this.btnResetPassword.Name = "btnResetPassword";
      this.btnResetPassword.Size = new System.Drawing.Size(140, 32);
      this.btnResetPassword.Text = "Reset Password";
      this.btnResetPassword.Click += new System.EventHandler(this.BtnResetPassword_Click);

      // btnRefresh
      this.btnRefresh.Location = new System.Drawing.Point(282, 7);
      this.btnRefresh.Name = "btnRefresh";
      this.btnRefresh.Size = new System.Drawing.Size(90, 32);
      this.btnRefresh.Text = "Refresh";
      this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

      // ── Locked Accounts Group ─────────────────────────────────
      this.grpLocked.Text     = "Comptes verrouillés (brute force)";
      this.grpLocked.Location = new System.Drawing.Point(20, 398);
      this.grpLocked.Name     = "grpLocked";
      this.grpLocked.Size     = new System.Drawing.Size(760, 200);
      this.grpLocked.Controls.Add(this.gridLocked);
      this.grpLocked.Controls.Add(this.pnlLockedButtons);

      // gridLocked
      this.gridLocked.AllowUserToAddRows    = false;
      this.gridLocked.AllowUserToDeleteRows = false;
      this.gridLocked.ReadOnly              = true;
      this.gridLocked.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.gridLocked.MultiSelect           = false;
      this.gridLocked.RowHeadersVisible     = false;
      this.gridLocked.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.gridLocked.Dock                  = System.Windows.Forms.DockStyle.Fill;
      this.gridLocked.Name                  = "gridLocked";
      this.gridLocked.Font                  = new System.Drawing.Font("Segoe UI", 9.5F);
      this.gridLocked.BackgroundColor       = System.Drawing.Color.White;
      this.gridLocked.BorderStyle           = System.Windows.Forms.BorderStyle.None;

      // pnlLockedButtons
      this.pnlLockedButtons.Dock   = System.Windows.Forms.DockStyle.Bottom;
      this.pnlLockedButtons.Height = 46;
      this.pnlLockedButtons.Name   = "pnlLockedButtons";
      this.pnlLockedButtons.Controls.Add(this.btnUnlock);
      this.pnlLockedButtons.Controls.Add(this.btnRefreshLocked);

      // btnUnlock
      this.btnUnlock.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
      this.btnUnlock.Appearance.Options.UseBackColor = true;
      this.btnUnlock.Appearance.ForeColor = System.Drawing.Color.White;
      this.btnUnlock.Appearance.Options.UseForeColor = true;
      this.btnUnlock.LookAndFeel.UseDefaultLookAndFeel = false;
      this.btnUnlock.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      this.btnUnlock.Location = new System.Drawing.Point(6, 7);
      this.btnUnlock.Name     = "btnUnlock";
      this.btnUnlock.Size     = new System.Drawing.Size(140, 32);
      this.btnUnlock.Text     = "Déverrouiller";
      this.btnUnlock.Click   += new System.EventHandler(this.BtnUnlock_Click);

      // btnRefreshLocked
      this.btnRefreshLocked.Location = new System.Drawing.Point(154, 7);
      this.btnRefreshLocked.Name     = "btnRefreshLocked";
      this.btnRefreshLocked.Size     = new System.Drawing.Size(90, 32);
      this.btnRefreshLocked.Text     = "Actualiser";
      this.btnRefreshLocked.Click   += new System.EventHandler(this.BtnRefreshLocked_Click);

      // ── Form ─────────────────────────────────────────────────
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 620);
      this.MinimumSize = new System.Drawing.Size(800, 620);
      this.Name = "UserManagementForm";
      this.Text = "User Management";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

      this.Controls.Add(this.lblTitle);
      this.Controls.Add(this.pnlSeparator);
      this.Controls.Add(this.grpCreate);
      this.Controls.Add(this.grpUsers);
      this.Controls.Add(this.grpLocked);

      ((System.ComponentModel.ISupportInitialize)(this.grpCreate)).EndInit();
      this.grpCreate.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.txtNewUsername.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.txtNewPassword.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.lookUpEditRole.Properties)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpUsers)).EndInit();
      this.grpUsers.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.grpLocked)).EndInit();
      this.grpLocked.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.gridLocked)).EndInit();
      this.ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl         lblTitle;
    private System.Windows.Forms.Panel                  pnlSeparator;

    private DevExpress.XtraEditors.GroupControl         grpCreate;
    private DevExpress.XtraEditors.LabelControl         lblUsername;
    private DevExpress.XtraEditors.TextEdit             txtNewUsername;
    private DevExpress.XtraEditors.LabelControl         lblPassword;
    private DevExpress.XtraEditors.TextEdit             txtNewPassword;
    private DevExpress.XtraEditors.LabelControl         lblRole;
    private DevExpress.XtraEditors.LookUpEdit            lookUpEditRole;
    private DevExpress.XtraEditors.SimpleButton         btnCreate;

    private DevExpress.XtraEditors.GroupControl         grpUsers;
    private System.Windows.Forms.DataGridView           gridUsers;
    private System.Windows.Forms.Panel                  pnlGridButtons;
    private DevExpress.XtraEditors.SimpleButton         btnDelete;
    private DevExpress.XtraEditors.SimpleButton         btnResetPassword;
    private DevExpress.XtraEditors.SimpleButton         btnRefresh;

    private DevExpress.XtraEditors.GroupControl         grpLocked;
    private System.Windows.Forms.DataGridView           gridLocked;
    private System.Windows.Forms.Panel                  pnlLockedButtons;
    private DevExpress.XtraEditors.SimpleButton         btnUnlock;
    private DevExpress.XtraEditors.SimpleButton         btnRefreshLocked;
  }
}
