using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Data;
using MyGeneration.dOOdads;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.Controls;


namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Site : Form
  {
   #region Fields

   BasicData ctlBasicData = new BasicData(); 
   Data.Sites sites = new Data.Sites();

   #endregion

   #region Constructor

   public Site(Guid Id)
   {
    InitializeComponent();
    lblFormTitle.Text = Properties.Resources.FormCaption_Site;
    btnAnnuler.Text   = Properties.Resources.Btn_Annuler;
    DialogStyler.Apply(this);
    Controls.Add(ctlBasicData);
    ctlBasicData.Dock = System.Windows.Forms.DockStyle.Top;
    ctlBasicData.Location = new System.Drawing.Point(10, 10);
    ctlBasicData.MinimumSize = new System.Drawing.Size(338, 50);
    ctlBasicData.Size = new System.Drawing.Size(389, 97);
    ctlBasicData.TabIndex = 0;
    ctlBasicData.Mask = BasicData.GetTextMask(8);
    ctlBasicData.CodeAsText = Properties.Resources.FormCaption_Site;
    ctlBasicData.NomAsText = Properties.Resources.FormCaption_Designation; 

  
    #region Loading data

    if (Id == Guid.Empty)
    {
     sites.AddNew();
     Text = Properties.Resources.FormCaption_AjouterSite; 
    } 
    else 
    {
     Text = Properties.Resources.FormCaption_ModifierSite; 
     if (!sites.LoadByPrimaryKey(Id))
     {
      throw new DataException(Properties.Resources.Exception_SiteNonTrouve);
     }
    }
    ctlBasicData.BindData(
    sites,
    Data.Sites.ColumnNames.Name ,
    Data.Sites.ColumnNames.Code);
    ctlAdresse.LoadAdresse(sites.Address );  
     
    #endregion

   }

   #endregion
 
   #region Internal properties

   internal Guid EntityId
   {  
    get
    {
     return sites.Id;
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
    catch(ArgumentException ex)
    {
     MessageBox.Show(ex.Message);
     return;     
    }
   TransactionMgr tx = TransactionMgr.ThreadTransactionMgr();
   try
   {
    tx.BeginTransaction();
    ctlAdresse.SaveAdresse();
    sites.Address  = ctlAdresse.Id;
    sites.Save();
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
       MessageBox.Show(string.Format(Properties.Resources.Exception_Site_CodeExiste, sites.s_Code));
       return;
       }
      }
     MessageBox.Show(Properties.Resources.Exception_SaveError);
    }
   }

   #endregion 

  }
}

