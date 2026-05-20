namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class ReportForm
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        // Disconnect the viewer from the report BEFORE the viewer is disposed.
        // Without this, Crystal Reports' native engine marks the report's layout
        // as "unloaded" while its internal state is still partially dirty, causing
        // the corrupted state to bleed into the next report render (random rotation,
        // misalignment, missing data). Clearing ReportSource first lets the engine
        // release its hold cleanly so the caller can close/dispose the document safely.
        try { crystalReportBottlesEntities.ReportSource = null; } catch { }
        // Explicitly dispose the viewer now (before base.Dispose traverses Controls)
        // so its internal COM objects are released in a controlled, deterministic order.
        try { crystalReportBottlesEntities.Dispose(); } catch { }
        if (components != null)
          components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.crystalReportBottlesEntities = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
      this.SuspendLayout();
      // 
      // crystalReportBottlesEntities
      // 
      this.crystalReportBottlesEntities.ActiveViewIndex = -1;
      this.crystalReportBottlesEntities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.crystalReportBottlesEntities.Dock = System.Windows.Forms.DockStyle.Fill;
      this.crystalReportBottlesEntities.Location = new System.Drawing.Point(0, 0);
      this.crystalReportBottlesEntities.Name = "crystalReportBottlesEntities";
      this.crystalReportBottlesEntities.SelectionFormula = "";
      this.crystalReportBottlesEntities.Size = new System.Drawing.Size(816, 620);
      this.crystalReportBottlesEntities.TabIndex = 0;
      this.crystalReportBottlesEntities.ViewTimeSelectionFormula = "";
      // 
      // ReportForm
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(816, 620);
      this.Controls.Add(this.crystalReportBottlesEntities);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.Name = "ReportForm";
      this.Text = "Print";
      this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
      this.ResumeLayout(false);

    }

    #endregion

    private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportBottlesEntities;
  }
}