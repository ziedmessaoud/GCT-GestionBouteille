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
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using System.Threading;
using System.Globalization;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class ProgramChip : Form
  {
    #region Fields

    enum SaveResultMessageType
    {
      None = 0,
      SaveStarted = 1,
      Saved = 2,
      SaveError = 3,
    }

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    long lastUId = 0;
    bool callSave;

    ToolStripLabel saveStatus;
   
    #endregion

    #region Constructor

    public ProgramChip()
    {
     InitializeComponent();
     ApplyLanguage();
     DialogStyler.Apply(this);
     Controls.Add(connectionCtl);
     connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
     connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
     connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
     saveStatus = connectionCtl.AddToolStripLabel();
     if (saveStatus != null)
     {
       saveStatus.TextAlign = ContentAlignment.MiddleRight;
     }
    }

    #endregion

    #region Language

    private void ApplyLanguage()
    {
      lblFormTitle.Text    = Properties.Resources.Label_ProgramChip;
      this.Text            = Properties.Resources.Label_ProgramChip;
      grpBottle.Text       = Properties.Resources.Label_Bouteille;
      label7.Text          = Properties.Resources.Label_Tare;
      label4.Text          = Properties.Resources.FormCaption_BottleType;
      grpMaintenance.Text  = Properties.Resources.Label_Maintenance;
      label14.Text         = Properties.Resources.Label_Next;
      label12.Text         = Properties.Resources.Label_Previous;
      grpRejecting.Text    = Properties.Resources.Label_Rejecting;
      label15.Text         = Properties.Resources.Label_Next;
      label16.Text         = Properties.Resources.Label_Previous;
      grpPainting.Text     = Properties.Resources.Label_Painting;
      label17.Text         = Properties.Resources.Label_Next;
      label18.Text         = Properties.Resources.Label_Previous;
      grpReplacement.Text  = Properties.Resources.Label_Replacement;
      label19.Text         = Properties.Resources.Label_Next;
      label20.Text         = Properties.Resources.Label_Previous;
      grpLastFiller.Text   = Properties.Resources.Label_DernierEmplisseur;
      label6.Text          = Properties.Resources.Label_ControlResult;
      label11.Text         = Properties.Resources.Terminal_Date;
      label1.Text          = Properties.Resources.FormCaption_Site;
      label9.Text          = Properties.Resources.Label_Nom;
      grpPressure.Text     = Properties.Resources.Label_Pression;
      label10.Text         = Properties.Resources.Label_Max;
      Min.Text             = Properties.Resources.Label_Min;
      grpManufacturer.Text = Properties.Resources.FormCaption_Manufacturer;
      label13.Text         = Properties.Resources.Terminal_Date;
      label21.Text         = Properties.Resources.Label_Nom;
      grpOwner.Text        = Properties.Resources.FormCaption_Owner;
      label5.Text          = Properties.Resources.FormCaption_Site;
      label8.Text          = Properties.Resources.Label_Nom;
      cmdSave.Text         = Properties.Resources.Btn_Save;
      cmdClose.Text        = Properties.Resources.Btn_Close;
      label2.Text          = Properties.Resources.Label_CurrentWeight;
    }

    #endregion

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(true);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      try
      {
        if (e.Data != null)
        {
          switch (e.Data.Command)
          {
            case (ushort)UserTerminalCommands.ReadChipData:
              if (callSave)
              {
                callSave = false;
                SaveBottle();
              }
              HandleChipData(e.Data.Content);
              break;
            case (ushort)UserTerminalCommands.SaveChipData:
              HandleSaveResult(e.Data.Content);
              break;
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message);
      }

    }


    #endregion

    #region Form

    private void ProgramChip_Load(object sender, EventArgs e)
    {
     UpdateButtons(false);
     BindBottleType();
     BindManufacturer();
     BindSites();
     BindDefaultValues();
     ClearSaveStatus();
     connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);
    }

    private void ProgramChip_FormClosing(object sender, FormClosingEventArgs e)
    {   
     connectionCtl.CloseConnection();  
    }

    private void cmdSave_Click(object sender, EventArgs e)
    {
      callSave = true;
    }

    #endregion

    #region private methods

    private void SaveBottle()
    {
      try
      {
        Invoke(new MethodInvoker(delegate
       {
         BottleEntity bottleEntity = new BottleEntity(lastUId);
         double doubleValue;
         DateTime d;
         Int16 n;
         bottleEntity.Type = type;
         bottleEntity.Tare = Tare;
         bottleEntity.Manufacturer = manufacturer;
         bottleEntity.ManufacturingDate = ManufacturingDate;
         bottleEntity.Owner = owner;
         bottleEntity.OwnerSite = ownerSite;
         bottleEntity.MinPressure = MinPressure;
         bottleEntity.MaxPressure = MaxPressure;
         bottleEntity.PreviousRejectingDate = PreviousRejectingDate;
         bottleEntity.NextRejectingDate = NextRejectingDate;
         bottleEntity.PreviousPaintingDate = PreviousPaintingDate;
         bottleEntity.NextPaintingDate = NextPaintingDate;
         bottleEntity.PreviousMaintenanceDate = PreviousMaintenanceDate;
         bottleEntity.NextMaintenanceDate = NextMaintenanceDate;
         bottleEntity.PreviousReplacementDate = PreviousReplacementDate;
         bottleEntity.NextReplacementDate = NextReplacementDate;
         bottleEntity.LastFiller = txtLastFiller.Text;
         bottleEntity.LastFillerSite = txtLastFillerSite.Text;

         bottleEntity.Owner = txtOwner.Text;
         bottleEntity.OwnerSite = GetSelectedValueAsString(cbOwnerSite);

         bottleEntity.Type = GetSelectedValueAsByte(cbBottleType);
         if (Double.TryParse(txtTare.Text, out doubleValue))
         {
           bottleEntity.Tare = doubleValue;
         }
         bottleEntity.Manufacturer = GetSelectedValueAsString(cbManufacturer);
         if (TryParseDate(txtManufacturingDate.Text, out d))
         {
           bottleEntity.ManufacturingDate = d;
         }
         if (Int16.TryParse(txtMinPressure.Text, out n))
         {
           bottleEntity.MinPressure = n;
         }
         if (Int16.TryParse(txtMaxPressure.Text, out n))
         {
           bottleEntity.MaxPressure = n;
         }
         bottleEntity.LastFiller = txtLastFiller.Text;
         bottleEntity.LastFillerSite = txtLastFillerSite.Text;
         if (TryParseDate(txtPreviousFillingDate.Text, out d))
         {
           bottleEntity.PreviousFillingDate = d;
         }
         if (TryParseDate(txtPreviousRejectingDate.Text, out d))
         {
           bottleEntity.PreviousRejectingDate = d;
         }
         if (TryParseDate(txtNextRejectingDate.Text, out d))
         {
           bottleEntity.NextRejectingDate = d;
         }
         if (TryParseDate(txtPreviousPaintingDate.Text, out d))
         {
           bottleEntity.PreviousPaintingDate = d;
         }
         if (TryParseDate(txtNextPaintingDate.Text, out d))
         {
           bottleEntity.NextPaintingDate = d;
         }
         if (TryParseDate(txtPreviousMaintenanceDate.Text, out d))
         {
           bottleEntity.PreviousMaintenanceDate = d;
         }
         if (TryParseDate(txtNextMaintenanceDate.Text, out d))
         {
           bottleEntity.NextMaintenanceDate = d;
         }
         if (TryParseDate(txtPreviousReplacementDate.Text, out d))
         {
           bottleEntity.PreviousReplacementDate = d;
         }
         if (TryParseDate(txtNextReplacementDate.Text, out d))
         {
           bottleEntity.NextReplacementDate = d;
         }
         byte[] bytesToSend = Common.GetBytes(bottleEntity);
         if (bytesToSend != null)
         {
           connectionCtl.Send((ushort)UserTerminalCommands.SaveChipData, bytesToSend);
           UpdateSaveStatus(Properties.Resources.Message_ProgrammingStarted, SaveResultMessageType.SaveStarted);
         }
       }));
       
      }
      catch (ArgumentException ex)
      {
        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "Validation",
          System.Windows.Forms.MessageBoxButtons.OK,
          System.Windows.Forms.MessageBoxIcon.Warning);
      }
      catch { }
    }

    private string GetSelectedValueAsString(ComboBox comboBox)
    {
      try
      {
        return (string) comboBox.SelectedValue ?? "";
      }
      catch {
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

    void UpdateButtons(bool enabled)
    {
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          cmdSave.Enabled = enabled;
          //cmdClose.Enabled = enabled;   
        }));
      }
      catch
      {
           
      }
    }

    private void UpdateSaveStatus(string message, SaveResultMessageType messageType)
    {
      try
      {
        if (saveStatus != null)
        {
          Invoke(new MethodInvoker(delegate
        {
          saveStatus.Text = message;
          switch (messageType)
          {
            case SaveResultMessageType.Saved:
              saveStatus.ForeColor = Color.Green;
              saveStatus.Font = new Font(saveStatus.Font, FontStyle.Bold);
              break;

            case SaveResultMessageType.SaveError:
              saveStatus.ForeColor = Color.Red;
              saveStatus.Font = new Font(saveStatus.Font, FontStyle.Bold);
              break;

            default:
              saveStatus.ForeColor = Color.Black;
              saveStatus.Font = new Font(saveStatus.Font, FontStyle.Regular);
              break;
          }
        }));
        }
      }
      catch
      {
      }
    }

    private void ClearSaveStatus()
    {
      UpdateSaveStatus("", SaveResultMessageType.None);
    }

    void HandleChipData(string data)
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
         ClearSaveStatus();
         lastUId = bottleEntity.UId;
         bottleEntity.CheckDefaultValues(App.CurrentOptions);
         txtUid.Text = bottleEntity.UIdAsString;

         if (bottleEntity.Type > 0)
         {
           SetSelectedValue(cbBottleType, bottleEntity.Type);
         }
         SetDouble(txtTare, bottleEntity.Tare );

         if (!string.IsNullOrEmpty(bottleEntity.Manufacturer) && 
           !string.IsNullOrEmpty(bottleEntity.Manufacturer.Trim()))
         {
           SetSelectedValue(cbManufacturer, bottleEntity.Manufacturer);
         }
         if (bottleEntity.ManufacturingDate != DateTime.MinValue)
         {
           SetDate(txtManufacturingDate, bottleEntity.ManufacturingDate);
         }

         txtOwner.Text = bottleEntity.Owner;
         if (!string.IsNullOrEmpty(bottleEntity.OwnerSite) &&
           !string.IsNullOrEmpty(bottleEntity.OwnerSite.Trim()))
         {
           SetSelectedValue(cbOwnerSite, bottleEntity.OwnerSite);
         }

         SetDouble(txtMinPressure, bottleEntity.MinPressure);
         SetDouble(txtMaxPressure, bottleEntity.MaxPressure);

         SetDate(txtPreviousRejectingDate, bottleEntity.PreviousRejectingDate);
         SetDate(txtNextRejectingDate, bottleEntity.NextRejectingDate);

         SetDate(txtPreviousPaintingDate, bottleEntity.PreviousPaintingDate);
         SetDate(txtNextPaintingDate, bottleEntity.NextPaintingDate);

         SetDate(txtPreviousMaintenanceDate, bottleEntity.PreviousMaintenanceDate);
         SetDate(txtNextMaintenanceDate, bottleEntity.NextMaintenanceDate);

         SetDate(txtPreviousReplacementDate, bottleEntity.PreviousReplacementDate);
         SetDate(txtNextReplacementDate, bottleEntity.NextReplacementDate);

         txtLastFiller.Text = bottleEntity.LastFiller;
         txtLastFillerSite.Text = bottleEntity.LastFillerSite;
         if (bottleEntity.PreviousFillingDate != DateTime.MinValue)
         {
          SetDate(txtPreviousFillingDate, bottleEntity.PreviousFillingDate);
         }
         else
         {
          txtPreviousFillingDate.Text = "";
         }
         txtControlResult.Text = bottleEntity.ControlResultConverted;
         }

         txtCurrentWeight.Text = bottleEntity.CurrentWeight.ToString();
         
         if (App.CurrentOptions.UpdateWeight && bottleEntity.CurrentWeight > 0)
         {
           SetDouble(txtTare, bottleEntity.CurrentWeight);
         }
       }));
          }
        }
      catch
      {
      }
    }

    private void HandleSaveResult(string data)
    {
      byte[] bytes = Encoding.Default.GetBytes(data);
      if (bytes.Length >= 6 && bytes[0] == 6)
      {
        switch (bytes[3])
        {
          case 0:
            UpdateSaveStatus(Properties.Resources.Exception_EnregistrementEffectue, SaveResultMessageType.Saved);

             Invoke(new MethodInvoker(delegate
             {
              Data.Bottles bottles = new Data.Bottles();
              bottles.AddNew();
              try
              {
                bottles.Uid = lastUId;
                bottles.Type = type;
                bottles.Weight = Tare;
                bottles.Manufacturer = manufacturer;
                bottles.ManufacturingDate = ManufacturingDate;
                bottles.Owner = owner;
                bottles.OwnerSite = ownerSite;
                bottles.MinPressure = MinPressure;
                bottles.MaxPressure = MaxPressure;
                if (ManufacturingDate > DateTime.MinValue)
                {
                  bottles.ManufacturingDate = ManufacturingDate;
                }
                if (PreviousRejectingDate > DateTime.MinValue)
                {
                  bottles.PreviousRejectingDate = PreviousRejectingDate;
                }
                if (NextRejectingDate > DateTime.MinValue)
                {
                  bottles.NextRejectingDate = NextRejectingDate;
                }
                if (PreviousPaintingDate > DateTime.MinValue)
                {
                  bottles.PreviousPaintingDate = PreviousPaintingDate;
                }
                if (NextPaintingDate > DateTime.MinValue)
                {
                  bottles.NextPaintingDate = NextPaintingDate;
                }
                if (PreviousMaintenanceDate > DateTime.MinValue)
                {
                  bottles.PreviousMaintenanceDate = PreviousMaintenanceDate;
                }
                if (NextMaintenanceDate > DateTime.MinValue)
                {
                  bottles.NextMaintenanceDate = NextMaintenanceDate;
                }
                if (PreviousReplacementDate > DateTime.MinValue)
                {
                  bottles.PreviousReplacementDate = PreviousReplacementDate;
                }
                if (NextReplacementDate > DateTime.MinValue)
                {
                  bottles.NextReplacementDate = NextReplacementDate;
                }
                bottles.LastFiller = txtLastFiller.Text;
                bottles.LastFillerSite = txtLastFillerSite.Text;
            
                bottles.Save();
              }
               
             catch (Exception ex)
             {
              System.Data.SqlClient.SqlException sqlEx = ex as System.Data.SqlClient.SqlException;
         if (sqlEx != null)
          {
          switch (sqlEx.Number)
          {
          case (int)App.SqlClientExceptionNumbers.UniqueIndex:
          MessageBox.Show(string.Format(Properties.Resources.Exception_Bottle_UidTagExiste, bottles.s_Uid));
          return;
         }
        }
        MessageBox.Show(Properties.Resources.Exception_SaveError);
        }                
       }));          
           break;

          default:
            UpdateSaveStatus(Properties.Resources.Exception_EnregistrementNonEffectue, SaveResultMessageType.SaveError);
            break;
        }
      }
    }

   
    private void SetDate(MaskedTextBox txtInput, DateTime value)
    {
      try
      {
        if (value > DateTime.MinValue)
          txtInput.Text = value.ToString("dd/MM/yyyy");
        else
          txtInput.Text = "";
      }
      catch
      {
      }
    }

    private static bool TryParseDate(string text, out DateTime value)
    {
      return DateTime.TryParseExact(text, "dd/MM/yyyy",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }

    private void SetDouble(MaskedTextBox txtInput, double value)
    {
      try
      {
        txtInput.Text = value.ToString();
      }
      catch
      {
      }
    }

    private void SetSelectedValue(ComboBox comboBox, object value)
    {
      try
      {
        comboBox.SelectedValue = value;
      }
      catch { 
      }
    }

    private void BindBottleType()
    {
      try
      {
       cbBottleType.ValueMember = "Key";
       cbBottleType.DisplayMember = "Value";
       cbBottleType.DataSource = App.TypeList(true);
      }
      catch
      {
      }
    }

    private void BindSites()
    {
      try
      {
       cbOwnerSite.ValueMember = "Key";
       cbOwnerSite.DisplayMember = "Value";
       cbOwnerSite.DataSource = App.SiteList(true);
      }
      catch
      {
      }
    }

    private void BindManufacturer()
    {
      try
      {
       cbManufacturer.ValueMember = "Key";
       cbManufacturer.DisplayMember = "Value";
       cbManufacturer.DataSource = App.ManufacturerList(true);
      }
      catch
      {
      }
    }

    private void BindDefaultValues()
    {
      try
      {
        txtOwner.Text = App.CurrentOptions.FillerCode;
        SetSelectedValue(cbOwnerSite, App.CurrentOptions.DefaultSite);
        SetSelectedValue(cbManufacturer, App.CurrentOptions.DefaultManufacturer);
      }
      catch { }
    }

    #endregion

    #region Properties

    byte type
    {
      get
      {
        byte s = GetSelectedValueAsByte(cbBottleType);  
        if (s == 0)
        {
          cbBottleType.Focus();
          throw new ArgumentException(Properties.Resources.Message_SelectType );
        }
        return s;
      }
    }

    string manufacturer
    {
      get
      {
        string s = GetSelectedValueAsString(cbManufacturer).Trim();
        if (s == "")
        {
          cbManufacturer.Focus();
          throw new ArgumentException(Properties.Resources.Message_SelectFabricant);
        }
        return s;
      }
    }

    string ownerSite
    {
      get
      {
        string s = GetSelectedValueAsString(cbOwnerSite).Trim();
        if (s == "")
        {
          cbOwnerSite.Focus();  
         throw new ArgumentException(Properties.Resources.Message_SelectSite);
        }
        return s;
      }
    }

    double Tare
    {
      get
      {
        double value;
        if (!double.TryParse(txtTare.Text, out value) || value <= 0)
        {
          txtTare.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterTare);
        }

        return value;
      }

    }

    double MinPressure
    {
      get
      {
        double value;
        if (!double.TryParse(txtMinPressure.Text  , out value) || value <= 0)
        {
          txtMinPressure.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterMinPressure); 
        }
 
        return value;
      }

    }

   double MaxPressure
    {

      get
      {
        double value;
        if (!double.TryParse(txtMaxPressure.Text, out value) || value <= 0)
        {
          txtMaxPressure.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterMaxPressure); 
        }

        return value;
      }
    }

   string owner
    {
      get
      {
        if (string.IsNullOrEmpty(txtOwner.Text) || txtOwner.Text.Trim() == "")
        {
          txtOwner.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterEmplissuer);
        }
        return txtOwner.Text;
      }
    }
        
   DateTime ManufacturingDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtManufacturingDate.Text, out value) || value <= DateTime.MinValue)
        {
          txtManufacturingDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateFabrication);
        }
        return value;
      }
    }

    DateTime PreviousRejectingDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtPreviousRejectingDate.Text, out value) || value <= DateTime.MinValue)
        {
          txtPreviousRejectingDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateReprouveAnterieure );
        }
        return value;
      }
    }

    DateTime NextRejectingDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtNextRejectingDate.Text, out value) || value <= DateTime.MinValue)
        {
          txtNextRejectingDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateReprouve );
        }
        return value;
      }
    }

    DateTime PreviousPaintingDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtPreviousPaintingDate.Text, out value) || value <= DateTime.MinValue)
        {
         txtPreviousPaintingDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDatePeintureAnterieure );
        }
        return value;
      }
    }

    DateTime NextPaintingDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtNextPaintingDate.Text, out value) || value <= DateTime.MinValue)
        {
         txtNextPaintingDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDatePeinture);
        }
        return value;
      }
    }

    DateTime PreviousMaintenanceDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtPreviousMaintenanceDate.Text, out value) || value <= DateTime.MinValue)
        {
         txtPreviousMaintenanceDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateMaintenanceAnterieure );
        }
        return value;
      }
    }

    DateTime NextMaintenanceDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtNextMaintenanceDate.Text, out value) || value <= DateTime.MinValue)
        {
          txtNextMaintenanceDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateMaintenance );
        }
        return value;
      }
    }

    DateTime PreviousReplacementDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtPreviousReplacementDate.Text, out value) || value <= DateTime.MinValue)
        {
         txtPreviousReplacementDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateRemplacementRobinetAnterieure );
        }
        return value;
      }
    }

    DateTime NextReplacementDate
    {
      get
      {
        DateTime value;
        if (!TryParseDate(txtNextReplacementDate.Text, out value) || value <= DateTime.MinValue)
        {
          txtNextReplacementDate.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterDateRemplacementRobinet);
        }
        return value;
      }
    }
  
    #endregion

  }
}
