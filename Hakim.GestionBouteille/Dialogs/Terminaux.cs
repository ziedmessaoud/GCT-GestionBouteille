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
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Terminaux : Form
  {
   #region Fields

   Recherche Search = new Recherche(); 
   Recherche.SearchEventArgs lastSearchArgs = null;

   #endregion

   #region Constructor

   public Terminaux()
   {
    InitializeComponent();
    DialogStyler.Apply(this);
    Controls.Add(Search);
    Search.Dock = System.Windows.Forms.DockStyle.Top;
    Search.Size = new System.Drawing.Size(627, 80);
    Search.TabIndex = 0;
    Search.ExecuteSearch = new Recherche.SearchEventHandler(Search_ExecuteSearch);
    ApplyLanguage();
   }

   #endregion

   #region Language

   private void ApplyLanguage()
   {
    lblFormTitle.Text              = Properties.Resources.Label_Terminals;
    this.Text                      = Properties.Resources.Label_Terminals;
    btnAjout.Text                  = Properties.Resources.Btn_Add;
    btnModifier.Text               = Properties.Resources.Btn_Modify;
    btnSupprim.Text                = Properties.Resources.Btn_Delete;
    btnQuit.Text                   = Properties.Resources.Btn_Close;
    Search.GrpRechercheAsText      = Properties.Resources.Label_SearchGroup;
    Search.BtnRechercheAsText      = Properties.Resources.Btn_Search;
    Search.BtnAfficherToutAsText   = Properties.Resources.Label_DisplayAll;
    Search.CodeAsText              = Properties.Resources.Label_Terminals;
    Search.NomAsText               = Properties.Resources.FormCaption_Designation;
   }

   #endregion

   #region Event handling

   private void Terminaux_Load(object sender, EventArgs e)
   {
    AuditService.Log("VIEW", "Terminals", "Opened Terminals list");
    BindGrid(Guid.Empty,false );
   }

   private void btnAjout_Click(object sender, EventArgs e)
   {
    Terminal terminal = new Terminal(Guid.Empty);
    if (terminal.ShowDialog(this) == DialogResult.OK)
    {
     var t = new Data.Terminals();
     string tName = t.LoadByPrimaryKey(terminal.EntityId) ? t.Name : "?";
     AuditService.Log("CREATE", "Terminals", $"Created terminal '{tName}'");
     BindGrid(terminal.EntityId,false );
    }
   }

   private void btnModifier_Click(object sender, EventArgs e)
   {
    Modify(); 
   }

   private void btnSupprim_Click(object sender, EventArgs e)
   {
    DataRow row = App.GetSelectedRow(gridTerminaux);
    if(row!=null)
    {
     string name = row[Data.Terminals.ColumnNames.Name].ToString();
     if(MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
     name),"",MessageBoxButtons.YesNoCancel)==DialogResult.Yes)
     {
      string sId=row[Data.Terminals.ColumnNames.Id].ToString();
      Guid id=new Guid(sId);
      Data.Terminals terminals=new Data.Terminals();
      if(terminals.LoadByPrimaryKey(id))
      {
       terminals.MarkAsDeleted();
       terminals.Save();
       AuditService.Log("DELETE", "Terminals", $"Deleted terminal '{name}'");
       BindGrid(Guid.Empty,true );
      }
     }
    }
   }

   private void Search_ExecuteSearch(object sender, Recherche.SearchEventArgs e)
   {
    Data.Terminals terminals = new Data.Terminals();
    e.Result = terminals.Search(e.Name, e.Code);
    if (e.Result)
    {
     AuditService.Log("VIEW", "Terminals", "Search performed");
     BindGrid(terminals, Guid.Empty);
     lastSearchArgs = e;
    }
    else
    {
     lastSearchArgs = null;
    }
   }

   private void gridTerminaux_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
    Data.Terminals terminals = new Data.Terminals();   
    if (!searchOn || lastSearchArgs == null)
    {
      terminals.LoadAll();
      Search.Clear();
      lastSearchArgs = null;
    }
    else
    {
     terminals.Search(lastSearchArgs.Name , lastSearchArgs.Code);
    }   
    BindGrid(terminals, selectedId);  
   }

   void BindGrid(Data.Terminals BE, Guid selectedId)
   {
     BE.Sort = Data.Terminals.ColumnNames.Name; 
    gridTerminaux.DataSource = BE.DefaultView;
    gridTerminaux.Columns[Data.Terminals.ColumnNames.Id].Visible = false;
    gridTerminaux.Columns[Data.Terminals.ColumnNames.Ip].Visible = false;
    gridTerminaux.Columns[Data.Terminals.ColumnNames.Port].Visible = false;
    //gridTerminaux.Columns[Data.Terminals.ColumnNames.ManageByServer].Visible = false;              
    App.SetSelectedRow(gridTerminaux , selectedId, Data.Terminals.ColumnNames.Id);
    try
    {
      foreach (DataGridViewColumn column in gridTerminaux.Columns)
      {
        column.HeaderText = Data.Terminals.ColumnTitles.ColumnToTitle(column.DataPropertyName);
      }
    }
    catch
    {
    }
   }

   void Modify()
   {
    DataRow row = App.GetSelectedRow(gridTerminaux );
    if (row != null)
    {
     string sId   = row[Data.Terminals.ColumnNames.Id].ToString();
     string sName = row[Data.Terminals.ColumnNames.Name].ToString();
     Terminal terminal = new Terminal(new Guid(sId));
     if (terminal.ShowDialog(this) == DialogResult.OK)
     {
      AuditService.Log("UPDATE", "Terminals", $"Modified terminal '{sName}'");
      BindGrid(terminal.EntityId, true);
     }
    }
   }

   #endregion

  }
}