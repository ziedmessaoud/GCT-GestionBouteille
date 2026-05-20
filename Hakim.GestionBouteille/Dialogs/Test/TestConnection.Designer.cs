namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class TestConnection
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
      this.cmdConnect = new System.Windows.Forms.Button();
      this.cmdCloseConnection = new System.Windows.Forms.Button();
      this.grpDate = new System.Windows.Forms.GroupBox();
      this.cmdSetDate = new System.Windows.Forms.Button();
      this.cmdGetDate = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.txtHeure = new System.Windows.Forms.MaskedTextBox();
      this.txtDate = new System.Windows.Forms.MaskedTextBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.IdLabel = new System.Windows.Forms.Label();
      this.cmdGetBouteilleId = new System.Windows.Forms.Button();
      this.label3 = new System.Windows.Forms.Label();
      this.rbTous = new System.Windows.Forms.RadioButton();
      this.rbTerminal2 = new System.Windows.Forms.RadioButton();
      this.rbTerminal1 = new System.Windows.Forms.RadioButton();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.terminalLabel = new System.Windows.Forms.Label();
      this.cmdGetAllTerminals = new System.Windows.Forms.Button();
      this.label5 = new System.Windows.Forms.Label();
      this.cmdGetConnetcedTerminals = new System.Windows.Forms.Button();
      this.grpDate.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // cmdConnect
      // 
      this.cmdConnect.Location = new System.Drawing.Point(12, 12);
      this.cmdConnect.Name = "cmdConnect";
      this.cmdConnect.Size = new System.Drawing.Size(268, 23);
      this.cmdConnect.TabIndex = 0;
      this.cmdConnect.Text = "Connect to Server";
      this.cmdConnect.UseVisualStyleBackColor = true;
      this.cmdConnect.Click += new System.EventHandler(this.cmdConnect_Click);
      // 
      // cmdCloseConnection
      // 
      this.cmdCloseConnection.Enabled = false;
      this.cmdCloseConnection.Location = new System.Drawing.Point(12, 323);
      this.cmdCloseConnection.Name = "cmdCloseConnection";
      this.cmdCloseConnection.Size = new System.Drawing.Size(268, 23);
      this.cmdCloseConnection.TabIndex = 1;
      this.cmdCloseConnection.Text = "Close Connection";
      this.cmdCloseConnection.UseVisualStyleBackColor = true;
      this.cmdCloseConnection.Click += new System.EventHandler(this.cmdCloseConnection_Click);
      // 
      // grpDate
      // 
      this.grpDate.Controls.Add(this.cmdSetDate);
      this.grpDate.Controls.Add(this.cmdGetDate);
      this.grpDate.Controls.Add(this.label2);
      this.grpDate.Controls.Add(this.label1);
      this.grpDate.Controls.Add(this.txtHeure);
      this.grpDate.Controls.Add(this.txtDate);
      this.grpDate.Location = new System.Drawing.Point(12, 65);
      this.grpDate.Name = "grpDate";
      this.grpDate.Size = new System.Drawing.Size(268, 91);
      this.grpDate.TabIndex = 3;
      this.grpDate.TabStop = false;
      this.grpDate.Text = "Date et Heure";
      // 
      // cmdSetDate
      // 
      this.cmdSetDate.Enabled = false;
      this.cmdSetDate.Location = new System.Drawing.Point(143, 60);
      this.cmdSetDate.Name = "cmdSetDate";
      this.cmdSetDate.Size = new System.Drawing.Size(108, 23);
      this.cmdSetDate.TabIndex = 5;
      this.cmdSetDate.Text = "Set Date et Heure";
      this.cmdSetDate.UseVisualStyleBackColor = true;
      this.cmdSetDate.Click += new System.EventHandler(this.cmdSetDate_Click);
      // 
      // cmdGetDate
      // 
      this.cmdGetDate.Enabled = false;
      this.cmdGetDate.Location = new System.Drawing.Point(15, 60);
      this.cmdGetDate.Name = "cmdGetDate";
      this.cmdGetDate.Size = new System.Drawing.Size(108, 23);
      this.cmdGetDate.TabIndex = 4;
      this.cmdGetDate.Text = "Get Date et Heure";
      this.cmdGetDate.UseVisualStyleBackColor = true;
      this.cmdGetDate.Click += new System.EventHandler(this.cmdGetDate_Click);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(28, 16);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(30, 13);
      this.label2.TabIndex = 3;
      this.label2.Text = "Date";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(187, 16);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(36, 13);
      this.label1.TabIndex = 2;
      this.label1.Text = "Heure";
      // 
      // txtHeure
      // 
      this.txtHeure.Location = new System.Drawing.Point(190, 34);
      this.txtHeure.Mask = "00:00:00";
      this.txtHeure.Name = "txtHeure";
      this.txtHeure.Size = new System.Drawing.Size(61, 20);
      this.txtHeure.TabIndex = 1;
      // 
      // txtDate
      // 
      this.txtDate.Location = new System.Drawing.Point(15, 34);
      this.txtDate.Mask = "00/00/0000";
      this.txtDate.Name = "txtDate";
      this.txtDate.Size = new System.Drawing.Size(64, 20);
      this.txtDate.TabIndex = 0;
      this.txtDate.ValidatingType = typeof(System.DateTime);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.IdLabel);
      this.groupBox1.Controls.Add(this.cmdGetBouteilleId);
      this.groupBox1.Controls.Add(this.label3);
      this.groupBox1.Location = new System.Drawing.Point(12, 162);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(268, 71);
      this.groupBox1.TabIndex = 6;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Bouteille";
      // 
      // IdLabel
      // 
      this.IdLabel.AutoSize = true;
      this.IdLabel.Location = new System.Drawing.Point(49, 18);
      this.IdLabel.Name = "IdLabel";
      this.IdLabel.Size = new System.Drawing.Size(0, 13);
      this.IdLabel.TabIndex = 6;
      // 
      // cmdGetBouteilleId
      // 
      this.cmdGetBouteilleId.Enabled = false;
      this.cmdGetBouteilleId.Location = new System.Drawing.Point(15, 41);
      this.cmdGetBouteilleId.Name = "cmdGetBouteilleId";
      this.cmdGetBouteilleId.Size = new System.Drawing.Size(236, 23);
      this.cmdGetBouteilleId.TabIndex = 4;
      this.cmdGetBouteilleId.Text = "Get Bouteille ID";
      this.cmdGetBouteilleId.UseVisualStyleBackColor = true;
      this.cmdGetBouteilleId.Click += new System.EventHandler(this.cmdGetBouteilleId_Click);
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(12, 18);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(16, 13);
      this.label3.TabIndex = 3;
      this.label3.Text = "Id";
      // 
      // rbTous
      // 
      this.rbTous.AutoSize = true;
      this.rbTous.Location = new System.Drawing.Point(231, 41);
      this.rbTous.Name = "rbTous";
      this.rbTous.Size = new System.Drawing.Size(49, 17);
      this.rbTous.TabIndex = 11;
      this.rbTous.TabStop = true;
      this.rbTous.Text = "Tous";
      this.rbTous.UseVisualStyleBackColor = true;
      // 
      // rbTerminal2
      // 
      this.rbTerminal2.AutoSize = true;
      this.rbTerminal2.Location = new System.Drawing.Point(115, 41);
      this.rbTerminal2.Name = "rbTerminal2";
      this.rbTerminal2.Size = new System.Drawing.Size(80, 17);
      this.rbTerminal2.TabIndex = 10;
      this.rbTerminal2.TabStop = true;
      this.rbTerminal2.Text = "Terminal 16";
      this.rbTerminal2.UseVisualStyleBackColor = true;
      // 
      // rbTerminal1
      // 
      this.rbTerminal1.AutoSize = true;
      this.rbTerminal1.Location = new System.Drawing.Point(11, 41);
      this.rbTerminal1.Name = "rbTerminal1";
      this.rbTerminal1.Size = new System.Drawing.Size(80, 17);
      this.rbTerminal1.TabIndex = 9;
      this.rbTerminal1.TabStop = true;
      this.rbTerminal1.Text = "Terminal 11";
      this.rbTerminal1.UseVisualStyleBackColor = true;
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.cmdGetConnetcedTerminals);
      this.groupBox2.Controls.Add(this.terminalLabel);
      this.groupBox2.Controls.Add(this.cmdGetAllTerminals);
      this.groupBox2.Controls.Add(this.label5);
      this.groupBox2.Location = new System.Drawing.Point(12, 239);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(268, 71);
      this.groupBox2.TabIndex = 12;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "GetTerminals";
      // 
      // terminalLabel
      // 
      this.terminalLabel.AutoSize = true;
      this.terminalLabel.Location = new System.Drawing.Point(49, 18);
      this.terminalLabel.Name = "terminalLabel";
      this.terminalLabel.Size = new System.Drawing.Size(0, 13);
      this.terminalLabel.TabIndex = 6;
      // 
      // cmdGetAllTerminals
      // 
      this.cmdGetAllTerminals.Enabled = false;
      this.cmdGetAllTerminals.Location = new System.Drawing.Point(15, 41);
      this.cmdGetAllTerminals.Name = "cmdGetAllTerminals";
      this.cmdGetAllTerminals.Size = new System.Drawing.Size(95, 23);
      this.cmdGetAllTerminals.TabIndex = 4;
      this.cmdGetAllTerminals.Text = "Get all terminals";
      this.cmdGetAllTerminals.UseVisualStyleBackColor = true;
      this.cmdGetAllTerminals.Click += new System.EventHandler(this.cmdGetAllTerminals_Click);
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(12, 18);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(16, 13);
      this.label5.TabIndex = 3;
      this.label5.Text = "Id";
      // 
      // cmdGetConnetcedTerminals
      // 
      this.cmdGetConnetcedTerminals.Enabled = false;
      this.cmdGetConnetcedTerminals.Location = new System.Drawing.Point(116, 41);
      this.cmdGetConnetcedTerminals.Name = "cmdGetConnetcedTerminals";
      this.cmdGetConnetcedTerminals.Size = new System.Drawing.Size(135, 23);
      this.cmdGetConnetcedTerminals.TabIndex = 7;
      this.cmdGetConnetcedTerminals.Text = "Get connected terminals";
      this.cmdGetConnetcedTerminals.UseVisualStyleBackColor = true;
      this.cmdGetConnetcedTerminals.Click += new System.EventHandler(this.cmdGetConnetcedTerminals_Click);
      // 
      // TestConnection
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(292, 417);
      this.Controls.Add(this.groupBox2);
      this.Controls.Add(this.rbTous);
      this.Controls.Add(this.rbTerminal2);
      this.Controls.Add(this.rbTerminal1);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.grpDate);
      this.Controls.Add(this.cmdCloseConnection);
      this.Controls.Add(this.cmdConnect);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "TestConnection";
      this.Text = "Test connection";
      this.grpDate.ResumeLayout(false);
      this.grpDate.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button cmdConnect;
    private System.Windows.Forms.Button cmdCloseConnection;
    private System.Windows.Forms.GroupBox grpDate;
    private System.Windows.Forms.Button cmdSetDate;
    private System.Windows.Forms.Button cmdGetDate;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.MaskedTextBox txtHeure;
    private System.Windows.Forms.MaskedTextBox txtDate;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Button cmdGetBouteilleId;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label IdLabel;
    private System.Windows.Forms.RadioButton rbTous;
    private System.Windows.Forms.RadioButton rbTerminal2;
    private System.Windows.Forms.RadioButton rbTerminal1;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.Button cmdGetConnetcedTerminals;
    private System.Windows.Forms.Label terminalLabel;
    private System.Windows.Forms.Button cmdGetAllTerminals;
    private System.Windows.Forms.Label label5;
  }
}