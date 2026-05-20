using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Resources;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Localization;
using Hakim.GestionBouteille.Services;

namespace Hakim.GestionBouteille.Forms
{
  public partial class LoginForm : Form
  {
    // =========================================================
    // Fields
    // =========================================================

    private Point _dragOffset;

    // Convenience accessor for the resource manager
    static string Res(string key) =>
      Properties.Resources.ResourceManager.GetString(key) ?? key;

    // Colors
    static readonly Color BgTop    = Color.FromArgb(31,  42,  56);
    static readonly Color BgBottom = Color.FromArgb(44,  62,  80);
    static readonly Color Accent   = Color.FromArgb(30, 136, 229);   // #1e88e5 blue

    // =========================================================
    // Constructor
    // =========================================================

    public LoginForm()
    {
      InitializeComponent();

      AcceptButton = btnLogin;
      KeyPreview   = true;

      // Drag support — allow moving the borderless form
      panelTop.MouseDown += Drag_MouseDown;
      panelTop.MouseMove += Drag_MouseMove;

      BuildLanguageButtons();
    }

    // =========================================================
    // Form events
    // =========================================================

    private void LoginForm_Load(object sender, EventArgs e)
    {
      ApplyLanguage();
      txtUsername.Focus();
      AttachInputIcons();
      LoadLogo();
    }

    // =========================================================
    // Language switcher
    // =========================================================

    private void BuildLanguageButtons()
    {
      var langs = new[] { ("EN", "en"), ("FR", "fr"), ("\u0639", "ar") };
      int x = 8;
      foreach (var (label, code) in langs)
      {
        string capturedCode = code;
        var btn = new SimpleButton
        {
          Text    = label,
          Size    = new Size(30, 22),
          Location = new Point(x, 9),
          LookAndFeel = { UseDefaultLookAndFeel = false,
                          Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat },
        };
        btn.Appearance.Font    = new Font("Segoe UI", 8f, FontStyle.Bold);
        btn.Appearance.Options.UseFont = true;

        btn.Click += (s, e) =>
        {
          LanguageManager.SetLanguage(capturedCode);
          ApplyLanguage();
        };
        panelTop.Controls.Add(btn);
        x += 34;
      }
      UpdateLangButtonColors();
    }

    private void UpdateLangButtonColors()
    {
      foreach (Control c in panelTop.Controls)
      {
        if (!(c is SimpleButton btn)) continue;
        // Skip the close button (×)
        if (btn.Name == "btnClose") continue;

        bool active = (btn.Text == "EN" && LanguageManager.Current == "en") ||
                      (btn.Text == "FR" && LanguageManager.Current == "fr") ||
                      (btn.Text == "\u0639" && LanguageManager.Current == "ar");

        btn.Appearance.BackColor = active
          ? Color.FromArgb(30, 136, 229)
          : Color.FromArgb(55, 70, 88);
        btn.Appearance.Options.UseBackColor = true;
        btn.Appearance.ForeColor = Color.White;
        btn.Appearance.Options.UseForeColor = true;
      }
    }

    /// <summary>
    /// Updates every visible string on the form from the current ResourceManager culture.
    /// Call after LanguageManager.SetLanguage() or on Load.
    /// </summary>
    public void ApplyLanguage()
    {
      lblTitle.Text    = Res("Login_Title");
      lblSubtitle.Text = Res("Login_Subtitle");
      lblUsername.Text = Res("Login_Username");
      lblPassword.Text = Res("Login_Password");
      btnLogin.Text    = Res("Login_Button");
      chkRemember.Properties.Caption = Res("Login_RememberMe");

      // RTL mirroring for Arabic
      RightToLeft       = LanguageManager.IsRTL ? RightToLeft.Yes : RightToLeft.No;
      RightToLeftLayout = LanguageManager.IsRTL;

      UpdateLangButtonColors();
      Refresh();
    }

    // =========================================================
    // Background — dark gradient
    // =========================================================

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      using (var brush = new LinearGradientBrush(
        ClientRectangle, BgTop, BgBottom, LinearGradientMode.Vertical))
      {
        e.Graphics.FillRectangle(brush, ClientRectangle);
      }
    }

