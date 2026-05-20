using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using MyGeneration.dOOdads;

namespace Hakim.GestionBouteille.Controls
{
  public partial class Adresse : UserControl
  {
   #region Fields
   
   Data.Addresses addresses = new Data.Addresses();   
    
   #endregion

   #region Constructor

   public Adresse()
   {
    InitializeComponent();
    if (!InDesignMode)
    {
     #region Binding controls

     txtAdresse.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.Address ));
     txtVille.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.City ));
     txtTelephone.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.Tel));
     txtFax.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.Fax));
     txtEmail.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.Email));
     txtWeb.DataBindings.Add(new Binding("Text", addresses, Addresses.ColumnNames.Web));
     comboPays.DataBindings.Add(new Binding("SelectedValue", addresses, Addresses.ColumnNames.Country ));

     #endregion

     #region Binding countries

     Data.Countries  countries = new Data.Countries ();
     if (countries.LoadAll())
     {
       comboPays.DisplayMember = Data.Countries.ColumnNames.Name; 
      comboPays.ValueMember = Data.Countries .ColumnNames.Id;
      comboPays.DataSource = countries.DefaultView;
     }

     #endregion

    }
   }

   #endregion

   #region Internal methods

   internal void LoadAdresse(Guid id)
   {
    if (id.Equals(Guid.Empty) || !addresses.LoadByPrimaryKey(id))
    {
      addresses.AddNew();
    }
   }

   internal void SaveAdresse()
   {
    addresses.Save();
   }

   internal void CheckInput()
   {
    if ( adresse == "" ||Ville == "" || Pays == 0 || Tel== ""|| Fax == "") { };
   }
  
   #endregion

   #region Internal properties

   internal Guid Id
   {
    get
    {
      return addresses.Id;
    }
   }

   internal string adresse   
   {
    get 
    {
     if (string.IsNullOrEmpty(txtAdresse.Text) || txtAdresse.Text.Trim() == "")
     {
      txtAdresse.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterAdresse);
     }
     return txtAdresse.Text;
    }
   }

   internal string Ville
   {
    get
    {
     if (string.IsNullOrEmpty(txtVille.Text) || txtVille.Text.Trim() == "")
     {
      txtVille.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterVille);
     }
        return txtVille.Text;  
    }
   }

   internal string Tel
   {
    get
    {
     if (string.IsNullOrEmpty(txtTelephone.Text) || txtTelephone.Text.Trim() == "")
     {
      txtTelephone.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterTel);
     }
    return txtTelephone.Text;
    }
   }

   internal string Fax
   {
    get
    {
     if (string.IsNullOrEmpty(txtFax.Text) || txtFax.Text.Trim() == "")
     {
      txtFax.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterFax);
     }
    return txtFax.Text;
    }
   }

   internal int Pays
   {
    get
    {
     if (comboPays.SelectedIndex < 0)
     {
      comboPays.Focus();
      throw new ArgumentException(Properties.Resources.Message_SelectCountry);
     }
    return (int)comboPays.SelectedValue;
    }
   }

   #endregion

   #region Private properties

   bool InDesignMode 
   {
    get
    {
     return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }
   }

   #endregion

  }
}
