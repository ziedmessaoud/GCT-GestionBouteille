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
  public partial class BottlesHistory : Form
  {
   #region Fields

    Data.BottlesEntities bottlesEntities = new Data.BottlesEntities();
        
   #endregion

    #region Constructor

    public BottlesHistory()
    {
     InitializeComponent();
     ApplyLanguage();
    }

    #endregion

    #region Language

    private void ApplyLanguage()
    {
      lblFormTitle.Text    = Properties.Resources.Label_BottlesHistory;
      this.Text            = Properties.Resources.Label_BottlesHistory;
      grpPeriod.Text       = Properties.Resources.Label_Period;
      label2.Text          = Properties.Resources.Label_FinalDate;
      label1.Text          = Properties.Resources.Label_BeginDate;
      grpSearch.Text       = Properties.Resources.Label_SearchBy;
      cbSite.Text          = Properties.Resources.Label_BySite;
      cbOperation.Text     = Properties.Resources.Label_ByOperation;
      cbManufacturer.Text  = Properties.Resources.Label_ByManufacturer;
      cbType.Text          = Properties.Resources.Label_ByType;
      cmdSearch.Text       = Properties.Resources.Btn_Search;
      cmdPrint.Text        = Properties.Resources.Btn_Print;
      cmdClose.Text        = Properties.Resources.Btn_Close;
    }

    #endregion

    #region Form

    private void EtatsForm_Load(object sender, EventArgs e)
    {
      // In-memory list — instant, do on UI thread
      App.BindKeyPairCombobox(comboOperations, App.OperationList(false));
      cbOperation.Checked = false;
      cbSite.Checked = false;
      cbType.Checked = false;
      cbManufacturer.Checked = false;

      // DB-backed lists — load in background so the form opens immediately
      Task.Run(() =>
      {
        var manufacturers = App.ManufacturerList(false);
        var sites         = App.SiteList(false);
        var types         = App.TypeList(false);
        BeginInvoke(new MethodInvoker(() =>
        {
          App.BindKeyPairCombobox(comboManufacturers, manufacturers);
          App.BindKeyPairCombobox(comboSites,         sites);
          App.BindKeyPairCombobox(comboTypes,         types);
        }));
      });
    }

    private void cmdSearch_Click(object sender, EventArgs e)
    {
      DateTime initialDate;
      DateTime finalDate;
      ushort operation = 0;
      byte type = 0;
      string site = "";
      string manufacturer = "";

      bool result = false;


      DateTime.TryParse(txtBeginDate.Text, out initialDate);
      DateTime.TryParse(txtFinalDate.Text, out finalDate);
      operation = !cbOperation.Checked? (ushort)0 : GetSelectedValueAsUshort(comboOperations);
      type = !cbType.Checked? (byte)0 : GetSelectedValueAsByte(comboTypes);
      site = !cbSite.Checked? "" : GetSelectedValueAsString(comboSites);
      manufacturer = !cbManufacturer.Checked? "" : GetSelectedValueAsString(comboManufacturers);

      if (initialDate == DateTime.MinValue && 
        finalDate == DateTime.MinValue && 
        type == 0 && 
        operation == 0 &&
        string.IsNullOrEmpty(site) &&
        string.IsNullOrEmpty(manufacturer)){

       throw new ArgumentException(Properties.Resources.Message_CritereDeRecherche);
     }
      else {
       result = bottlesEntities.LoadHistory(initialDate, finalDate, type, 
         operation, site, manufacturer);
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
      // gridResultat.Columns[Data.BottlesEntities.ColumnNames.Manufacturer].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.ManufacturingDate].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.MaxPressure].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.MinPressure].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.PreviousDate].Visible = false;
       gridResultat.Columns[Data.BottlesEntities.ColumnNames.NextDate].Visible = false;
       cmdPrint.Enabled = true;    
       try
       {
         foreach (DataGridViewColumn column in gridResultat.Columns)
         {
           column.HeaderText =Data.BottlesEntities.ColumnTitles.ColumnToTitle(column.DataPropertyName);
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

    private void cmdPrint_Click(object sender, EventArgs e)
    {
      var report = ReportTranslator.LoadFresh(
          typeof(Reports.BottlesHistory).Assembly,
          "Hakim.GestionBouteille.Reports.BottlesHistory.rpt");
      report.SetDataSource(bottlesEntities.DefaultView);
      ReportTranslator.SetTitle(report, Properties.Resources.Report_BottlesHistoryTitle);
      ReportTranslator.ForceHeaderTitle(report, Properties.Resources.Report_BottlesHistoryTitle);
      ReportTranslator.TranslateTextObjects(report, new Dictionary<string, string>
      {
          { "Bottles History",           Properties.Resources.Report_BottlesHistoryTitle },
          { "Historique des bouteilles", Properties.Resources.Report_BottlesHistoryTitle },
          { "سجل القوارير",              Properties.Resources.Report_BottlesHistoryTitle },
          { "Weight",      Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
          { "Poids",       Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
          { "CurrentDate", Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.CurrentDate) },
          { "PreviousDate",Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.PreviousDate) },
          { "NextDate",    Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.NextDate) },
      });
      ReportTranslator.ApplyModernStyle(report);
      string tmpPath = report.FileName;
      using (var frm = new ReportForm(report, Properties.Resources.Report_BottlesHistoryTitle)) { frm.ShowDialog(this); }
      report.Close();
      report.Dispose();
      try { System.IO.File.Delete(tmpPath); } catch { }
      // Force the CLR to finalize any Crystal Reports COM wrappers immediately.
      // Two passes: first collects the form/viewer; second collects objects
      // created by finalizers. Without this, stale CR engine rendering state
      // (fonts, GDI contexts) can bleed into the next print and corrupt layout.
      GC.Collect();
      GC.WaitForPendingFinalizers();
      GC.Collect();
    }

    private void cbOperation_CheckedChanged(object sender, EventArgs e)
    {
     comboOperations.Enabled = cbOperation.Checked;
    }

    private void cbManufacturer_CheckedChanged(object sender, EventArgs e)
    {
      comboManufacturers.Enabled = cbManufacturer.Checked;
    }

    private void cbType_CheckedChanged(object sender, EventArgs e)
    {
      comboTypes.Enabled = cbType.Checked;
    }

    private void cbSite_CheckedChanged(object sender, EventArgs e)
    {
      comboSites.Enabled = cbSite.Checked;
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

    private byte GetSelectedValueAsByte(ComboBox comboBox)
    {
      try
      {
        return (byte)comboBox.SelectedValue;
      }
      catch
      {
        return 0;
      }
    }

    private ushort  GetSelectedValueAsUshort(ComboBox comboBox)
    {
      try
      {
        return (ushort )(comboBox.SelectedValue) ;  
      }
      catch
      {
        return 0;
      }
    }

    private int GetSelectedValueAsInt(ComboBox comboBox)
    {
      try
      {
        return (int)(comboBox.SelectedValue);
      }
      catch
      {
        return 0;
      }
    }

    #endregion

    #region internal methods

    internal void Clear()
    {
      comboTypes.SelectedIndex = -1;
      comboOperations.SelectedIndex = -1;
      comboSites.SelectedIndex = -1;
      comboManufacturers.SelectedIndex = -1;  
    }

    #endregion
  }
}