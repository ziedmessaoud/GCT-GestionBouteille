using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using MyGeneration.dOOdads;
using Hakim.Controls;
//using Hakim.GestionBouteille.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Fabricant : Form
  {
   #region Fields   
   
    BasicData ctlBasicData = new BasicData(); 
   Data.Manufacturers manufacturers = new Data.Manufacturers();   
    
   #endregion

   #region Constructor

   public Fabricant(Guid Id)
   {
    InitializeComponent();
    lblFormTitle.Text = Properties.Resources.FormCaption_Manufacturer;
    btnAnnuler.Text   = Properties.Resources.Btn_Annuler;
    DialogStyler.Apply(this);
    Controls.Add(ctlBasicData);
    ctlBasicData.Dock = System.Windows.Forms.DockStyle.Top;
    ctlBasicData.Location = new System.Drawing.Point(10, 10);
    ctlBasicData.MinimumSize = new System.Drawing.Size(338, 50);
    ctlBasicData.Size = new System.Drawing.Size(389, 97);
    ctlBasicData.TabIndex = 0;
    ctlBasicData.Mask = BasicData.GetTextMask(8);
    ctlBasicData.CodeAsText = Properties.Resources.FormCaption_Manufacturer;
    ctlBasicData.NomAsText = Properties.Resources.FormCaption_Designation;
               
    #region Loading data

    if (Id == Guid.Empty)
    {
      manufacturers.AddNew();
     Text = Properties.Resources.FormCaption_AjouterFabricant;
    } 
    else 
    {
     Text = Properties.Resources.FormCaption_ModifierFabricant;
     if (!manufacturers.LoadByPrimaryKey(Id))
     {
      throw new DataException(Properties.Resources.Exception_FabricantNonTrouve);
     }
    }
    ctlBasicData.BindData(
    manufacturers,
    Data.Manufacturers.ColumnNames.Name ,
    Data.Manufacturers .ColumnNames.Code);
    ctlAdresse.LoadAdresse(manufacturers.Address );
     
    #endregion

   }
  
   #endregion

   #region Internal properties

   internal Guid EntityId
   {
    get
    {
      return manufacturers.Id;
    }
   }
    
   #endregion

   #region Event handling

   private void btnOk_Click(object sender, EventArgs e)
   {
    try
    {
     ctlBasicData.CheckInput();
     ctlAdresse.CheckInput();
    }
    catch (ArgumentException ex)
    {
     MessageBox.Show(ex.Message);
     return;
    }
    TransactionMgr tx = TransactionMgr.ThreadTransactionMgr();
    try
    {
     tx.BeginTransaction();
     ctlAdresse.SaveAdresse();
     manufacturers.Address  = ctlAdresse.Id;
     manufacturers.Save();
     tx.CommitTransaction();
     DialogResult = DialogResult.OK;
    }
    catch (Exception ex)
    {
     tx.RollbackTransaction();
     TransactionMgr.ThreadTransactionMgrReset();

     System.Data.SqlClient.SqlException sqlEx = ex as System.Data.SqlClient.SqlException;
     if (sqlEx != null)
     {
      switch (sqlEx.Number)
      {
       case (int)App.SqlClientExceptionNumbers.UniqueIndex:
         MessageBox.Show(string.Format(Properties.Resources.Exception_Fabricant_CodeExiste, manufacturers.s_Code));
       return;    
      }
     }
    MessageBox.Show(Properties.Resources.Exception_SaveError);
    }
   }
      
   #endregion

  }
}
       











        

        
