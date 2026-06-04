using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Hakim.GestionBouteille.Auth;

namespace Hakim.GestionBouteille.Dialogs.Test
{
    public partial class ReportForm : Form
    {
        /// <summary>
        /// Displays a Crystal Reports document inside a modern-styled viewer form.
        /// </summary>
        /// <param name="report">The ReportDocument to display (ownership stays with the caller).</param>
        /// <param name="title">Optional report title shown in the header banner.</param>
        public ReportForm(ReportDocument report, string title = "")
        {
            InitializeComponent();

            // Header text
            string displayTitle = string.IsNullOrEmpty(title)
                ? Properties.Resources.Label_PrintTitle
                : title;

            this.Text        = displayTitle;
            lblDocTitle.Text = displayTitle;
            lblMeta.Text     = string.Format(
                "Généré le : {0:dd/MM/yyyy HH:mm}   |   Opérateur : {1}",
                DateTime.Now,
                SessionManager.Username ?? "—");

            crystalViewer.ReportSource = report;
        }
    }
}
