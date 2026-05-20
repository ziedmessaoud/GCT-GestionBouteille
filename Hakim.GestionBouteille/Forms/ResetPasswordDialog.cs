using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Hakim.GestionBouteille.Forms
{
  /// <summary>
  /// Simple dialog to enter a new password when resetting a user account.
  /// </summary>
  public class ResetPasswordDialog : Form
  {
    private LabelControl  lblInfo;
    private LabelControl  lblNew;
    private TextEdit      txtNew;
    private LabelControl  lblConfirm;
    private TextEdit      txtConfirm;
    private SimpleButton  btnOk;
    private SimpleButton  btnCancel;

    public string NewPassword { get; private set; }

    public ResetPasswordDialog(string username)
    {
      Text            = "Reset Password";
      FormBorderStyle = FormBorderStyle.FixedDialog;
      StartPosition   = FormStartPosition.CenterParent;
      ClientSize      = new System.Drawing.Size(360, 210);
      MaximizeBox     = false;
      MinimizeBox     = false;

      lblInfo = new LabelControl
      {
        Text     = $"Set new password for: {username}",
        Location = new System.Drawing.Point(16, 16),
        AutoSizeMode = LabelAutoSizeMode.None,
        Size     = new System.Drawing.Size(328, 20),
      };
      lblInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5f,
        System.Drawing.FontStyle.Bold);

      lblNew = new LabelControl { Text = "New Password", Location = new System.Drawing.Point(16, 50) };

      txtNew = new TextEdit { Location = new System.Drawing.Point(16, 68), Size = new System.Drawing.Size(328, 30) };
      txtNew.Properties.PasswordChar   = '\u2022';
      txtNew.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10f);
      txtNew.Properties.Appearance.Options.UseFont = true;

      lblConfirm = new LabelControl { Text = "Confirm Password", Location = new System.Drawing.Point(16, 108) };

      txtConfirm = new TextEdit { Location = new System.Drawing.Point(16, 126), Size = new System.Drawing.Size(328, 30) };
      txtConfirm.Properties.PasswordChar   = '\u2022';
      txtConfirm.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10f);
      txtConfirm.Properties.Appearance.Options.UseFont = true;

      btnOk = new SimpleButton
      {
        Text = "Save", Location = new System.Drawing.Point(160, 168),
        Size = new System.Drawing.Size(90, 32), DialogResult = DialogResult.None,
      };
      btnOk.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
      btnOk.Appearance.Options.UseBackColor = true;
      btnOk.Appearance.ForeColor = System.Drawing.Color.White;
      btnOk.Appearance.Options.UseForeColor = true;
      btnOk.LookAndFeel.UseDefaultLookAndFeel = false;
      btnOk.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
      btnOk.Click += BtnOk_Click;

      btnCancel = new SimpleButton
      {
        Text = "Cancel", Location = new System.Drawing.Point(258, 168),
        Size = new System.Drawing.Size(86, 32), DialogResult = DialogResult.Cancel,
      };

      Controls.AddRange(new Control[]
        { lblInfo, lblNew, txtNew, lblConfirm, txtConfirm, btnOk, btnCancel });

      AcceptButton = btnOk;
      CancelButton = btnCancel;
    }

    private void BtnOk_Click(object sender, EventArgs e)
    {
      if (string.IsNullOrEmpty(txtNew.Text))
      {
        XtraMessageBox.Show("Password cannot be empty.", "Validation",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      if (txtNew.Text != txtConfirm.Text)
      {
        XtraMessageBox.Show("Passwords do not match.", "Validation",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      NewPassword  = txtNew.Text;
      DialogResult = DialogResult.OK;
      Close();
    }
  }
}
