using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
//using Hakim.GestionBouteille.Controls;
using MyGeneration.dOOdads;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Emplisseurs : Form
  {
   #region Fields

   Recherche Search = new Recherche(); 
   Recherche.SearchEventArgs lastSearchArgs = null;

   #endregion

   #region Constructor

   public Emplisseurs()
   {
    InitializeComponent();
    ApplyLanguage();
    DialogStyler.Apply(this);
    Controls.Add(Search);
    Search.Dock = System.Windows.Forms.DockStyle.Top;
    Search.Size = new System.Drawing.Size(629, 80);
    Search.TabIndex = 0;
    Search.ExecuteSearch += new Recherche.SearchEventHandler(Search_ExecuteSearch);
   }

   #endregion

   #region Language

   private void ApplyLanguage()
   {
    lblFormTitle.Text              = Properties.Resources.Label_Fillers;
    this.Text                      = Properties.Resources.Label_Fillers;
    btnAjout.Text                  = Properties.Resources.Btn_Add;
    btnModifier.Text               = Properties.Resources.Btn_Modify;
    btnSupprim.Text                = Properties.Resources.Btn_Delete;
    btnQuit.Text                   = Properties.Resources.Btn_Close;
    Search.GrpRechercheAsText      = Properties.Resources.Label_SearchGroup;
    Search.BtnRechercheAsText      = Properties.Resources.Btn_Search;
    Search.BtnAfficherToutAsText   = Properties.Resources.Label_DisplayAll;
    Search.CodeAsText              = Properties.Resources.FormCaption_Owner;
    Search.NomAsText               = Properties.Resources.FormCaption_Designation;
   }

   #endregion

   #region Event handling

   private void FrmEmplisseurs_Load(object sender, EventArgs e)
   {
    AuditService.Log("VIEW", "Fillers", "Opened Fillers list");
    BindGrid(Guid.Empty,false );
   }

   private void btnAjout_Click(object sender, EventArgs e)
   {
    Emplisseur emplisseur = new Emplisseur(Guid.Empty);
    if (emplisseur.ShowDialog(this) == DialogResult.OK)
    {
     var f = new Data.Fillers();
     string fName = f.LoadByPrimaryKey(emplisseur.EntityId) ? f.Name : "?";
     AuditService.Log("CREATE", "Fillers", $"Created filler '{fName}'");
     BindGrid(emplisseur.EntityId,false );
    }
   }

   private void btnModif_Click(object sender, EventArgs e)
   {
    Modify(); 
   }

   private void Search_ExecuteSearch(object sender, Recherche.SearchEventArgs e)
   {
     Data.Fillers fillers = new Data.Fillers();
     e.Result = fillers.Search(e.Name, e.Code);
    if (e.Result)
    {
      AuditService.Log("VIEW", "Fillers", "Search performed");
      BindGrid(fillers, Guid.Empty);
     lastSearchArgs = e;
    }
    else
    {
     lastSearchArgs = null;
    }
   }

   private void btnSupprim_Click(object sender, EventArgs e)
   {
    DataRow row = App.GetSelectedRow(gridEmplisseurs);
    if (row != null)
    {
     string name = row[Data.Fillers.ColumnNames.Name].ToString();
     if (MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
     name), "", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
     {
      string sId = row[Data.Fillers.ColumnNames.Id].ToString();
      Guid id = new Guid(sId);
      Data.Fillers fillers = new Data.Fillers();
      if (fillers.LoadByPrimaryKey(id))
      {
        fillers.MarkAsDeleted();
        fillers.Save();
        AuditService.Log("DELETE", "Fillers", $"Deleted filler '{name}'");
       BindGrid(Guid.Empty,true );
      }
     }
    }
   }

   private void gridEmplisseurs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
   {
    if (e.RowIndex >= 0)
    {
     Modify();
    }
   } 
 
   #endregion

   #region Private methods

   void BindGrid(Guid selectedId,bool searchOn)
   {
    Data.Fillers fillers = new Data.Fillers();   
    if (!searchOn || lastSearchArgs == null)
    {
      fillers.LoadAll();
     Search.Clear();
     lastSearchArgs = null;
    }
    else
    {
      fillers.Search(lastSearchArgs.Name, lastSearchArgs.Code);
    }
    BindGrid(fillers, selectedId);     
   }

   void BindGrid(Data.Fillers   BE, Guid selectedId)
   {
    BE.Sort = Data.Fillers  .ColumnNames.Name ;
    gridEmplisseurs.DataSource = BE.DefaultView;
    gridEmplisseurs.Columns[Data.Fillers.ColumnNames.Id].Visible = false;
    gridEmplisseurs.Columns[Data.Fillers.ColumnNames.Address ].Visible = false;  
    App.SetSelectedRow(gridEmplisseurs, selectedId, Data.Fillers.ColumnNames.Id);
    try
    {
      foreach (DataGridViewColumn column in gridEmplisseurs.Columns)
      {
        column.HeaderText = Fillers.ColumnTitles.ColumnToTitle(column.DataPropertyName);
      }
    }
    catch
    {
    }
   }

   void  Modify()
   {
    DataRow row = App.GetSelectedRow(gridEmplisseurs);
    if (row != null)
    {
     string sId   = row[Data.Fillers.ColumnNames.Id].ToString();
     string sName = row[Data.Fillers.ColumnNames.Name].ToString();
     Emplisseur emplisseur = new Emplisseur(new Guid(sId));
     if (emplisseur.ShowDialog(this) == DialogResult.OK)
     {
      AuditService.Log("UPDATE", "Fillers", $"Modified filler '{sName}'");
      BindGrid(emplisseur.EntityId, true);
     }
    }
   }
     
   #endregion    
    
  }
}