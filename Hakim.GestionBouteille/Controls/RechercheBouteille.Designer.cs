namespace Hakim.GestionBouteille.Controls
{
  partial class RechercheBouteille
  {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
      this.grpSearch = new System.Windows.Forms.GroupBox();
      this.cmdShowAll = new System.Windows.Forms.Button();
      this.btnRecherche = new System.Windows.Forms.Button();
      this.comboFabricants = new System.Windows.Forms.ComboBox();
      this.label3 = new System.Windows.Forms.Label();
      this.comboTypes = new System.Windows.Forms.ComboBox();
      this.label1 = new System.Windows.Forms.Label();
      this.grpSearch.SuspendLayout();
      this.SuspendLayout();
      //
      // grpSearch
      //
      this.grpSearch.Controls.Add(this.cmdShowAll);
      this.grpSearch.Controls.Add(this.btnRecherche);
      this.grpSearch.Controls.Add(this.comboFabricants);
      this.grpSearch.Controls.Add(this.label3);
      this.grpSearch.Controls.Add(this.comboTypes);
      this.grpSearch.Controls.Add(this.label1);
      this.grpSearch.Dock = System.Windows.Forms.DockStyle.Fill;
      this.grpSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.grpSearch.Location = new System.Drawing.Point(0, 0);
      this.grpSearch.MaximumSize = new System.Drawing.Size(720, 105);
      this.grpSearch.Name = "grpSearch";
      this.grpSearch.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
      this.grpSearch.Size = new System.Drawing.Size(686, 105);
      this.grpSearch.TabIndex = 0;
      this.grpSearch.TabStop = false;
      this.grpSearch.Text = "Search";
      //
      // cmdShowAll
      //
      this.cmdShowAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.cmdShowAll.Location = new System.Drawing.Point(528, 60);
      this.cmdShowAll.Name = "cmdShowAll";
      this.cmdShowAll.Size = new System.Drawing.Size(142, 27);
      this.cmdShowAll.TabIndex = 5;
      this.cmdShowAll.Text = "Display all";
      this.cmdShowAll.UseVisualStyleBackColor = true;
      this.cmdShowAll.Click += new System.EventHandler(this.cmdShowAll_Click);
      //
      // btnRecherche
      //
      this.btnRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
      this.btnRecherche.Location = new System.Drawing.Point(528, 26);
      this.btnRecherche.Name = "btnRecherche";
      this.btnRecherche.Size = new System.Drawing.Size(142, 27);
      this.btnRecherche.TabIndex = 4;
      this.btnRecherche.Text = "Search";
      this.btnRecherche.UseVisualStyleBackColor = true;
      this.btnRecherche.Click += new System.EventHandler(this.btnRecherche_Click);
      //
      // comboFabricants
      //
      this.comboFabricants.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboFabricants.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboFabricants.FormattingEnabled = true;
      this.comboFabricants.Location = new System.Drawing.Point(128, 60);
      this.comboFabricants.MaxDropDownItems = 20;
      this.comboFabricants.Name = "comboFabricants";
      this.comboFabricants.Size = new System.Drawing.Size(390, 23);
      this.comboFabricants.TabIndex = 3;
      //
      // label3
      //
      this.label3.AutoSize = true;
      this.label3.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label3.Location = new System.Drawing.Point(12, 63);
      this.label3.Name = "label3";
      this.label3.TabIndex = 2;
      this.label3.Text = "Manufacturer";
      //
      // comboTypes
      //
      this.comboTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.comboTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboTypes.FormattingEnabled = true;
      this.comboTypes.Location = new System.Drawing.Point(128, 26);
      this.comboTypes.MaxDropDownItems = 20;
      this.comboTypes.Name = "comboTypes";
      this.comboTypes.Size = new System.Drawing.Size(390, 23);
      this.comboTypes.TabIndex = 1;
      //
      // label1
      //
      this.label1.AutoSize = true;
      this.label1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
      this.label1.Location = new System.Drawing.Point(12, 29);
      this.label1.Name = "label1";
      this.label1.TabIndex = 0;
      this.label1.Text = "Type";
      //
      // RechercheBouteille
      //
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.grpSearch);
      this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.Name = "RechercheBouteille";
      this.Size = new System.Drawing.Size(686, 105);
      this.grpSearch.ResumeLayout(false);
      this.grpSearch.PerformLayout();
      this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpSearch;
    private System.Windows.Forms.Button cmdShowAll;
    private System.Windows.Forms.Button btnRecherche;
    private System.Windows.Forms.ComboBox comboFabricants;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ComboBox comboTypes;
    private System.Windows.Forms.Label label1;
  }
}
