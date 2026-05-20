using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Controls;
using Hakim.GestionBouteille.Data;
using Hakim.GestionBouteille.Utils;  
using MyGeneration.dOOdads;   

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Bouteilles : Form
  {
   #region Fields

   RechercheBouteille.SearchBouteilleEventsArgs lastSearchBouteilleArgs=null;
    
   #endregion

   #region Constructor

   public Bouteilles()
   {
    InitializeComponent();
    ApplyLanguage();
    SearchBouteille.ExecuteSearchBouteille += new RechercheBouteille.SearchBouteilleEventHandler(SearchBouteille_ExecuteSearchBouteille);
   }

   private void ApplyLanguage()
   {
    lblFormTitle.Text  = Properties.Resources.Label_ProgrammedBottles;
    this.Text          = Properties.Resources.Label_ProgrammedBottles;
    btnSupprimer.Text  = Properties.Resources.Btn_Delete;
    btnClose.Text      = Properties.Resources.Btn_Close;
    SearchBouteille.GrpSearchAsText       = Properties.Resources.Label_SearchGroup;
    SearchBouteille.BtnSearchAsText       = Properties.Resources.Btn_Search;
    SearchBouteille.BtnShowAllAsText      = Properties.Resources.Label_DisplayAll;
    SearchBouteille.LblManufacturerAsText = Properties.Resources.Search_ColManufacturer;
    SearchBouteille.LblTypeAsText         = Properties.Resources.Search_ColType;
   }

   #endregion

   #region Event handling

   private void Bouteilles_Load(object sender, EventArgs e)
   {
    BindGrid(Guid.Empty,false );     
   }

    private void btnSupprimer_Click(object sender, EventArgs e)
    {
      DataRow row = App.GetSelectedRow(gridBouteilles);
      if (row != null)
      {
        if (MessageBox.Show(String.Format(Properties.Resources.Message_DeleteRecord,
        row[Data.Bottles.ColumnNames.Uid ].ToString()), "", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
        {
          string sId = row[Data.Bottles.ColumnNames.Id].ToString();
          Guid id = new Guid(sId);
          Data.Bottles bottles = new Data.Bottles();
          if (bottles.LoadByPrimaryKey(id))
          {
            bottles.MarkAsDeleted();
            bottles.Save();
            BindGrid(Guid.Empty, true);
          }
        }
      }

    }

   private void SearchBouteille_ExecuteSearchBouteille(object sender, RechercheBouteille.SearchBouteilleEventsArgs e)
   {
     Data.Bottles bottles = new Data.Bottles();
     e.Result = bottles.Search(e.Type, e.Manufacturer );
    if(e.Result)
    {
      BindGrid(bottles,Guid.Empty    );
     lastSearchBouteilleArgs = e;
    }
    else
    {
     lastSearchBouteilleArgs=null;  
    }
   }

   #endregion

   #region Private methods

   void BindGrid(Guid selectedId, bool searchBouteilleOn)
   {
    Data.Bottles bottles = new Data.Bottles();   
    if (!searchBouteilleOn || lastSearchBouteilleArgs == null)
    {
      bottles.LoadAll();
     SearchBouteille.Clear();
     lastSearchBouteilleArgs = null;
    }
    else
    {
     bottles.Search(lastSearchBouteilleArgs.Type, lastSearchBouteilleArgs.Manufacturer );
    }
    BindGrid(bottles, selectedId);
   }

   void BindGrid(Data.Bottles  BE, Guid selectedId)
   {
    BE.Sort = Data.Bottles.ColumnNames.Weight; 
    gridBouteilles.DataSource = BE.DefaultView;
    gridBouteilles.Columns[Data.Bottles .ColumnNames.Id].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.Uid].Visible = false;       
    gridBouteilles.Columns[Data.Bottles.ColumnNames.NextMaintenanceDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.NextPaintingDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.NextRejectingDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.NextReplacementDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.PreviousFillingDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.PreviousMaintenanceDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.PreviousPaintingDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.PreviousRejectingDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.PreviousReplacementDate].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.Owner].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.OwnerSite].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.LastFiller].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.LastFillerSite].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.MinPressure].Visible = false;
    gridBouteilles.Columns[Data.Bottles.ColumnNames.MaxPressure].Visible = false;            
    App.SetSelectedRow(gridBouteilles, selectedId, Data.Bottles .ColumnNames.Id);
    try
    {
      foreach (DataGridViewColumn column in gridBouteilles.Columns)
      {
        column.HeaderText = Data.Bottles.ColumnTitles.ColumnToTitle(column.DataPropertyName);
      }
    }
    catch
    {
    }
   }

   #endregion

  } 
}