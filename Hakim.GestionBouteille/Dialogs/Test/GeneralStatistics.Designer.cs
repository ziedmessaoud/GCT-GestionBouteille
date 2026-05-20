namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class GeneralStatistics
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
      if (disposing && (components != null))
      {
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
      this.graphCtl = new Graph.graph();
      this.panelCriteres = new System.Windows.Forms.Panel();
      this.rbOperation = new System.Windows.Forms.RadioButton();
      this.rbType = new System.Windows.Forms.RadioButton();
      this.cbOperation = new System.Windows.Forms.ComboBox();
      this.lbCommand = new System.Windows.Forms.Label();
      this.cbType = new System.Windows.Forms.ComboBox();
      this.lbType = new System.Windows.Forms.Label();
      this.panelCriteres.SuspendLayout();
      this.SuspendLayout();
      // 
      // graphCtl
      // 
      this.graphCtl.ContourVisible = true;
      this.graphCtl.CouleurAxe = System.Drawing.Color.DarkGreen;
      this.graphCtl.CouleurContour = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
      this.graphCtl.CouleurFond = System.Drawing.Color.White;
      this.graphCtl.CouleurFondGrille = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
      this.graphCtl.CouleurGrille = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
      this.graphCtl.CouleurTitre = System.Drawing.Color.Teal;
      this.graphCtl.Dock = System.Windows.Forms.DockStyle.Top;
      this.graphCtl.FontAxeX = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.graphCtl.FontAxeY = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.graphCtl.FontTitre = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.graphCtl.ForeColor = System.Drawing.SystemColors.ActiveCaption;
      this.graphCtl.Location = new System.Drawing.Point(0, 0);
      this.graphCtl.Name = "graphCtl";
      this.graphCtl.NbCourbe = 2;
      this.graphCtl.NbElement = 97;
      this.graphCtl.NomAxeX = "Name axis X";
      this.graphCtl.NomAxeY = "Name axis Y";
      this.graphCtl.NomTitre = "Graphic representation ";
      this.graphCtl.OmbreCourbe = true;
      this.graphCtl.PointVisible = true;
      this.graphCtl.Size = new System.Drawing.Size(783, 464);
      this.graphCtl.TabIndex = 17;
      this.graphCtl.ZoomActif = true;
      // 
      // panelCriteres
      // 
      this.panelCriteres.Controls.Add(this.rbOperation);
      this.panelCriteres.Controls.Add(this.rbType);
      this.panelCriteres.Controls.Add(this.cbOperation);
      this.panelCriteres.Controls.Add(this.lbCommand);
      this.panelCriteres.Controls.Add(this.cbType);
      this.panelCriteres.Controls.Add(this.lbType);
      this.panelCriteres.Dock = System.Windows.Forms.DockStyle.Top;
      this.panelCriteres.Location = new System.Drawing.Point(0, 464);
      this.panelCriteres.Name = "panelCriteres";
      this.panelCriteres.Size = new System.Drawing.Size(783, 112);
      this.panelCriteres.TabIndex = 19;
      // 
      // rbOperation
      // 
      this.rbOperation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.rbOperation.AutoSize = true;
      this.rbOperation.Location = new System.Drawing.Point(398, 77);
      this.rbOperation.Name = "rbOperation";
      this.rbOperation.Size = new System.Drawing.Size(87, 17);
      this.rbOperation.TabIndex = 20;
      this.rbOperation.Text = "par operation";
      this.rbOperation.UseVisualStyleBackColor = true;
      this.rbOperation.CheckedChanged += new System.EventHandler(this.rbOperation_CheckedChanged);
      // 
      // rbType
      // 
      this.rbType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.rbType.AutoSize = true;
      this.rbType.Checked = true;
      this.rbType.Location = new System.Drawing.Point(284, 77);
      this.rbType.Name = "rbType";
      this.rbType.Size = new System.Drawing.Size(63, 17);
      this.rbType.TabIndex = 19;
      this.rbType.TabStop = true;
      this.rbType.Text = "par type";
      this.rbType.UseVisualStyleBackColor = true;
      this.rbType.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
      // 
      // cbOperation
      // 
      this.cbOperation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.cbOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbOperation.FormattingEnabled = true;
      this.cbOperation.Location = new System.Drawing.Point(314, 44);
      this.cbOperation.MaxDropDownItems = 13;
      this.cbOperation.Name = "cbOperation";
      this.cbOperation.Size = new System.Drawing.Size(201, 21);
      this.cbOperation.TabIndex = 3;
      this.cbOperation.SelectedIndexChanged += new System.EventHandler(this.cbOperation_SelectedIndexChanged);
      // 
      // lbCommand
      // 
      this.lbCommand.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.lbCommand.AutoSize = true;
      this.lbCommand.Location = new System.Drawing.Point(248, 47);
      this.lbCommand.Name = "lbCommand";
      this.lbCommand.Size = new System.Drawing.Size(53, 13);
      this.lbCommand.TabIndex = 2;
      this.lbCommand.Text = "Operation";
      // 
      // cbType
      // 
      this.cbType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cbType.FormattingEnabled = true;
      this.cbType.Location = new System.Drawing.Point(314, 13);
      this.cbType.Name = "cbType";
      this.cbType.Size = new System.Drawing.Size(201, 21);
      this.cbType.TabIndex = 1;
      this.cbType.SelectedIndexChanged += new System.EventHandler(this.cbType_SelectedIndexChanged);
      // 
      // lbType
      // 
      this.lbType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.lbType.AutoSize = true;
      this.lbType.Location = new System.Drawing.Point(248, 16);
      this.lbType.Name = "lbType";
      this.lbType.Size = new System.Drawing.Size(31, 13);
      this.lbType.TabIndex = 0;
      this.lbType.Text = "Type";
      // 
      // GeneralStatistics
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(783, 621);
      this.Controls.Add(this.panelCriteres);
      this.Controls.Add(this.graphCtl);
      this.MaximizeBox = false;
      this.MaximumSize = new System.Drawing.Size(1300, 660);
      this.MinimizeBox = false;
      this.MinimumSize = new System.Drawing.Size(761, 650);
      this.Name = "GeneralStatistics";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Statistic";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GeneralStatistics_FormClosing);
      this.Load += new System.EventHandler(this.GeneralStatistics_Load);
      this.panelCriteres.ResumeLayout(false);
      this.panelCriteres.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    internal Graph.graph graphCtl;
    private System.Windows.Forms.Panel panelCriteres;
    private System.Windows.Forms.RadioButton rbOperation;
    private System.Windows.Forms.RadioButton rbType;
    private System.Windows.Forms.ComboBox cbOperation;
    private System.Windows.Forms.Label lbCommand;
    private System.Windows.Forms.ComboBox cbType;
    private System.Windows.Forms.Label lbType;
  }
}