using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.Controls;


namespace Hakim.GestionBouteille.Dialogs
{
  public partial class TypeBouteille : Form
  {
   #region Fields

   BasicData ctlBasicData = new BasicData(); 
   Data.BottlesTypes bottlesTypes = new Data.BottlesTypes();   
  
   #endregion

   #region Constructor

   public TypeBouteille(Guid Id)
   {
    InitializeComponent();
    lblFormTitle.Text = Properties.Resources.FormCaption_BottleType;
    btnAnnuler.Text   = Properties.Resources.Btn_Annuler;
    DialogStyler.Apply(this);
    Controls.Add(ctlBasicData);
    ctlBasicData.Dock = System.Windows.Forms.DockStyle.Top;
    ctlBasicData.Location = new System.Drawing.Point(10, 10);
    ctlBasicData.MinimumSize = new System.Drawing.Size(350, 50);
    ctlBasicData.Size = new System.Drawing.Size(389, 95);
    ctlBasicData.TabIndex = 0;
    ctlBasicData.Mask = BasicData.GetIntMask(3);
    ctlBasicData.CodeAsText = Properties.Resources.FormCaption_BottleType;
    ctlBasicData.NomAsText = Properties.Resources.FormCaption_Designation;     

   #region Loading data

   if (Id == Guid.Empty)
   {
     bottlesTypes.AddNew();
    Text = Properties.Resources.FormCaption_AjouterType;
   }
   else
   {
    Text = Properties.Resources.FormCaption_ModifierType;
    if (!bottlesTypes.LoadByPrimaryKey(Id))
    {
     throw new DataException(Properties.Resources.Exception_TypeBouteilleNonTrouve); 
    }
   }
   if (bottlesTypes.Code > 0)
   {
    ctlBasicData.BindData(
    bottlesTypes,
    Data.BottlesTypes.ColumnNames.Name,
    Data.BottlesTypes.ColumnNames.Code);   
   }

   #endregion

   }

   #endregion

   #region Internal properties

   internal Guid EntityId
   {
    get
    {
      return bottlesTypes.Id;  
    }
   }
   
   #endregion

   #region Event handling

   private void btnOk_Click(object sender, EventArgs e)
   {
   try
   {
    ctlBasicData.CheckInput();
    if (ctlBasicData.CodeAsInt <= 0 || ctlBasicData.CodeAsInt > 255)
     {
      ctlBasicData.FocusCode();
      throw new ArgumentException(Properties.Resources.Message_CheckCode );
     }
   }
   catch (ArgumentException ex)
   {
    MessageBox.Show(ex.Message);
    return;
   }
   try
   {
     bottlesTypes.Name  = ctlBasicData.Nom;
     bottlesTypes.Code = ctlBasicData.CodeAsInt;
     bottlesTypes.Save();
    this.DialogResult = DialogResult.OK;
   }
   catch (Exception ex)
    {
     System.Data.SqlClient.SqlException sqlex = ex as System.Data.SqlClient.SqlException;
     if (sqlex != null)
     {
      switch (sqlex.Number)
      {
       case (int)App.SqlClientExceptionNumbers.UniqueIndex:
       MessageBox.Show(string.Format(Properties.Resources.Exception_Type_CodeExiste, bottlesTypes.s_Code ));
       return;
      }
     }
    MessageBox.Show(Properties.Resources.Exception_SaveError);
    }
   }

   #endregion
  }
}
