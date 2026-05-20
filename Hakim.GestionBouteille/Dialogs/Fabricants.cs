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
using Hakim.GestionBouteille.Auth;
using MyGeneration.dOOdads;
using Hakim.Controls;


namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Fabricants : Form
  {
   #region Fields

   Recherche Search = new Recherche(); 
   Recherche.SearchEventArgs lastSearchArgs = null; 

   #endregion

   #region Constructor

   public Fabricants()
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
    lblFormTitle.Text              = Properties.Resources.Label_Manufacturers;
    this.Text                      = Properties.Resources.Label_Manufacturers;
    btnAjout.Text                  = Properties.Resources.Btn_Add;
    btnModifier.Text               = Properties.Resources.Btn_Modify;
    btnSupprim.Text                = Properties.Resources.Btn_Delete;
    btnQuit.Text                   = Properties.Resources.Btn_Close;
    Search.GrpRechercheAsText      = Properties.Resources.Label_SearchGroup;
    Search.BtnRechercheAsText      = Properties.Resources.Btn_Search;
    Search.BtnAfficherToutAsText   = Properties.Resources.Label_DisplayAll;
    Search.CodeAsText              = Properties.Resources.FormCaption_Manufacturer;
    Search.NomAsText               = Properties.Resources.FormCaption_Designation;
   }

   #endregion

   #region Event handling

   private void Fabriquants_Load(object sender, EventArgs e)
   {
    AuditService.Log("VIEW", "Manufacturers", "Opened Manufacturers list");
    BindGrid(Guid.Empty, false);
   }

   private void btnModifier_Click(object sender, EventArgs e)
   {
    Modify(); 
   }  

   private void btnAjout_Click(object sender, EventArgs e)
   {
    Fabricant fabricant = new Fabricant(Guid.Empty);
    if (fabricant.ShowDialog(this) == DialogResult.OK)
    {
     var m = new Data.Manufacturers();
     string mName = m.LoadByPrimaryKey(fabricant.EntityId) ? m.Name : "?";
     AuditService.Log("CREATE", "Manufacturers", $"Created manufacturer '{mName}'");
     BindGrid(fabricant.EntityId, false);
    }
   }

   private void btnSupprim_Click(object sender, EventArgs e)
   {
    DataRow row = App.GetSelectedRow(gridFabricants);
    if (row != null)
    {
     string name = row[Data.Manufacturers.ColumnNames.Name].ToString();
     if (MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
     name), "", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
     {
      string sId = row[Data.Manufacturers .ColumnNames.Id].ToString();
      Guid id = new Guid(sId);
      Data.Manufacturers manufacturers = new Data.Manufacturers();
      if (manufacturers.LoadByPrimaryKey(id))
      {
        manufacturers.MarkAsDeleted();
        manufacturers.Save();
        AuditService.Log("DELETE", "Manufacturers", $"Deleted manufacturer '{name}'");
        BindGrid(Guid.Empty, true);
      }
     }
    }
   }

   private void Search_ExecuteSearch(object sender, Recherche.SearchEventArgs e)
   {
    Data.Manufacturers manufacturers = new Data.Manufacturers();
    e.Result = manufacturers.Search(e.Name , e.Code);
    if (e.Result)
    {
      AuditService.Log("VIEW", "Manufacturers", "Search performed");
      BindGrid(manufacturers, Guid.Empty);
     lastSearchArgs = e;
    }
    else
    {
     lastSearchArgs = null;
    }
   }

   private void gridFabricants_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
   {
    if (e.RowIndex >= 0)
    {
     Modify();
    }
   }

   #endregion

   #region Private methods

   void BindGrid(Guid selectedId, bool searchOn)
   {
    Data.Manufacturers manufacturers = new Data.Manufacturers();   
    if (!searchOn || lastSearchArgs == null)
    {
     manufacturers.LoadAll();
     Search.Clear();
     lastSearchArgs = null;
    }
    else
    {
     manufacturers.Search(lastSearchArgs.Name, lastSearchArgs.Code);
    }
    BindGrid(manufacturers, selectedId);
   }

   void BindGrid(Data.Manufacturers  BE, Guid selectedId)
   {
     BE.Sort = Data.Manufacturers.ColumnNames.Name;
     gridFabricants.DataSource = BE.DefaultView;
     gridFabricants.Columns[Data.Manufacturers .ColumnNames.Id].Visible = false;
     gridFabricants.Columns[Data.Manufacturers .ColumnNames.Address ].Visible = false;
     App.SetSelectedRow(gridFabricants, selectedId, Data.Manufacturers .ColumnNames.Id);

     SetColHeader(gridFabricants, Data.Manufacturers.ColumnNames.Code, Properties.Resources.FormCaption_Manufacturer);
     SetColHeader(gridFabricants, Data.Manufacturers.ColumnNames.Name, Properties.Resources.FormCaption_Designation);
   }

   static void SetColHeader(DataGridView grid, string colName, string header)
   {
     if (grid.Columns[colName] != null)
       grid.Columns[colName].HeaderText = header;
   }

   void Modify()
   {
    DataRow row = App.GetSelectedRow(gridFabricants);
    if (row != null)
    {
     string sId   = row[Data.Manufacturers.ColumnNames.Id].ToString();
     string sName = row[Data.Manufacturers.ColumnNames.Name].ToString();
     Fabricant fabricant = new Fabricant(new Guid(sId));
     if (fabricant.ShowDialog(this) == DialogResult.OK)
     {
      AuditService.Log("UPDATE", "Manufacturers", $"Modified manufacturer '{sName}'");
      BindGrid(fabricant.EntityId, true);
     }
    }
   }

   #endregion     

   

  }
}