    // Card shadow — drawn before the card paints itself
    protected override void OnPaint(PaintEventArgs e)
    {
      base.OnPaint(e);

      // Soft shadow: 4 semi-transparent rectangles offset +4px
      var shadow = new Rectangle(
        panelCard.Left + 4, panelCard.Top + 6,
        panelCard.Width,    panelCard.Height);

      for (int i = 4; i >= 1; i--)
      {
        int alpha = 18 * i;
        using (var b = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
          e.Graphics.FillRectangle(b, shadow.X + (4 - i), shadow.Y + (4 - i),
            shadow.Width, shadow.Height);
      }
    }

    // =========================================================
    // Logo loading
    // =========================================================

    void LoadLogo()
    {
      // Try to load from Resources folder next to the executable
      string[] candidates =
      {
        System.IO.Path.Combine(Application.StartupPath, "Resources", "logo.png"),
        System.IO.Path.Combine(Application.StartupPath, "logo.png"),
      };

      foreach (var path in candidates)
      {
        if (System.IO.File.Exists(path))
        {
          try
          {
            picLogo.Image = Image.FromFile(path);
            return;
          }
          catch { }
        }
      }

      // Fallback: draw a simple "GCT" monogram
      picLogo.Image = DrawMonogram();
    }

    static Image DrawMonogram()
    {
      const int sz = 60;
      var bmp = new Bitmap(sz, sz);
      using (var g = Graphics.FromImage(bmp))
      {
        g.SmoothingMode     = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        // Circle background
        using (var b = new SolidBrush(Color.FromArgb(30, 136, 229)))
          g.FillEllipse(b, 0, 0, sz - 1, sz - 1);

        // Initials
        using (var f = new Font("Segoe UI", 16f, FontStyle.Bold))
        using (var b = new SolidBrush(Color.White))
        {
          var sf = new StringFormat
          {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
          };
          g.DrawString("GCT", f, b, new RectangleF(0, 0, sz, sz), sf);
        }
      }
      return bmp;
    }

    // =========================================================
    // Input icons — EditorButton on the left side of TextEdit
    // =========================================================

    void AttachInputIcons()
    {
      AttachLeftIcon(txtUsername, "\uE77B", "Segoe MDL2 Assets");  // person
      AttachLeftIcon(txtPassword, "\uE72E", "Segoe MDL2 Assets");  // lock
    }

    static void AttachLeftIcon(DevExpress.XtraEditors.ButtonEdit editor, string glyph, string fontFamily)
    {
      const int IconSize = 18;

      var bmp = new Bitmap(IconSize, IconSize);
      using (var g = Graphics.FromImage(bmp))
      {
        g.Clear(Color.Transparent);
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        using (var f = new Font(fontFamily, 10f))
        using (var b = new SolidBrush(Color.FromArgb(140, 140, 155)))
          g.DrawString(glyph, f, b, 0f, 1f);
      }

      var btn = new EditorButton(ButtonPredefines.Glyph)
      {
        IsLeft  = true,
        Width   = IconSize + 8,
        Image   = bmp,
        Enabled = false,
      };

      editor.Properties.Buttons.Clear();
      editor.Properties.Buttons.Add(btn);
    }

    // =========================================================
    // Drag — move the borderless form
    // =========================================================

    private void Drag_MouseDown(object sender, MouseEventArgs e)
    {
      if (e.Button == MouseButtons.Left)
        _dragOffset = new Point(
          e.X + ((Control)sender).Left,
          e.Y + ((Control)sender).Top);
    }

    private void Drag_MouseMove(object sender, MouseEventArgs e)
    {
      if (e.Button == MouseButtons.Left)
        Location = new Point(
          Location.X + e.X + ((Control)sender).Left - _dragOffset.X,
          Location.Y + e.Y + ((Control)sender).Top  - _dragOffset.Y);
    }

    // =========================================================
    // Close button
    // =========================================================

    private void BtnClose_Click(object sender, EventArgs e)
    {
      Application.Exit();
    }

    // =========================================================
    // Login
    // =========================================================

    private void BtnLogin_Click(object sender, EventArgs e)
    {
      string username = txtUsername.Text.Trim();
      string password = txtPassword.Text;

      if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
      {
        XtraMessageBox.Show(
          Res("Login_EnterCredentials"),
          Res("Login_Button"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      btnLogin.Enabled = false;
      btnLogin.Text    = Res("Login_SigningIn");

      var result = AuthService.Login(username, password);

      btnLogin.Enabled = true;
      btnLogin.Text    = Res("Login_Button");

      if (result.Success)
      {
        AuditService.Log("LOGIN", "Auth", $"User '{username}' logged in");
        SessionService.StartSession(SessionManager.UserId, SessionManager.Username);

        var main = new MainForm(this);
        main.FormClosed += (s, ev) => { if (!this.Visible) Application.Exit(); };
        main.Show();
        Hide();
      }
      else
      {
        XtraMessageBox.Show(
          result.Message,
          Res("Login_Failed"), MessageBoxButtons.OK, MessageBoxIcon.Error);

        txtPassword.Text = string.Empty;
        txtPassword.Focus();
      }
    }

    // =========================================================
    // Keyboard
    // =========================================================

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
      if (keyData == Keys.Escape)
      {
        Application.Exit();
        return true;
      }
      return base.ProcessCmdKey(ref msg, keyData);
    }

    // =========================================================
    // Called by MainForm on auto-logout — resets fields
    // =========================================================

    public void ResetForReLogin()
    {
      txtUsername.Text = string.Empty;
      txtPassword.Text = string.Empty;
      ApplyLanguage();
      txtUsername.Focus();
    }
  }
}
