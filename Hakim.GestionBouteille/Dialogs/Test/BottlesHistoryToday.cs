using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class BottlesHistoryToday : Form
  {
   #region Fields
 
   Data.BottlesEntities bottlesEntities = new Data.BottlesEntities();   

   #endregion

   #region Constructor

   public BottlesHistoryToday()
   {
    InitializeComponent();
    ApplyLanguage();
   }

   private void ApplyLanguage()
   {
     this.Text        = Properties.Resources.Label_BottlesHistoryToday;
     cbSite.Text      = Properties.Resources.FormCaption_Site;
     cbOperation.Text = Properties.Resources.Label_Operation;
     cmdSearch.Text   = Properties.Resources.Btn_Search;
     cmdPrint.Text    = Properties.Resources.Btn_Print;
     cmdClose.Text    = Properties.Resources.Btn_Close;
   }

   #endregion

   #region Form

   private void cmdSearch_Click(object sender, EventArgs e)
   {
     bool result = false;
     ushort operation = 0;
     string site = "";
     operation = !cbOperation.Checked ? (ushort)0 : GetSelectedValueAsUshort(comboOperations);
     site = !cbSite.Checked ? "" : GetSelectedValueAsString(comboSites);
     if (operation == 0 && string.IsNullOrEmpty(site))     
     {
      throw new ArgumentException(Properties.Resources.Message_CritereDeRecherche);
     }
     else
     {
       result = bottlesEntities.LoadHistoryToday(operation, site);
     }

     if (result)
     {
       gridResultat.DataSource = bottlesEntities.DefaultView;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.Id].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.Owner].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.Uid].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.Command].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.ControlResult].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.LastFiller].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.LastFillerSite].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.Manufacturer].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.ManufacturingDate].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.MaxPressure].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.MinPressure].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.CurrentDate ].Visible = false;
       cmdPrint.Enabled = true;
       try
       {
         foreach (DataGridViewColumn column in gridResultat.Columns)
         {
           column.HeaderText = Data.BottlesEntities.ColumnTitles.ColumnToTitle(column.DataPropertyName);
         }
       }
       catch
       {
       }
     }
     else
     {
       gridResultat.DataSource = null;
       cmdPrint.Enabled = false;
       throw new ArgumentException(Properties.Resources.Message_NoSearchresult);
     }
     
   }

    private void BottlesHistoryToday_Load(object sender, EventArgs e)
    {
      // In-memory list — instant
      App.BindKeyPairCombobox(comboOperations, App.OperationList(false));
      cbOperation.Checked = false;
      cbSite.Checked = false;

      // DB-backed list — load in background
      Task.Run(() =>
      {
        var sites = App.SiteList(false);
        BeginInvoke(new MethodInvoker(() =>
        {
          App.BindKeyPairCombobox(comboSites, sites);
        }));
      });
    }

    private void cbSite_CheckedChanged(object sender, EventArgs e)
    {
      comboSites.Enabled = cbSite.Checked;    
    
    }

    private void cbOperation_CheckedChanged(object sender, EventArgs e)
    {  
     comboOperations.Enabled = cbOperation.Checked;  
    }

    private void cmdPrint_Click(object sender, EventArgs e)
    {
      var report = ReportTranslator.LoadFresh(
          typeof(Reports.BottleHistoryToday).Assembly,
          "Hakim.GestionBouteille.Reports.BottleHistoryToday.rpt");
      report.SetDataSource(bottlesEntities.DefaultView);
      ReportTranslator.SetTitle(report, Properties.Resources.Report_BottleHistoryTodayTitle);
      ReportTranslator.ForceHeaderTitle(report, Properties.Resources.Report_BottleHistoryTodayTitle);
      ReportTranslator.TranslateTextObjects(report, new Dictionary<string, string>
      {
          { "Today's Operations", Properties.Resources.Report_BottleHistoryTodayTitle },
          { "Historique du jour", Properties.Resources.Report_BottleHistoryTodayTitle },
          { "عمليات اليوم",       Properties.Resources.Report_BottleHistoryTodayTitle },
          { "Weight",      Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
          { "Poids",       Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
          { "CurrentDate", Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.CurrentDate) },
          { "PreviousDate",Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.PreviousDate) },
          { "NextDate",    Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.NextDate) },
      });
      ReportTranslator.ApplyModernStyle(report);
      string tmpPath = report.FileName;
      using (var frm = new ReportForm(report, Properties.Resources.Report_BottleHistoryTodayTitle)) { frm.ShowDialog(this); }
      report.Close();
      report.Dispose();
      try { System.IO.File.Delete(tmpPath); } catch { }
      GC.Collect();
      GC.WaitForPendingFinalizers();
      GC.Collect();
    }

   #endregion


    #region internal methods

    internal void Clear()
    {
      comboOperations.SelectedIndex = -1;
      comboSites.SelectedIndex = -1;
    }

    #endregion

    #region Private methods

    private string GetSelectedValueAsString(ComboBox comboBox)
    {
      try
      {
        return (string)comboBox.SelectedValue;
      }
      catch
      {
        return "";
      }
    }

    private ushort GetSelectedValueAsUshort(ComboBox comboBox)
    {
      try
      {
        return (ushort)(comboBox.SelectedValue);
      }
      catch
      {
        return 0;
      }
    }

    #endregion

   
  }
}