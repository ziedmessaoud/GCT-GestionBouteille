using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using Hakim.GestionBouteille.Forms;
using Hakim.GestionBouteille.Localization;
using DevExpress.Skins;
using DevExpress.LookAndFeel;

namespace Hakim.GestionBouteille
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Apply saved language BEFORE any form is created
            LanguageManager.LoadSaved();

            // Apply DevExpress skin BEFORE any form is created
            SkinManager.EnableFormSkins();
            SkinManager.EnableMdiFormSkins();
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

            Application.EnableVisualStyles();
            Application.ThreadException +=new ThreadExceptionEventHandler(HandleException); 
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
              Application.Run(new LoginForm());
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
