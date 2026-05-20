using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Bouteille : Form
  {
   #region Fields

   Data.Bottles bottles = new Data.Bottles();    
    
   #endregion

   #region Constructor

   public Bouteille(Guid Id)
   {
    InitializeComponent();
    ApplyLanguage();

    //txtUidTag.Mask = Bouteille.GetIntMask(8);
    //txtTare.Mask = (Bouteille.GetIntMask(3) + Bouteille.GetTextMask(1) + Bouteille.GetIntMask(3)); 
    //  //#########,## 
    txtTare.Mask="999.999";   
       
   #region Loading data

   if (Id == Guid.Empty)
   {
    bottles.AddNew();
    Text = Properties.Resources.FormCaption_AjouterBouteille;
   }
   else
   {
    if (bottles.LoadByPrimaryKey(Id))
    {
     Text = Properties.Resources.FormCaption_ModifierBouteille;
    }
    else
    {
     throw new DataException(Properties.Resources.Exception_BouteilleNonTrouve);    
    }
   }

   #endregion

   #region Bindings bouteille
    
   if (bottles.Uid > 0 )
   {
    txtUidTag.DataBindings.Add(new Binding("Text", bottles, Data.Bottles .ColumnNames.Uid)); 
   }
   comboTypes.DataBindings.Add(new Binding("SelectedValue", bottles, Data.Bottles .ColumnNames.Type));
   comboFabricants.DataBindings.Add(new Binding("SelectedValue", bottles, Data.Bottles .ColumnNames.Manufacturer ));
   comboSites.DataBindings.Add(new Binding("SelectedValue", bottles, Data.Bottles .ColumnNames.OwnerSite ));
   if (bottles.Weight  > 0)
   {
    txtTare.DataBindings.Add(new Binding("Text", bottles, Data.Bottles .ColumnNames.Weight .ToString()));
   }
   if (bottles.ManufacturingDate > DateTime.MinValue)
   {
    dateFabrication.DataBindings.Add(new Binding("Text", bottles, Data.Bottles .ColumnNames.ManufacturingDate ));
   }
   //if (bottles.RejectingDate > DateTime.MinValue)
   //{
   // dateReprouve.DataBindings.Add(new Binding("Text", bottles, Data.Bottles .ColumnNames.RejectingDate ));
   //}
  
   #endregion 

   #region Bindings type

   Data.BottlesTypes bottlesTypes = new Data.BottlesTypes();

   if (bottlesTypes.LoadAll())
   {
    comboTypes.DisplayMember = Data.BottlesTypes.ColumnNames.Name; 
    comboTypes.ValueMember = Data.BottlesTypes.ColumnNames.Id;
    comboTypes.DataSource = bottlesTypes.DefaultView;
    comboTypes.SelectedIndex = -1;  
    }

   #endregion

   #region Bindings fabricant

   Data.Manufacturers manufacturers = new Data.Manufacturers();
   if (manufacturers.LoadAll())
   {
    comboFabricants.DisplayMember = Data.Manufacturers.ColumnNames.Name; 
    comboFabricants.ValueMember = Data.Manufacturers.ColumnNames.Id;
    comboFabricants.DataSource = manufacturers.DefaultView;
    comboFabricants.SelectedIndex = -1;
    }

   #endregion

   #region Bindings site

   Data.Sites sites = new Data.Sites();
   if (sites.LoadAll())
   {
    comboSites.DisplayMember = Data.Sites.ColumnNames.Name;    
    comboSites.ValueMember = Data.Sites.ColumnNames.Id;
    comboSites.DataSource = sites.DefaultView;
    comboSites.SelectedIndex = -1;  
   }

   #endregion

   }

   #endregion

   #region Properties

   long UidTag
   {
    get
    {
     long value;
     if (!long.TryParse(txtUidTag.Text, out value) || value <= 0)
     {
      txtUidTag.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterUidTag);
     }
      return value;
     }
    }
   
   string  Type
   {
    get
    {
     if (string.IsNullOrEmpty(comboTypes.Text) || comboTypes.Text.Trim() == "")
     {
      comboTypes.Focus();
      throw new ArgumentException(Properties.Resources.Message_SelectType );
     }
     return comboTypes.Text;
    }
   }

   string Fabricant
   {
    get
    {
     if (string.IsNullOrEmpty(comboFabricants.Text) || comboFabricants.Text.Trim() == "")
     {
      comboFabricants.Focus();
      throw new ArgumentException(Properties.Resources.Message_SelectFabricant );
     }
     return comboFabricants.Text;
    }
   }

   string Site
   {
    get
    {
     if (string.IsNullOrEmpty(comboSites.Text) || comboSites.Text.Trim() == "")
     {
      comboSites.Focus();
      throw new ArgumentException(Properties.Resources.Message_SelectSite); 
     }
     return comboSites.Text;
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

        // double a = double.Parse(txtTare.Text);
        //txtTare.Text = string.Format("{0:00.000}", a);   
        return value;
      }
    }

   
    DateTime DateFabrication
   {
    get
    {
     DateTime value;
     if (!DateTime.TryParse(dateFabrication.Text, out value) || value <= DateTime.MinValue)
     {
      dateFabrication.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterDateFabrication);
     }
     return value;
    }
   }

   DateTime DateReprouve
   {
    get
    {
     DateTime value;
     if (!DateTime.TryParse(dateReprouve.Text, out value) || value <= DateTime.MinValue)
     {
      dateReprouve.Focus();
       throw new ArgumentException(Properties.Resources.Message_EnterDateReprouve);
     }
     return value;
    }
   }

   #endregion

   #region Internal properties

   internal Guid EntityId
   {
    get
    {
     return bottles.Id;
    }
   }

   #endregion

   #region Language

   private void ApplyLanguage()
   {
    lblFormTitle.Text  = Properties.Resources.Label_Bouteille;
    grpBouteille.Text  = Properties.Resources.Label_Bouteille;
    label9.Text        = Properties.Resources.FormCaption_RejectingDate;
    label8.Text        = Properties.Resources.Label_DateFabrication;
    label7.Text        = Properties.Resources.Label_Tare;
    label6.Text        = Properties.Resources.FormCaption_Site;
    label5.Text        = Properties.Resources.FormCaption_Manufacturer;
    label4.Text        = Properties.Resources.FormCaption_BottleType;
    btnAnnuler.Text    = Properties.Resources.Btn_Annuler;
   }

   #endregion

   #region Static methods

   //internal static string GetTextMask(int maskLength)
   //{
   //  return GetMask('.', maskLength);
   //}
   //internal static string GetIntMask(int maskLength)
   //{
   //  return GetMask('9', maskLength);
   //}

   //static string GetMask(char c, int maskLength)
   //{
   //  StringBuilder sb = new StringBuilder();
   //  for (int i = 1; i <= maskLength; i++)
   //  {
   //   sb.Append(c);
   //  }
   //  return sb.ToString();
   //}

   #endregion

   #region Event handling

   private void btnOk_Click(object sender, EventArgs e)
   {
    DateTime vdf;
    DateTime vdr;
    try
    {
     if (UidTag == 0 ||
         Type == null ||
         Tare == 0 ||
         Fabricant == null ||
         Site == null
         ) { }
     vdf = DateFabrication;
     vdr = DateReprouve;
     if (vdf.CompareTo(DateTime.Today) > 0)
     {
      dateFabrication.Focus();
      throw new ArgumentException(Properties.Resources.Message_DateFabricationPlusGrandsToday);
     }
     if (vdf.CompareTo(vdr) > 0)
     {
      dateReprouve.Focus();  
      throw new ArgumentException(Properties.Resources.Message_DateReprouvePlusGrandsDateFabrication);
     }
    }
    catch (ArgumentException ex)
    {
     MessageBox.Show(ex.Message);
     return;
    }
    try
    { 
     bottles.Uid = UidTag;
     bottles.Weight  = Tare;
     bottles.ManufacturingDate  = vdf;
    // bottles.RejectingDate  = vdr;
     bottles.Save();
     DialogResult = DialogResult.OK;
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
   }
  
   #endregion 
 
  }
}