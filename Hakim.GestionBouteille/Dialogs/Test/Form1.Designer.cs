namespace Hakim.GestionBouteille.Dialogs.Test
{
  partial class Form1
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
      this.label1 = new System.Windows.Forms.Label();
      this.lbCount = new System.Windows.Forms.Label();
      this.button1 = new System.Windows.Forms.Button();
      this.button2 = new System.Windows.Forms.Button();
      this.button3 = new System.Windows.Forms.Button();
      this.textBox1 = new System.Windows.Forms.TextBox();
      this.button4 = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.lbStatistic = new System.Windows.Forms.Label();
      this.button5 = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(12, 32);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(35, 13);
      this.label1.TabIndex = 0;
      this.label1.Text = "Count";
      // 
      // lbCount
      // 
      this.lbCount.AutoSize = true;
      this.lbCount.Location = new System.Drawing.Point(65, 32);
      this.lbCount.Name = "lbCount";
      this.lbCount.Size = new System.Drawing.Size(0, 13);
      this.lbCount.TabIndex = 1;
      // 
      // button1
      // 
      this.button1.Location = new System.Drawing.Point(15, 90);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(123, 23);
      this.button1.TabIndex = 2;
      this.button1.Text = " GetDate";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler(this.button1_Click);
      // 
      // button2
      // 
      this.button2.Location = new System.Drawing.Point(15, 119);
      this.button2.Name = "button2";
      this.button2.Size = new System.Drawing.Size(123, 23);
      this.button2.TabIndex = 3;
      this.button2.Text = "Get StatisticList";
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Click += new System.EventHandler(this.button2_Click);
      // 
      // button3
      // 
      this.button3.Location = new System.Drawing.Point(15, 148);
      this.button3.Name = "button3";
      this.button3.Size = new System.Drawing.Size(123, 23);
      this.button3.TabIndex = 4;
      this.button3.Text = "Get StatisticData";
      this.button3.UseVisualStyleBackColor = true;
      this.button3.Click += new System.EventHandler(this.button3_Click);
      // 
      // textBox1
      // 
      this.textBox1.Location = new System.Drawing.Point(154, 151);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new System.Drawing.Size(100, 20);
      this.textBox1.TabIndex = 5;
      // 
      // button4
      // 
      this.button4.Location = new System.Drawing.Point(15, 177);
      this.button4.Name = "button4";
      this.button4.Size = new System.Drawing.Size(123, 23);
      this.button4.TabIndex = 6;
      this.button4.Text = "Read Chip";
      this.button4.UseVisualStyleBackColor = true;
      this.button4.Click += new System.EventHandler(this.button4_Click);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(12, 62);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(56, 13);
      this.label2.TabIndex = 7;
      this.label2.Text = "Statistique";
      // 
      // lbStatistic
      // 
      this.lbStatistic.AutoSize = true;
      this.lbStatistic.Location = new System.Drawing.Point(82, 62);
      this.lbStatistic.Name = "lbStatistic";
      this.lbStatistic.Size = new System.Drawing.Size(0, 13);
      this.lbStatistic.TabIndex = 8;
      // 
      // button5
      // 
      this.button5.Location = new System.Drawing.Point(15, 206);
      this.button5.Name = "button5";
      this.button5.Size = new System.Drawing.Size(123, 23);
      this.button5.TabIndex = 9;
      this.button5.Text = "Test";
      this.button5.UseVisualStyleBackColor = true;
      this.button5.Click += new System.EventHandler(this.button5_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(292, 266);
      this.Controls.Add(this.button5);
      this.Controls.Add(this.lbStatistic);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.button4);
      this.Controls.Add(this.textBox1);
      this.Controls.Add(this.button3);
      this.Controls.Add(this.button2);
      this.Controls.Add(this.button1);
      this.Controls.Add(this.lbCount);
      this.Controls.Add(this.label1);
      this.Name = "Form1";
      this.Text = "Form1";
      this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label lbCount;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.Button button4;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label lbStatistic;
    private System.Windows.Forms.Button button5;
  }
}