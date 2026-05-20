using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Dialogs.Test;
using CrystalDecisions.CrystalReports.Engine;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class ReportForm : Form
  {
    #region Constructor

    public ReportForm(ReportDocument report)
    {
      InitializeComponent();
      this.Text = Properties.Resources.Label_PrintTitle;
      crystalReportBottlesEntities.ReportSource = report;  
    }
 
    #endregion
  }
}