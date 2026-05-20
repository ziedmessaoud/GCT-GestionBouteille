using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using MyGeneration.dOOdads;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class TypesBouteilles : Form
  {
   #region Fields

   Recherche Search = new Recherche(); 
   Recherche.SearchEventArgs lastSearchArgs = null;

   #endregion

   #region Constructor

   public TypesBouteilles()
   {
    InitializeComponent();
    DialogStyler.Apply(this);
    Controls.Add(Search);
    Search.Dock = System.Windows.Forms.DockStyle.Top;
    Search.Size = new System.Drawing.Size(629, 80);
    Search.TabIndex = 0;
    Search.ExecuteSearch += new Recherche.SearchEventHandler(Search_ExecuteSearch);
    ApplyLanguage();
   }

   #endregion

   #region Language

   private void ApplyLanguage()
   {
    lblFormTitle.Text              = Properties.Resources.Label_BottleTypes;
    this.Text                      = Properties.Resources.Label_BottleTypes;
    btnAjout.Text                  = Properties.Resources.Btn_Add;
    btnModifier.Text               = Properties.Resources.Btn_Modify;
    btnSupprim.Text                = Properties.Resources.Btn_Delete;
    btnQuit.Text                   = Properties.Resources.Btn_Close;
    Search.GrpRechercheAsText      = Properties.Resources.Label_SearchGroup;
    Search.BtnRechercheAsText      = Properties.Resources.Btn_Search;
    Search.BtnAfficherToutAsText   = Properties.Resources.Label_DisplayAll;
    Search.CodeAsText              = Properties.Resources.FormCaption_BottleType;
    Search.NomAsText               = Properties.Resources.FormCaption_Designation;
   }

   #endregion

   #region Event handling

   private void TypesBouteilles_Load(object sender, EventArgs e)
   {
    AuditService.Log("VIEW", "BottleTypes", "Opened Bottle Types list");
    BindGrid(Guid.Empty,false );
   }

   private void btnAjout_Click(object sender, EventArgs e)
   {
    TypeBouteille typebouteille = new TypeBouteille(Guid.Empty);
    if (typebouteille.ShowDialog(this) == DialogResult.OK)
    {
     var bt = new Data.BottlesTypes();
     string btName = bt.LoadByPrimaryKey(typebouteille.EntityId) ? bt.Name : "?";
     AuditService.Log("CREATE", "BottleTypes", $"Created bottle type '{btName}'");
     BindGrid(typebouteille.EntityId,false );
    }
   }

   private void btnModifier_Click(object sender, EventArgs e)
   {
    Modify(); 
   }

   private void btnSupprim_Click(object sender, EventArgs e)
   {
    DataRow row = App.GetSelectedRow(gridTypes);
    if (row != null)
    {
     string name = row[Data.BottlesTypes.ColumnNames.Name].ToString();
     if (MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
     name), "", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
     {
      string sId = row[Data.BottlesTypes.ColumnNames.Id].ToString();
      Guid id = new Guid(sId);
      Data.BottlesTypes  bottlesTypes = new Data.BottlesTypes();
      if (bottlesTypes.LoadByPrimaryKey(id))
      {
        bottlesTypes.MarkAsDeleted();
        bottlesTypes.Save();
        AuditService.Log("DELETE", "BottleTypes", $"Deleted bottle type '{name}'");
       BindGrid(Guid.Empty,true );
      }
     }
    }
   }

   private void Search_ExecuteSearch(object sender,Recherche.SearchEventArgs e)
   {
     Data.BottlesTypes bottlesTypes = new Data.BottlesTypes();
     e.Result = bottlesTypes.Search(e.Name , e.Code);
     if (e.Result)
     {
       AuditService.Log("VIEW", "BottleTypes", "Search performed");
       BindGrid(bottlesTypes, Guid.Empty);
       lastSearchArgs = e;
     }
     else
     {
       lastSearchArgs = null;
     }
   }

   private void gridTypes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
    Data.BottlesTypes bottlesTypes = new Data.BottlesTypes();    
    if (!searchOn || lastSearchArgs == null)
    {
      bottlesTypes.LoadAll();
     Search.Clear();
     lastSearchArgs = null;
    }
    else
    {
      bottlesTypes.Search(lastSearchArgs.Name, lastSearchArgs.Code);
    }
    BindGrid(bottlesTypes, selectedId);         
   }

   void BindGrid(Data.BottlesTypes  BE, Guid selectedId)
   {
     BE.Sort = Data.BottlesTypes.ColumnNames.Name;
    gridTypes.DataSource = BE.DefaultView;
    gridTypes.Columns[Data.BottlesTypes .ColumnNames.Id].Visible = false; 
    App.SetSelectedRow(gridTypes, selectedId, Data.BottlesTypes .ColumnNames.Id);
    try
    {
      foreach (DataGridViewColumn column in gridTypes.Columns)
      {
        column.HeaderText = Data.BottlesTypes.ColumnTitles.ColumnToTitle(column.DataPropertyName);
      }
    }
    catch
    {
    }
   }

   void Modify()
   {
    DataRow row = App.GetSelectedRow(gridTypes);
    if (row != null)
    {
     string sId   = row[Data.BottlesTypes.ColumnNames.Id].ToString();
     string sName = row[Data.BottlesTypes.ColumnNames.Name].ToString();
     TypeBouteille typebouteille = new TypeBouteille(new Guid(sId));
     if (typebouteille.ShowDialog(this) == DialogResult.OK)
     {
      AuditService.Log("UPDATE", "BottleTypes", $"Modified bottle type '{sName}'");
      BindGrid(typebouteille.EntityId, true);
     }
    }
   }

   #endregion

  }
}