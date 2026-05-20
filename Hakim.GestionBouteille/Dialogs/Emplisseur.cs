using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.UI;
using MyGeneration.dOOdads;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Emplisseur : Form
  {
   #region Fields

   BasicData ctlBasicData = new BasicData(); 
   Data.Fillers fillers = new Data.Fillers();   

   #endregion

   #region Constructor

   public Emplisseur(Guid Id)
   {
     InitializeComponent();
     lblFormTitle.Text = Properties.Resources.FormCaption_Filler;
     button1.Text      = Properties.Resources.Btn_Annuler;
     DialogStyler.Apply(this);
     Controls.Add(ctlBasicData);
     ctlBasicData.Dock = System.Windows.Forms.DockStyle.Top;
     ctlBasicData.Location = new System.Drawing.Point(10, 10);
     ctlBasicData.MinimumSize = new System.Drawing.Size(350, 50);
     ctlBasicData.Size = new System.Drawing.Size(389, 97);
     ctlBasicData.TabIndex = 0;
     this.ShowInTaskbar = false; 
     ctlBasicData.Mask = BasicData.GetTextMask(16);
     ctlBasicData.CodeAsText = Properties.Resources.FormCaption_Filler;
     ctlBasicData.NomAsText = Properties.Resources.FormCaption_Designation;
    
    #region Loading data

    if (Id == Guid.Empty)
    {
      fillers.AddNew();
     Text = Properties.Resources.FormCaption_AjouterEmplisseur;
    }
    else
    {
     Text = Properties.Resources.FormCaption_ModifierEmplisseur;
     if (!fillers.LoadByPrimaryKey(Id))
     {
      throw new DataException(Properties.Resources.Exception_EmplisseurNonTrouve);
     }
    }
    ctlBasicData.BindData(
    fillers,
    Data.Fillers.ColumnNames.Name,
    Data.Fillers.ColumnNames.Code);
    ctlAdresse.LoadAdresse(fillers.Address);    

    #endregion

   }

   #endregion

   #region Internal properties

   internal Guid EntityId
   {
    get
    {
      return fillers.Id;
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
     fillers.Address = ctlAdresse.Id;
     fillers.Save();  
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
         MessageBox.Show(string.Format(Properties.Resources.Exception_Emplisseur_CodeExiste, fillers.s_Code));
       return;
      }
     }
     MessageBox.Show(Properties.Resources.Exception_SaveError);
    }
   }

   #endregion
  }
}

   





















 