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

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class BottleCaracteristics : Form
  {
    #region Fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    long lastUId = 0;

    #endregion

    #region Constructor

    public BottleCaracteristics()
    {
     InitializeComponent();
     ApplyLanguage();
     Controls.Add(connectionCtl);
     connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
     connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
     connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    private void ApplyLanguage()
    {
      this.Text      = Properties.Resources.Label_BottleCaracteristics;
      lbTare.Text    = Properties.Resources.Label_Tare;
      label4.Text    = Properties.Resources.Label_BottleType;
      label8.Text    = Properties.Resources.Label_Owner;
      label5.Text    = Properties.Resources.FormCaption_Site;
      label21.Text   = Properties.Resources.Search_ColManufacturer;
    }

    #region ConnectionCtl


    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
     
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

    #region Form

    private void CaracteristicsBottle_Load(object sender, EventArgs e)
    {
     connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);
    }

    private void CaracteristicsBottle_FormClosing(object sender, FormClosingEventArgs e)
    {
      connectionCtl.CloseConnection();
    }

    #endregion

    #region Private methods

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
         txtOwner.Text = bottleEntity.Owner;
         txtSiteOwner.Text = bottleEntity.OwnerSite;
         txtBottleType.Text = bottleEntity.Type.ToString();
         txtTare.Text = string.Format("{0:00.000 Kg}", bottleEntity.Tare );
         txtManufacturer.Text = bottleEntity.Manufacturer;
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