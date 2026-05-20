using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Controls;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Options : Form
  {
    #region Fields

    Data.Options options = new Data.Options();
    BasicData ctlBasicData = new BasicData();

    #endregion

    #region Constructor

    public Options()
    {
      InitializeComponent();
      ApplyLanguage();
      DialogStyler.Apply(this);

      Controls.Add(ctlBasicData);
      ctlBasicData.Location = new System.Drawing.Point(10, 10);
      ctlBasicData.Mask = BasicData.GetTextMask(16);
      ctlBasicData.GroupBoxAsText = Properties.Resources.FormCaption_Filler;
      //ctlBasicData.NomAsText = Properties.Resources.FormCaption_FillerName;
      ctlBasicData.NomAsText = Properties.Resources.FormCaption_FillerDesignation; 
      ctlBasicData.CodeAsText = Properties.Resources.FormCaption_FillerCode;
      ctlBasicData.SizeTxtCode= new System.Drawing.Size(197,21);
      ctlBasicData.LocationTxtCode = new System.Drawing.Point(135, 24);
      ctlBasicData.SizeTxtNom = new System.Drawing.Size(197, 21);
      ctlBasicData.LocationTxtNom = new System.Drawing.Point(135, 56);   
      ctlBasicData.TabIndex = 1;
      if (!options.LoadAll())  
      {
        Text = Properties.Resources.FormCaption_AjouterOption;
        options.AddNew();
      }
      else
      {
        Text = Properties.Resources.FormCaption_ModifierOption;
      }
        ctlBasicData.BindData(
        options,
        Data.Options.ColumnNames.FillerName,
        Data.Options.ColumnNames.FillerCode);
        cbSite.DataBindings.Add(new Binding("SelectedValue", options, Data.Options.ColumnNames.DefaultSite));
        cbManufacturer.DataBindings.Add(new Binding("SelectedValue", options, Data.Options.ColumnNames.DefaultManufacturer));
        cbUpdateWeight.DataBindings.Add(new Binding("Checked", options, Data.Options.ColumnNames.UpdateWeight));
        if (options.RejectingPeriod > 0)
        {
          numericUpDownRejectingPeriod.DataBindings.Add(new Binding("Text", options, Data.Options.ColumnNames.RejectingPeriod));
        }
        if (options.PaintingPeriod > 0)
        {
          numericUpDownPaintingPeriod.DataBindings.Add(new Binding("Text", options, Data.Options.ColumnNames.PaintingPeriod));
        }
        if (options.MaintenancePeriod > 0)
        {
          numericUpDownMaintenancePeriod.DataBindings.Add(new Binding("Text", options, Data.Options.ColumnNames.RejectingPeriod));
        }
        if (options.ReplacementPeriod > 0)
        {
          numericUpDownReplacementPeriod.DataBindings.Add(new Binding("Text", options, Data.Options.ColumnNames.ReplacementPeriod));
        }
        BindManufacturers();
        BindSites();
      }
   

    #endregion

    #region Language

    private void ApplyLanguage()
    {
      lblFormTitle.Text           = Properties.Resources.Label_Options;
      this.Text                   = Properties.Resources.Label_Options;
      cmdSave.Text                = Properties.Resources.Btn_Save;
      cmdClose.Text               = Properties.Resources.Btn_Close;
      grpDescription.Text         = Properties.Resources.Label_Configuration;
      label10.Text                = Properties.Resources.Label_Years;
      label9.Text                 = Properties.Resources.Label_Years;
      label8.Text                 = Properties.Resources.Label_Years;
      label7.Text                 = Properties.Resources.Label_Years;
      label6.Text                 = Properties.Resources.Label_ReplacementCadence;
      label5.Text                 = Properties.Resources.Label_MaintenanceCadence;
      label4.Text                 = Properties.Resources.Label_PaintingCadence;
      label3.Text                 = Properties.Resources.Label_RejectingCadence;
      cbUpdateWeight.Text         = Properties.Resources.Label_UpdateWeight;
      label2.Text                 = Properties.Resources.Label_DefaultSite;
      label1.Text                 = Properties.Resources.Label_DefaultManufacturer;
    }

    #endregion

    #region Properties

    string manufacturer
    {
      get
      {
        string s = GetSelectedValue(cbManufacturer).Trim();
        if (s == "")
        {
          cbManufacturer.Focus();
          throw new ArgumentException(Properties.Resources.Message_SelectFabricant);
        }
        return s;
      }
    }

    string site
    {
      get
      {
        string s = GetSelectedValue(cbSite).Trim();
        if (s == "")
        {
          cbSite.Focus();
          throw new ArgumentException(Properties.Resources.Message_SelectSite);
        }
        return s;
      }
    }

    int rejectingPeriod
    {
      get
      {
        int value;
        if (!int.TryParse(numericUpDownRejectingPeriod.Text, out value) || value <= 0)
        {
          numericUpDownRejectingPeriod.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterRejectingPeriod);
        }
        return value;
      }
    }

    int paintingPeriod
    {
      get
      {
        int value;
        if (!int.TryParse(numericUpDownPaintingPeriod.Text, out value) || value <= 0)
        {
          numericUpDownPaintingPeriod.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterPaintingPeriod);
        }
        return value;
      }
    }

    int maintenancePeriod
    {
      get
      {
        int value;
        if (!int.TryParse(numericUpDownMaintenancePeriod.Text, out value) || value <= 0)
        {
          numericUpDownMaintenancePeriod.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterMaintenancePeriod);
        }
        return value;
      }
    }

    int replacementPeriod
    {
      get
      {
        int value;
        if (!int.TryParse(numericUpDownReplacementPeriod.Text, out value) || value <= 0)
        {
          numericUpDownReplacementPeriod.Focus();
          throw new ArgumentException(Properties.Resources.Message_EnterReplacementPeriod);
        }
        return value;
      }
    }

    #endregion

    #region Private methods

    private void BindSites()
    {
      try
      {
        cbSite.ValueMember = "Key";
        cbSite.DisplayMember = "Value";
        cbSite.DataSource = App.SiteList(true);
      }
      catch
      {
      }
    }

    private void BindManufacturers()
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

    private string GetSelectedValue(ComboBox comboBox)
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

    #endregion

    #region Form

    private void Options_Load(object sender, EventArgs e)
    {
      AuditService.Log("VIEW", "Options", "Opened Options");
    }

    #endregion

    #region Event handling

    private void cmdSave_Click(object sender, EventArgs e)
    {
      try
      {
        ctlBasicData.CheckInput();
      }
      catch (ArgumentException ex)
      {
        MessageBox.Show(ex.Message);
        return;
      }
      try
      {
        options.DefaultManufacturer = manufacturer;
        options.DefaultSite = site;
        options.RejectingPeriod = rejectingPeriod;
        options.PaintingPeriod = paintingPeriod;
        options.MaintenancePeriod = maintenancePeriod;
        options.ReplacementPeriod = replacementPeriod;
        options.Save();
        AuditService.Log("UPDATE", "Options", "Updated application options");
        DialogResult = DialogResult.OK;
        App.LoadOptions();
      }
      catch (Exception ex)
      {
        System.Data.SqlClient.SqlException sqlEx = ex as System.Data.SqlClient.SqlException;
        if (sqlEx != null)
        {
          switch (sqlEx.Number)
          {
            case (int)App.SqlClientExceptionNumbers.UniqueIndex:
              MessageBox.Show(string.Format(Properties.Resources.Exception_Option_CodeExiste, options.s_FillerCode));
              return;
          }
        }
        MessageBox.Show(Properties.Resources.Exception_SaveError);
      }
    }

    #endregion
  } 
 }
