using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Controls
{
  public partial class RechercheBouteille : UserControl
  {
   #region Nested types

    internal class SearchBouteilleEventsArgs : EventArgs
    {
        
      internal readonly int Type = 0;
        
      internal readonly String  Manufacturer = String.Empty;
      internal bool Result = false;
      internal SearchBouteilleEventsArgs(int type, String  manufacturer)
      {
        Type = type;
        Manufacturer = manufacturer;
      }
    }

   #endregion

   #region Fields

   internal delegate void SearchBouteilleEventHandler(object sender, SearchBouteilleEventsArgs e);
   [Category("Action"), Browsable(true)]
   internal SearchBouteilleEventHandler ExecuteSearchBouteille;

   #endregion

   #region Constructor

   public RechercheBouteille()
   {
    InitializeComponent();
    if (!InDesignMode)
    {
      BindTypes();
      BindManufacturers();
    }
   }

   #endregion

   #region Public text setters

   public string GrpSearchAsText        { set { grpSearch.Text    = value; } }
   public string BtnSearchAsText        { set { btnRecherche.Text  = value; } }
   public string BtnShowAllAsText       { set { cmdShowAll.Text    = value; } }
   public string LblManufacturerAsText  { set { label3.Text        = value; } }
   public string LblTypeAsText          { set { label1.Text        = value; } }

   #endregion

   #region Events handling

   private void btnRecherche_Click(object sender, EventArgs e)
   {
    CheckInput();
    SearchBouteilleEventsArgs se = new SearchBouteilleEventsArgs(GetSelectedValueAsByte(comboTypes), SelectedFabricant);
    OnExecuteSearchBouteille(se);
    if (!se.Result)
    {
     throw new ArgumentException(Properties.Resources.Message_NoSearchresult);
    }
   }

   private void cmdShowAll_Click(object sender, EventArgs e)
   {
    Clear();
    OnExecuteSearchBouteille(new SearchBouteilleEventsArgs(GetSelectedValueAsInt(comboTypes), SelectedFabricant));
   }

   #endregion  

   #region Private properties

    private int GetSelectedValueAsInt(ComboBox comboBox)
    {
      try
      {
        return (int)comboBox.SelectedValue;
      }
      catch
      {
        return 0;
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
 
    String  SelectedFabricant
    {
      get
      {
        if (comboFabricants.SelectedValue != null)
        {
          return (String )comboFabricants.SelectedValue;
        }
        else
        {
          return String.Empty;
        }
      }
    }

 
   bool InDesignMode
   {
    get
    {
     return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }
   }

    private void BindTypes()
   {
     try
     {
       comboTypes.ValueMember = "Key";
       comboTypes.DisplayMember = "Value";
       comboTypes.DataSource = App.TypeList (true);
     }
     catch
     {
     }
   }

   private void BindManufacturers()
   {
     try
     {
       comboFabricants.ValueMember = "Key";
       comboFabricants.DisplayMember = "Value";
       comboFabricants.DataSource = App.ManufacturerList(true);
     }
     catch
     {
     }
   }
   
   #endregion

   #region Private methods

    internal void CheckInput()
    {
      int s = GetSelectedValueAsByte(comboTypes);  
      if (s != 0) 
      {
        return;     
      }
      if (!SelectedFabricant.Equals(String.Empty))
      {
        return;
      }
      comboTypes.Focus();
      throw new ArgumentException(Properties.Resources.Message_CritereDeRecherche);
    }
   
    #endregion
  
   #region internal methods

   internal void Clear()
   {
    comboTypes.SelectedIndex = -1;
    comboFabricants.SelectedIndex = -1;
   }

   #endregion

   #region protected methods

   void OnExecuteSearchBouteille(SearchBouteilleEventsArgs e)
   {
    if (ExecuteSearchBouteille != null)
    {
     ExecuteSearchBouteille(this, e);
    }
   }

   #endregion

  }
}
