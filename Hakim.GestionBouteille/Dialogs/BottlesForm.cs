using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.Network.Controls;
using Hakim.Network;
using Hakim.GestionBouteille.Shared;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class BottlesForm : Form
  {
    #region Fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    long lastUId = 0;

    #endregion

    #region Constructor

    public BottlesForm()
    {
     InitializeComponent();
     ApplyLanguage();
     Controls.Add(connectionCtl);
     connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
     connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
     connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    #region Language

    private void ApplyLanguage()
    {
      lblFormTitle.Text           = Properties.Resources.Label_BottleData;
      this.Text                   = Properties.Resources.Label_BottleData;
      grpTare.Text                = Properties.Resources.Label_Tare;
      lbTare.Text                 = Properties.Resources.Label_Tare;
      grpBottle.Text              = Properties.Resources.Label_Bouteille;
      label4.Text                 = Properties.Resources.FormCaption_BottleType;
      label7.Text                 = Properties.Resources.Label_Weight;
      grpPressure.Text            = Properties.Resources.Label_Pression;
      Min.Text                    = Properties.Resources.Label_Min;
      label10.Text                = Properties.Resources.Label_Max;
      grpManufacturer.Text        = Properties.Resources.FormCaption_Manufacturer;
      label21.Text                = Properties.Resources.Label_Nom;
      label13.Text                = Properties.Resources.Terminal_Date;
      grpOwner.Text               = Properties.Resources.FormCaption_Owner;
      label8.Text                 = Properties.Resources.Label_Nom;
      label5.Text                 = Properties.Resources.FormCaption_Site;
      grpLastFiller.Text          = Properties.Resources.Label_DernierEmplisseur;
      label9.Text                 = Properties.Resources.Label_Nom;
      label1.Text                 = Properties.Resources.FormCaption_Site;
      label11.Text                = Properties.Resources.Terminal_Date;
      grpRejecting.Text           = Properties.Resources.Label_Rejecting;
      lbPreviousRejecting.Text    = Properties.Resources.Label_Previous;
      lbNextRejcting.Text         = Properties.Resources.Label_Next;
      grpMaintenance.Text         = Properties.Resources.Label_Maintenance;
      lbPreviousMaintenance.Text  = Properties.Resources.Label_Previous;
      lbNextMaintenance.Text      = Properties.Resources.Label_Next;
      grpReplacement.Text         = Properties.Resources.Label_Replacement;
      lbPreviousReplacement.Text  = Properties.Resources.Label_Previous;
      lbNextReplacement.Text      = Properties.Resources.Label_Next;
      grpPainting.Text            = Properties.Resources.Label_Painting;
      lbPreviousPainting.Text     = Properties.Resources.Label_Previous;
      lbNextPainting.Text         = Properties.Resources.Label_Next;
      grpFilling.Text             = Properties.Resources.Label_Filling;
      lbPreviousFilling.Text      = Properties.Resources.Label_Previous;
      grpPressureTest.Text        = Properties.Resources.Label_PressureTest;
      label24.Text                = Properties.Resources.Label_ControlResult;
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
        switch(e.Data.Command){
          case (ushort) UserTerminalCommands.ScanModeInComming:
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

    #region Form

    private void BottlesForm_Load(object sender, EventArgs e)
    {
      UpdateButtons(false);
      connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);    
    }

    private void BottlesForm_FormClosing(object sender, FormClosingEventArgs e)
    {   
     connectionCtl.CloseConnection();  
    }

  
    #endregion

    #region private methods

    void UpdateButtons(bool enabled)
    {
      try
      {
        Invoke(new MethodInvoker(delegate
        {

        }));
      }
      catch { } 
    }

    void ShowBottleData(string data)
    {
      try
      {
        // Try BinaryFormatter deserialization (server-processed data)
        BottleEntity bottleEntity = Common.ToBottleEnity(data);

        // Fallback: raw RFID bytes from terminal not yet parsed by server
        if (bottleEntity == null)
        {
          bottleEntity = BottleEntity.CreateFullEntity(data);
        }
        if (bottleEntity != null)
        {
            Invoke(new MethodInvoker(delegate
           {
             if (lastUId != bottleEntity.UId)
             {
               lastUId = bottleEntity.UId;
               txtUid.Text = bottleEntity.UIdAsString;
               txtOwner.Text = bottleEntity.Owner;
               txtSiteOwner.Text = bottleEntity.OwnerSite;
               txtBottleType.Text = bottleEntity.Type.ToString();
               txtWeight.Text = string.Format("{0:00.000 Kg}", bottleEntity.Tare);
               txtTare.Text = string.Format("{0:00.000 Kg}", bottleEntity.Tare);
               txtManufacturer.Text = bottleEntity.Manufacturer;
               txtManufacturingDate.Text = bottleEntity.ManufacturingDate.ToString();
               txtMinPressure.Text = bottleEntity.MinPressure.ToString();
               txtMaxPressure.Text = bottleEntity.MaxPressure.ToString();
               txtLastFiller.Text = bottleEntity.LastFiller;
               txtLastFillerSite.Text = bottleEntity.LastFillerSite;

               txtPreviousFillingDate.Text = bottleEntity.PreviousFillingDate.ToString();
               txtPreviousFilling.Text = bottleEntity.PreviousFillingDate.ToString();

               txtPreviousRejectingDate.Text = bottleEntity.PreviousRejectingDate.ToString();
               txtNextRejectingDate.Text = bottleEntity.NextRejectingDate.ToString();

               txtPreviousPaintingDate.Text = bottleEntity.PreviousPaintingDate.ToString();
               txtNextPaintingDate.Text = bottleEntity.NextPaintingDate.ToString();

               txtPreviousMaintenanceDate.Text = bottleEntity.PreviousMaintenanceDate.ToString();
               txtNextMaintenanceDate.Text = bottleEntity.NextMaintenanceDate.ToString();

               txtPreviousReplacementDate.Text = bottleEntity.PreviousReplacementDate.ToString();
               txtNextReplacementDate.Text = bottleEntity.NextReplacementDate.ToString();

               txtControlResult.Text = bottleEntity.ControlResult;
             }
           }));
          }
        }
      catch
      {
      }
    }

    #endregion
 
  }
}