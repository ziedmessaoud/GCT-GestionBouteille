using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;
using Hakim.Network.Controls;
using Hakim.GestionBouteille.Shared;
using Hakim.Network;
using Hakim.GestionBouteille.Dialogs.Test;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class BottleHistory : Form
  {
   #region Fields

   Data.BottlesEntities bottlesEntities = new Data.BottlesEntities();
   readonly ConnectionControl connectionCtl = new ConnectionControl();
   long lastUId = 0;
    
   #endregion

   #region Constructor

   public BottleHistory()
   {
    InitializeComponent();
    ApplyLanguage();
    Controls.Add(connectionCtl);
    connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
    connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
    connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
   }

   private void ApplyLanguage()
   {
     this.Text          = Properties.Resources.Label_BottleHistory;
     label3.Text        = Properties.Resources.Label_UidTag;
     cbOperation.Text   = Properties.Resources.Label_Operation;
     cmdSearch.Text     = Properties.Resources.Btn_Search;
     cmdPrint.Text      = Properties.Resources.Btn_Print;
     cmdClose.Text      = Properties.Resources.Btn_Close;
   }

   #endregion 

   #region Form

   private void TestReport_Load(object sender, EventArgs e)
   {
    UpdateButtons(false);
    connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);
    App.BindKeyPairCombobox(comboOperations, App.OperationList(false));
    cbOperation.Checked = false;
   }

    private void BottleHistory_FormClosing(object sender, FormClosingEventArgs e)
    {
      connectionCtl.CloseConnection();
    }

   private void cmdPrint_Click(object sender, EventArgs e)
   {
     var report = ReportTranslator.LoadFresh(
         typeof(Reports.BottleHistory).Assembly,
         "Hakim.GestionBouteille.Reports.BottleHistory.rpt");
     report.SetDataSource(bottlesEntities.DefaultView);
     ReportTranslator.SetTitle(report, Properties.Resources.Report_BottleHistoryTitle);
     ReportTranslator.ForceHeaderTitle(report, Properties.Resources.Report_BottleHistoryTitle);
     ReportTranslator.TranslateTextObjects(report, new Dictionary<string, string>
     {
         { "Bottle History",             Properties.Resources.Report_BottleHistoryTitle },
         { "Historique d'une bouteille", Properties.Resources.Report_BottleHistoryTitle },
         { "سجل القارورة",               Properties.Resources.Report_BottleHistoryTitle },
         { "Weight",      Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
         { "Poids",       Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.Weight) },
         { "CurrentDate", Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.CurrentDate) },
         { "PreviousDate",Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.PreviousDate) },
         { "NextDate",    Data.BottlesEntities.ColumnTitles.ColumnToTitle(Data.BottlesEntities.ColumnNames.NextDate) },
     });
     ReportTranslator.ApplyModernStyle(report);
     string tmpPath = report.FileName;
     using (var frm = new ReportForm(report, Properties.Resources.Report_BottleHistoryTitle)) { frm.ShowDialog(this); }
     report.Close();
     report.Dispose();
     try { System.IO.File.Delete(tmpPath); } catch { }
     GC.Collect();
     GC.WaitForPendingFinalizers();
     GC.Collect();
   }
  
    private void cmdSearch_Click(object sender, EventArgs e)
    {  
     
      bool result = false;
      ushort operation = 0; 
      operation = !cbOperation.Checked ? (ushort)0 : GetSelectedValueAsUshort(comboOperations);

      if (operation == 0 && lastUId==0)     
      {
       throw new ArgumentException(Properties.Resources.Message_CritereDeRecherche);
      }
      else
      {
        result = bottlesEntities.SearchUid(operation,lastUId  );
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
        gridResultat.Columns[Data.BottlesEntities.ColumnNames.Type].Visible = false;        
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
  
    private void cbOperation_CheckedChanged(object sender, EventArgs e)
    {
     comboOperations.Enabled = cbOperation.Checked;
    }

    #endregion

   #region ConnectionCtl

   void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
   {
    UpdateButtons(true);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeInComming);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeOutComming);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeFilling);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeRejectingIn);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeRejectingOut);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModePaintingIn);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModePaintingOut);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeMaintenanceIn);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeMaintenanceOut);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeReplacementIn);
    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModeReplacementOut);

    connectionCtl.RegisterTerminalCommand((ushort)UserTerminalCommands.ScanModePressureTest);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
     if (e.Data != null)
     {
      switch (e.Data.Command)
       {
        case (ushort)UserTerminalCommands.ScanModeInComming:
        case (ushort)UserTerminalCommands.ScanModeOutComming:

        case (ushort)UserTerminalCommands.ScanModeFilling:

        case (ushort)UserTerminalCommands.ScanModeRejectingIn:
        case (ushort)UserTerminalCommands.ScanModeRejectingOut:

        case (ushort)UserTerminalCommands.ScanModePaintingIn:
        case (ushort)UserTerminalCommands.ScanModePaintingOut:

        case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
        case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:

        case (ushort)UserTerminalCommands.ScanModeReplacementIn:
        case (ushort)UserTerminalCommands.ScanModeReplacementOut:

        case (ushort)UserTerminalCommands.ScanModePressureTest:
          ShowBottleData(e.Data.Content);
          break;
        }
      }
    }

    #endregion

   #region internal methods

    internal void Clear()
    {
    comboOperations.SelectedIndex = -1;    
    }

    void ShowBottleData(string data)
    {
      try
      {
        BottleEntity bottleEntity = Common.ToBottleEnity(data);
        if (bottleEntity != null)
        {
          Invoke(new MethodInvoker(delegate
         {
           if (lastUId != bottleEntity.UId)
           {
             lastUId = bottleEntity.UId;
             txtUid.Text = bottleEntity.UIdAsString;   
           }
         }));
        }
      }
      catch
      {
      }
    }
  
   #endregion

   #region Private methods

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

    void UpdateButtons(bool enabled)
    {
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          cmdPrint.Enabled = enabled;
          cmdSearch.Enabled = enabled;
          //cmdClose.Enabled = enabled;
        }));
      }
      catch
      {

      }
    }

   #endregion
  
  }
}