using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.GestionBouteille.Utils;
using Hakim.GestionBouteille.UI;
using Hakim.Controls;

namespace Hakim.GestionBouteille.Dialogs
{
  public partial class Terminal : Form
  {
   #region Fields

   BasicData ctlBasicData = new BasicData();
   AdresseIP ctlAdresseIP = new AdresseIP(); 
   Data.Terminals terminals = new Data.Terminals();   

   #endregion
 
   #region Constructor
  
   public Terminal(Guid Id)
   {
    InitializeComponent();
    DialogStyler.Apply(this);
    Controls.Add(ctlBasicData);
    ctlBasicData.Dock = System.Windows.Forms.DockStyle.Top;
    ctlBasicData.Location = new System.Drawing.Point(10, 10);
    ctlBasicData.Size = new System.Drawing.Size(387, 95);
    ctlBasicData.TabIndex = 0;
    grpAdresse.Controls.Add(ctlAdresseIP);
    ctlAdresseIP.TabIndex = 0;
    ctlAdresseIP.Location = new System.Drawing.Point(101, 24);
    ctlAdresseIP.BackColor = System.Drawing.Color.Transparent;
    ctlAdresseIP.Size = new System.Drawing.Size(165, 22);
    ctlAdresseIP.stringIP = "0.0.0.0";
    ctlBasicData.NomAsText = Properties.Resources.FormCaption_Designation;
    ApplyLanguage();

   #region Loading data

   if (Id == Guid.Empty)
   {
    terminals.AddNew();
    Text = Properties.Resources.FormCaption_AjouterTerminal;
   }
   else
   {
    Text = Properties.Resources.FormCaption_ModifierTerminal;
    if (!terminals.LoadByPrimaryKey(Id))
    {
     throw new DataException(Properties.Resources.Exception_TerminalNonTrouve);
    }
  }
   #endregion

   #region Binding Terminal

   ctlBasicData.BindData(
   terminals,
   Data.Terminals.ColumnNames.Name ,
   Data.Terminals .ColumnNames.Code);

   if(terminals.Ip!= "0.0.0.0")  
   {
    ctlAdresseIP.stringIP = terminals.Ip; 
    ctlAdresseIP.DataBindings.Add(new Binding("Text", terminals, Data.Terminals.ColumnNames.Ip));
   }
   if (terminals.Port > 0)
   {
     txtPort.DataBindings.Add(new Binding("Text", terminals, Data.Terminals.ColumnNames.Port));
   }
   cbGereParServeur.DataBindings.Add(new Binding("Checked", terminals, Data.Terminals.ColumnNames.ManageByServer  ));
 
   #endregion

  }

  #endregion

   #region Language

   private void ApplyLanguage()
   {
    lblFormTitle.Text      = Properties.Resources.FormCaption_AjouterTerminal;
    grpAdresse.Text        = Properties.Resources.Label_IPParametres;
    label1.Text            = Properties.Resources.Label_IPAdresse;
    label2.Text            = Properties.Resources.Terminal_Port;
    cbGereParServeur.Text  = Properties.Resources.Label_GereParServeur;
    btnAnnuler.Text        = Properties.Resources.Btn_Annuler;
   }

   #endregion

   #region Internal properties

   internal Guid EntityId
   {
   get
   {
   return terminals.Id;
    }
   }

   int Port
   {
    get
    {
     int value;
     if (!int.TryParse(txtPort.Text, out value) || value <= 0)
     {
      txtPort.Focus();
      throw new ArgumentException(Properties.Resources.Message_EnterPort);
     }
     return value;
     }
    }

   string Ip
   {
    get
    {
    if (string.IsNullOrEmpty(ctlAdresseIP.stringIP) || ctlAdresseIP.stringIP.Trim() == "0.0.0.0")
    {
     ctlAdresseIP.Focus();
     throw new ArgumentException(Properties.Resources.Message_EnterAdresseIP);
    }
     return ctlAdresseIP.stringIP;
   }
   }

   #endregion

   #region Internal Methods

   internal void CheckInput()
    {
     if (Ip == "0.0.0.0"  || Port == 0) { };
    }

    #endregion

   #region Event handling

   private void btnOk_Click(object sender, EventArgs e)
   {
    try
    {
     ctlBasicData.CheckInput();
     CheckInput();
    }
    catch (ArgumentException ex)
    {
     MessageBox.Show(ex.Message);
     return;
    }
    try
    {
     terminals.Ip = Ip;
     terminals.Port = Port;
     terminals.Save();
     this.DialogResult = DialogResult.OK;
    }
    catch (Exception ex)
    {
     System.Data.SqlClient.SqlException sqlex = ex as System.Data.SqlClient.SqlException;
     if (sqlex != null)
     {
      switch (sqlex.Number)
      {
       case (int)App.SqlClientExceptionNumbers.UniqueIndex:
       string errMessage = "";
       if (ex.ToString().IndexOf("IX_Code", StringComparison.InvariantCultureIgnoreCase) >= 0)
       {
        errMessage = string.Format(Properties.Resources.Exception_Terminal_CodeExiste, terminals.s_Code);
       }
       else if (ex.ToString().IndexOf("IX_IP", StringComparison.InvariantCultureIgnoreCase) >= 0)
       {
        errMessage = string.Format(Properties.Resources.Exception_Terminal_IPExiste, terminals.s_Ip);
       } else {
        errMessage = string.Format(Properties.Resources.Exception_Terminal_CodeIPExiste, terminals.s_Code, terminals.s_Ip);
       }

       MessageBox.Show(errMessage);
       return;
      }
     }
    MessageBox.Show(Properties.Resources.Exception_SaveError);
    }
  }

   #endregion

  }
}