using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Auth;
using Hakim.GestionBouteille.Data;
using MyGeneration.dOOdads;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Sites : Form
  {
   #region fields

    Recherche Search = new Recherche();  
    Recherche.SearchEventArgs lastSearchArgs = null;

   #endregion

   #region Constructor

   public Sites()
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
    lblFormTitle.Text              = Properties.Resources.FormCaption_Site;
    this.Text                      = Properties.Resources.FormCaption_Site;
    btnAjout.Text                  = Properties.Resources.Btn_Add;
    btnModifier.Text               = Properties.Resources.Btn_Modify;
    btnSupprim.Text                = Properties.Resources.Btn_Delete;
    btnQuit.Text                   = Properties.Resources.Btn_Close;
    Search.GrpRechercheAsText      = Properties.Resources.Label_SearchGroup;
    Search.BtnRechercheAsText      = Properties.Resources.Btn_Search;
    Search.BtnAfficherToutAsText   = Properties.Resources.Label_DisplayAll;
    Search.CodeAsText              = Properties.Resources.FormCaption_Site;
    Search.NomAsText               = Properties.Resources.FormCaption_Designation;
   }

   #endregion

   #region Event handling

   private void FrmSites_Load(object sender, EventArgs e)
   {
    AuditService.Log("VIEW", "Sites", "Opened Sites list");
    BindGrid(Guid.Empty,false );
   }

   private void btnAjout_Click(object sender, EventArgs e)
   {
    Site site = new Site(Guid.Empty);
    if (site.ShowDialog(this) == DialogResult.OK)
    {
     var s = new Data.Sites();
     string sName = s.LoadByPrimaryKey(site.EntityId) ? s.Name : "?";
     AuditService.Log("CREATE", "Sites", $"Created site '{sName}'");
     BindGrid(site.EntityId,false );
    }
   }

   private void btnModif_Click(object sender, EventArgs e)
   {
    Modify(); 
   }

   private void btnSupprim_Click(object sender, EventArgs e)
   {
     DataRow row = App.GetSelectedRow(gridSites);
     if (row != null)
     {
       string name = row[Data.Sites.ColumnNames.Name].ToString();
       if (MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
       name), "", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
       {
         string sId = row[Data.Sites .ColumnNames.Id].ToString();
         Guid id = new Guid(sId);
         Data.Sites sites = new Data.Sites();
         if (sites.LoadByPrimaryKey(id))
         {
           sites.MarkAsDeleted();
           sites.Save();
           AuditService.Log("DELETE", "Sites", $"Deleted site '{name}'");
           BindGrid(Guid.Empty, true);
         }
       }
     }
   }

   public void Search_ExecuteSearch(object sender, Recherche.SearchEventArgs e)
   {
    Data.Sites sites = new Data.Sites();
    e.Result = sites.Search(e.Name , e.Code);
    if (e.Result)
    {
     AuditService.Log("VIEW", "Sites", "Search performed");
     BindGrid(sites, Guid.Empty);
     lastSearchArgs = e;
    }
    else
    {
     lastSearchArgs = null;
    }
   }

   private void gridSites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
    Data.Sites sites = new Data.Sites();
    if (!searchOn || lastSearchArgs == null)
    {
      sites.LoadAll();
      Search.Clear();
      lastSearchArgs = null;
    }
    else
    {
     sites.Search(lastSearchArgs.Name , lastSearchArgs.Code);       
    }
    BindGrid(sites, selectedId);   
   }

   void BindGrid(Data.Sites BE,Guid selectedId)
   {
    BE.Sort = Data.Sites.ColumnNames.Name;
    gridSites.DataSource=BE.DefaultView;
    gridSites.Columns[Data.Sites.ColumnNames.Id].Visible = false;
    gridSites.Columns[Data.Sites.ColumnNames.Address ].Visible = false; 
    App.SetSelectedRow(gridSites,selectedId,Data.Sites.ColumnNames.Id);
    try
    {
      foreach (DataGridViewColumn column in gridSites.Columns)
      {
        column.HeaderText =Data.Sites.ColumnTitles.ColumnToTitle(column.DataPropertyName);
      }
    }
    catch
    {
    }
   }

   void Modify()
   {
    DataRow row = App.GetSelectedRow(gridSites);
    if (row != null)
    {
     string sId   = row[Data.Sites.ColumnNames.Id].ToString();
     string sName = row[Data.Sites.ColumnNames.Name].ToString();
     Site site = new Site(new Guid(sId));
     if (site.ShowDialog(this) == DialogResult.OK)
     {
      AuditService.Log("UPDATE", "Sites", $"Modified site '{sName}'");
      BindGrid(site.EntityId, true);
     }
    }
   }

   #endregion
  
  }
}