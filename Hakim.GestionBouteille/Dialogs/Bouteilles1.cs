using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Utils;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Bouteilles1 : Form
  {
    #region Constructor

    public Bouteilles1()
    {
      InitializeComponent();
      ApplyLanguage();
    }

    private void ApplyLanguage()
    {
      lblFormTitle.Text  = Properties.Resources.Label_Bottles;
      this.Text          = Properties.Resources.Label_Bottles;
      btnAjouter.Text    = Properties.Resources.Btn_Add;
      btnModifier.Text   = Properties.Resources.Btn_Modify;
      btnSupprimer.Text  = Properties.Resources.Btn_Delete;
      btnFermer.Text     = Properties.Resources.Btn_Close;
    }

    #endregion

    #region Event handling

    private void Bouteilles1_Load(object sender, EventArgs e)
    {
     Data.Bottles bottles = new Data.Bottles();
     bottles.LoadAll();
     bottles.Paging();
     //bouteilles.Display();   
     gridBouteilles.DataSource = bottles.DefaultView;
     gridBouteilles.Columns[Data.Bottles.ColumnNames.Id].Visible = false;
     gridBouteilles.Columns[Data.Bottles.ColumnNames.Manufacturer ].Visible = false;
     //gridBouteilles.Columns[Data.Bottles.ColumnNames.Site].Visible = false;
     gridBouteilles.Columns[Data.Bottles.ColumnNames.Type].Visible = false;
     foreach (DataGridViewColumn col in gridBouteilles.Columns)
     {
       string title = Data.Bottles.ColumnTitles.ColumnToTitle(col.DataPropertyName);
       if (!string.IsNullOrEmpty(title)) col.HeaderText = title;
     }
    }

    #endregion
   
 }
}