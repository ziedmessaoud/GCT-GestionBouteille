using System;
using System.Windows.Forms;
using System.Threading;
using Hakim.GestionBouteille.Server.Localization;
using DevExpress.Skins;
using DevExpress.LookAndFeel;

namespace Hakim.GestionBouteille.Server
{
  static class Program
  {
    [STAThread]
    static void Main()
    {
      // Apply saved language BEFORE any form is created
      LanguageManager.LoadSaved();

      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      Application.ThreadException += new ThreadExceptionEventHandler(HandleException);

      // DevExpress skin — same as client app
      SkinManager.EnableFormSkins();
      SkinManager.EnableMdiFormSkins();
      UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

      try
      {
        Application.Run(new MainForm());
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message);
      }
    }

    public static void HandleException(object sender, ThreadExceptionEventArgs e)
    {
      MessageBox.Show(e.Exception.Message);
    }
  }
}
