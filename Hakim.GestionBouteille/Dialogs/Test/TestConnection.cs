using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.Network;
using Hakim.Network.Controls;

using Network = Hakim.Network;
using Hakim.GestionBouteille.Shared;

namespace Hakim.GestionBouteille.Dialogs.Test
{
  public partial class TestConnection : Form
  {
    #region field

    ConnectionControl connectionCtl;

    Network.Terminal terminal1 = new Network.Terminal("192.168.0.11", 1470);
    Network.Terminal terminal2 = new Network.Terminal("192.168.0.16", 1470);

    #endregion

    #region Constructor

    public TestConnection()
    {
      InitializeComponent();

      connectionCtl = new ConnectionControl();
      connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
      connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
      connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);

      Controls.Add(connectionCtl);     
      Closing += new CancelEventHandler(TestConnection_Closing);
    }

    #endregion

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(true);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      try
      {
      if (e.Data != null)
      { byte[] bytes;
        switch (e.Data.Command)
        {
          case (UInt16)TerminalCommands.GetDateTime :
            DateTime date = Conversion.ToDateTime(e.Data.Content);
            if (date != DateTime.MinValue){
              txtDate.Invoke(new MethodInvoker(delegate { txtDate.Text = date.ToString("dd/MM/yyyy"); }));
              txtDate.Invoke(new MethodInvoker(delegate { txtHeure.Text = date.ToString("HH:mm:ss"); }));
            }
            else
            {
              MessageBox.Show("Date non valide");
            }
            break;

          case (UInt16)UserTerminalCommands.GetBouteilleId:
            bytes = Encoding.Default.GetBytes(e.Data.Content);
            if (bytes.Length >= 8)
            {
              string s = "";
              foreach (byte b in bytes)
              {
                s += string.Format("{0:X2} ", b);
              }
              
              IdLabel.Invoke(new MethodInvoker(delegate { IdLabel.Text = s; }));
            }
            else
            {
              MessageBox.Show("Id non valide");
            }
            break;

          case (UInt16)ServerCommands.GetAllTerminals :
          case (UInt16)ServerCommands.GetConnectedTerminals:
            List<Hakim.Network.Terminal> list = Conversion.ToTerminalList(e.Data.Content);
            if (list != null)
            {
              terminalLabel.Invoke(new MethodInvoker(delegate { terminalLabel.Text = list.Count.ToString(); }));
            }
            else
            {
              MessageBox.Show("Liste de terminaux non valide");
            }
            break;
        }
      }
    }
    catch { }
  }
 

    #endregion

    #region Private methods

  private EndPointData GetTarget()
  {
    if (rbTerminal1.Checked)
    {
      return new EndPointData(terminal1);
    }
    else if (rbTerminal2.Checked)
    {
      return new EndPointData(terminal2);
    }
    else
    {
      return null;
    }
  }

  void UpdateButtons(bool enabled)
  {
    Invoke(new MethodInvoker(delegate
    {
      cmdCloseConnection.Enabled = enabled;
      cmdGetBouteilleId.Enabled = enabled;
      cmdSetDate.Enabled = enabled;
      cmdGetDate.Enabled = enabled;
      cmdGetAllTerminals.Enabled = enabled;
      cmdGetConnetcedTerminals.Enabled = enabled;

    }));
  }

  #endregion
 
    #region Form

  private void cmdConnect_Click(object sender, EventArgs e)
  {
      connectionCtl.Connect(Configurations.ClientServerHost, Configurations.ClientServerPort);
  }

  private void cmdGetDate_Click(object sender, EventArgs e)
  {
   if (connectionCtl.IsConnected)
   {
    connectionCtl.Send((UInt16)TerminalCommands.GetDateTime, GetTarget());
   }
  }

  private void cmdSetDate_Click(object sender, EventArgs e)
  {
    if (connectionCtl.IsConnected)
    {
      if (txtDate.Text != null && txtHeure.Text != null)
      {
        DateTime d1, d2;
        if (DateTime.TryParse(txtDate.Text, out d1) && DateTime.TryParse(txtHeure.Text, out d2))
        {
          DateTime date = new DateTime(d1.Year, d1.Month, d1.Day, d2.Hour, d2.Minute, d2.Second);
          connectionCtl.Send((UInt16)TerminalCommands.SetDateTime, 
            Conversion.GetBytes(date), GetTarget());
        }
      }
    }
  }

  private void cmdCloseConnection_Click(object sender, EventArgs e)
  {
    connectionCtl.CloseConnection();
  }

  private void cmdGetBouteilleId_Click(object sender, EventArgs e)
  {
    IdLabel.Text = "";
    if (connectionCtl.IsConnected)
    {
      connectionCtl.Send((UInt16)UserTerminalCommands.GetBouteilleId, GetTarget());
    }
  }

  void TestConnection_Closing(object sender, CancelEventArgs e)
  {
    if (connectionCtl != null)
    {
      connectionCtl.CloseConnection();
    }
  }

  private void cmdGetAllTerminals_Click(object sender, EventArgs e)
  {
    terminalLabel.Text = "";
    if (connectionCtl.IsConnected)
    {
      connectionCtl.Send((UInt16)ServerCommands.GetAllTerminals);
    }
  }

  private void cmdGetConnetcedTerminals_Click(object sender, EventArgs e)
  {
    terminalLabel.Text = "";
    if (connectionCtl.IsConnected)
    {
      connectionCtl.Send((UInt16)ServerCommands.GetConnectedTerminals);
    }
  }

  #endregion
}
}