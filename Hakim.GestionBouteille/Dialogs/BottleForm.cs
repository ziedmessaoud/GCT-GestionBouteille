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
using System.Diagnostics;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class BottleForm : Form
  {
    #region Fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    long lastUId = 0;
    readonly ushort registredCommand;
    const BottleEntityType defaultEntityType = BottleEntityType.Full;
   
    #endregion

    #region Constructor

    public BottleForm(ushort registredCommand)
    {
     InitializeComponent();
     ApplyLanguage();
     this.registredCommand = registredCommand;
     Controls.Add(connectionCtl);
     connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
     connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
     connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    #region Language

    private void ApplyLanguage()
    {
      lblFormTitle.Text        = Properties.Resources.Label_BottleData;
      grpTare.Text             = Properties.Resources.Label_Tare;
      lbTare.Text              = Properties.Resources.Label_Tare;
      grpBottle.Text           = Properties.Resources.Label_Bouteille;
      label4.Text              = Properties.Resources.FormCaption_BottleType;
      label7.Text              = Properties.Resources.Label_Weight;
      grpPressure.Text         = Properties.Resources.Label_Pression;
      Min.Text                 = Properties.Resources.Label_Min;
      label10.Text             = Properties.Resources.Label_Max;
      grpManufacturer.Text     = Properties.Resources.FormCaption_Manufacturer;
      label21.Text             = Properties.Resources.Label_Nom;
      label13.Text             = Properties.Resources.Terminal_Date;
      grpOwner.Text            = Properties.Resources.FormCaption_Owner;
      label8.Text              = Properties.Resources.Label_Nom;
      label5.Text              = Properties.Resources.FormCaption_Site;
      grpLastFiller.Text       = Properties.Resources.Label_DernierEmplisseur;
      label9.Text              = Properties.Resources.Label_Nom;
      label1.Text              = Properties.Resources.FormCaption_Site;
      label11.Text             = Properties.Resources.Terminal_Date;
      lbPrevious.Text          = Properties.Resources.Label_Previous;
      lbNext.Text              = Properties.Resources.Label_Next;
      lbControlResult.Text     = Properties.Resources.Label_ControlResult;
    }

    #endregion

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(true);
      connectionCtl.RegisterTerminalCommand(registredCommand);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        if (e.Data.Command == registredCommand)
        {
          ShowBottleData(e.Data.Content);
        }
      }
    }

    #endregion

    #region Form

    private void BottleForm_Load(object sender, EventArgs e)
    {
      const int grpOffset = 9;
      const int clientHeightOffset = 30;

      UpdateButtons(false);

      if (defaultEntityType == BottleEntityType.Full)
      {
          switch (registredCommand)
          {
            case (ushort)UserTerminalCommands.ScanModeInComming:
              Text = grpBox.Text = Properties.Resources.Operation_Incomming;
              grpBox.Visible = false;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height - clientHeightOffset - clientHeightOffset - grpOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeOutComming:
              Text = grpBox.Text = Properties.Resources.Operation_Outcomming;
              grpBox.Visible = false;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height - clientHeightOffset - clientHeightOffset - grpOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeFilling:
              Text = grpBox.Text = Properties.Resources.Operation_Filling;
              lbNext.Visible = txtNextDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeRejectingIn:
              Text = grpBox.Text = Properties.Resources.Operation_RejectingIn;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeRejectingOut:
              Text = grpBox.Text = Properties.Resources.Operation_RejectingOut;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePaintingIn:
              Text = grpBox.Text = Properties.Resources.Operation_PaintingIn;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePaintingOut:
              Text = grpBox.Text = Properties.Resources.Operation_PaintingOut;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
              Text = grpBox.Text = Properties.Resources.Operation_MaintenanceIn;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
              Text = grpBox.Text = Properties.Resources.Operation_MaintenanceOut;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeReplacementIn:
              Text = grpBox.Text = Properties.Resources.Operation_ReplacementIn;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeReplacementOut:
              Text = grpBox.Text = Properties.Resources.Operation_ReplacementOut;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtNextDate.Location.Y + txtNextDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePressureTest:
              Text = grpBox.Text = Properties.Resources.Operation_PressureTest;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              lbNext.Visible = txtNextDate.Visible = false;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Location = lbPrevious.Location;
              txtControlResult.Location = txtPreviousDate.Location;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;
          }
        }
        else if (defaultEntityType == BottleEntityType.Light)
        {
          switch (registredCommand)
          {
            case (ushort)UserTerminalCommands.ScanModeInComming:
              Text = grpBox.Text = Properties.Resources.Operation_Incomming;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Visible = false;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpOwner.Location.Y + grpOwner.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeOutComming:
              Text = grpBox.Text = Properties.Resources.Operation_Outcomming;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Visible = false;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpOwner.Location.Y + grpOwner.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeFilling:
              Text = grpBox.Text = Properties.Resources.Operation_Filling;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbNext.Visible = txtNextDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeRejectingIn:
              Text = grpBox.Text = Properties.Resources.Operation_RejectingIn;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeRejectingOut:
              Text = grpBox.Text = Properties.Resources.Operation_RejectingOut;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePaintingIn:
              Text = grpBox.Text = Properties.Resources.Operation_PaintingIn;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePaintingOut:
              Text = grpBox.Text = Properties.Resources.Operation_PaintingOut;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
              Text = grpBox.Text = Properties.Resources.Operation_MaintenanceIn;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
              Text = grpBox.Text = Properties.Resources.Operation_MaintenanceOut;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeReplacementIn:
              Text = grpBox.Text = Properties.Resources.Operation_ReplacementIn;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Visible = txtControlResult.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModeReplacementOut:
              Text = grpBox.Text = Properties.Resources.Operation_ReplacementOut;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbNext.Location = lbPrevious.Location;
              txtNextDate.Location = txtPreviousDate.Location;
              lbControlResult.Visible = txtControlResult.Visible = false;
              grpBox.Height = txtPreviousDate.Location.Y + txtPreviousDate.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;

            case (ushort)UserTerminalCommands.ScanModePressureTest:
              Text = grpBox.Text = Properties.Resources.Operation_PressureTest;
              grpPressure.Visible = false;
              grpManufacturer.Visible = false;
              grpOwner.Location = grpPressure.Location;
              grpLastFiller.Visible = false;
              grpBox.Location = grpManufacturer.Location;
              lbNext.Visible = txtNextDate.Visible = false;
              lbPrevious.Visible = txtPreviousDate.Visible = false;
              lbControlResult.Location = lbPrevious.Location;
              txtControlResult.Location = txtPreviousDate.Location;
              grpBox.Height = txtControlResult.Location.Y + txtControlResult.Size.Height + grpOffset;
              ClientSize = new System.Drawing.Size(ClientSize.Width, grpBox.Location.Y + grpBox.Size.Height + clientHeightOffset);
              break;
          }
        }        
     connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);
    }

    private void BottleForm_FormClosing(object sender, FormClosingEventArgs e)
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
        BottleEntity bottleEntity = Common.ToBottleEnity(data);
        if (bottleEntity != null)
        {
        if (bottleEntity.EntityType == BottleEntityType.Full)
        {
         
           Invoke(new MethodInvoker(delegate
          {
         if (lastUId != bottleEntity.UId)
         {  
           lastUId = bottleEntity.UId;
           Debug.Print(string.Format("{0} : {1} : {2}", bottleEntity.UId, bottleEntity.Tare, bottleEntity.Owner));
           txtUid.Text = bottleEntity.UIdAsString;
           txtWeight.Text = string.Format("{0:00.000 Kg }", bottleEntity.Tare);
           txtTare.Text = string.Format("{0:00.000 Kg} ", bottleEntity.Tare);
           
           txtOwner.Text = bottleEntity.Owner;
           txtSiteOwner.Text = bottleEntity.OwnerSite;
           txtBottleType.Text = bottleEntity.Type.ToString();
          
           txtManufacturer.Text = bottleEntity.Manufacturer;
           txtManufacturingDate.Text = bottleEntity.ManufacturingDate.ToString();
           txtMinPressure.Text = bottleEntity.MinPressure.ToString();
           txtMaxPressure.Text = bottleEntity.MaxPressure.ToString();
           txtLastFiller.Text = bottleEntity.LastFiller;
           txtLastFillerSite.Text = bottleEntity.LastFillerSite;
           txtPreviousFillingDate.Text = bottleEntity.PreviousFillingDate.ToString();
          
           switch (registredCommand)
           {
             case (ushort)UserTerminalCommands.ScanModeInComming:
             case (ushort)UserTerminalCommands.ScanModeOutComming:
               break;

             case (ushort)UserTerminalCommands.ScanModeFilling:
               txtPreviousDate.Text = bottleEntity.PreviousFillingDate.ToString();
               break;


             case (ushort)UserTerminalCommands.ScanModeRejectingIn:
             case (ushort)UserTerminalCommands.ScanModeRejectingOut:


             case (ushort)UserTerminalCommands.ScanModePaintingIn:
             case (ushort)UserTerminalCommands.ScanModePaintingOut:
               txtPreviousDate.Text = bottleEntity.PreviousRejectingDate.ToString();
               txtNextDate.Text = bottleEntity.NextRejectingDate.ToString();
               break;

             case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
             case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:
               txtPreviousDate.Text = bottleEntity.PreviousMaintenanceDate.ToString();
               txtNextDate.Text = bottleEntity.NextMaintenanceDate.ToString();
               break;

             case (ushort)UserTerminalCommands.ScanModeReplacementIn:
             case (ushort)UserTerminalCommands.ScanModeReplacementOut:
               txtPreviousDate.Text = bottleEntity.PreviousReplacementDate.ToString();
               txtNextDate.Text = bottleEntity.NextReplacementDate.ToString();
               break;

             case (ushort)UserTerminalCommands.ScanModePressureTest:
               txtControlResult.Text = bottleEntity.ControlResult;
               break;
           }
         }
       }));
        }
        else if (bottleEntity.EntityType == BottleEntityType.Light)
        {
        
          Invoke(new MethodInvoker(delegate
        {
          if (lastUId != bottleEntity.UId)
          {
            lastUId = bottleEntity.UId;
            Debug.Print(string.Format("{0} : {1} : {2}", bottleEntity.UId, bottleEntity.Tare, bottleEntity.Owner));
            txtUid.Text = bottleEntity.UIdAsString;
            txtWeight.Text = string.Format("{0:00.000 Kg }", bottleEntity.Tare);
            txtTare.Text = string.Format("{0:00.000 Kg} ", bottleEntity.Tare);
            txtOwner.Text = bottleEntity.Owner;
            txtSiteOwner.Text = bottleEntity.OwnerSite;
            txtBottleType.Text = bottleEntity.Type.ToString();
            switch (registredCommand)
            {
              case (ushort)UserTerminalCommands.ScanModeInComming:
              case (ushort)UserTerminalCommands.ScanModeOutComming:
                break;

              case (ushort)UserTerminalCommands.ScanModeFilling:
                txtPreviousDate.Text = bottleEntity.PreviousFillingDate.ToString();
                break;


              case (ushort)UserTerminalCommands.ScanModeRejectingIn:
              case (ushort)UserTerminalCommands.ScanModeRejectingOut:


              case (ushort)UserTerminalCommands.ScanModePaintingIn:
              case (ushort)UserTerminalCommands.ScanModePaintingOut:   
                txtNextDate.Text = bottleEntity.NextRejectingDate.ToString(); 
                break;

              case (ushort)UserTerminalCommands.ScanModeMaintenanceIn:
              case (ushort)UserTerminalCommands.ScanModeMaintenanceOut:   
                txtNextDate.Text = bottleEntity.NextMaintenanceDate.ToString();
                break;

              case (ushort)UserTerminalCommands.ScanModeReplacementIn:
              case (ushort)UserTerminalCommands.ScanModeReplacementOut:   
                txtNextDate.Text = bottleEntity.NextReplacementDate.ToString();
                break;

              case (ushort)UserTerminalCommands.ScanModePressureTest:
                txtControlResult.Text = bottleEntity.ControlResult;
                break;
            }
          }
         }));
         }
        }
      }
      catch
      {
      }
    }

    #endregion
  
  }
}