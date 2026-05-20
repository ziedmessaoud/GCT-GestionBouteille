using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Hakim.Network.Controls;

namespace Hakim.Network.Dialogs
{
  public partial class GetConnectedTerminals : Form
  {
    #region fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    readonly  TerminalList terminalList = new TerminalList(); 
    readonly string HostName;
    readonly int Port;

    #endregion

    #region Constructor

    public GetConnectedTerminals(string hostName, int port)
    {  
      InitializeComponent();
      HostName  = hostName;
      Port = port;
      terminalListPanel.Controls.Add(terminalList);
      terminalList.Dock = System.Windows.Forms.DockStyle.Fill;
      Controls.Add(connectionCtl);
      connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
      connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
      connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

    #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      GetTerminals();
      UpdateButtons(true);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        byte[] bytes;
        switch (e.Data.Command)
        {
          case (UInt16)ServerCommands.GetConnectedTerminals:

            List<Hakim.Network.Terminal> list = Conversion.ToTerminalList(e.Data.Content);
            if (list != null)
            {
              terminalList.UpdateList(list, TerminalList.TerminalListType.None);
            }
            break;
        }
      }
    }

    #endregion

    #region Form

    private void GetConnectedTerminals_Load(object sender, EventArgs e)
    {
      UpdateButtons(false);
      connectionCtl.Connect(HostName, Port);
    }

    private void GetConnectedTerminals_FormClosing(object sender, FormClosingEventArgs e)
    {
     connectionCtl.CloseConnection();
    }

    private void cmdGetConnectedTerminals_Click(object sender, EventArgs e)
    {
     GetTerminals();
    }

    private void cmdClose_Click(object sender, EventArgs e)
    {
     Close();
    }

    #endregion

    #region private methods

    void UpdateButtons(bool enabled)
    {
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          cmdGetConnectedTerminals.Enabled = enabled;
          //cmdClose.Enabled = enabled;
        }));
      }
      catch
      { }
    }

    void GetTerminals()
    {
     connectionCtl.Send((UInt16)ServerCommands.GetConnectedTerminals);  
    }

    #endregion

  }
}