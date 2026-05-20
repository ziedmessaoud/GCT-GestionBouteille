using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Hakim.Network.Controls;

namespace Hakim.Network.Dialogs
{
  public partial class TerminalDateTime : Form
  {
   #region Fields

    readonly ConnectionControl connectionCtl = new ConnectionControl();
    readonly TerminalList terminalList = new TerminalList();
    readonly string HostName;
    readonly int Port;

   #endregion

   #region Constructor

   public TerminalDateTime(string hostName, int port)
   {
    InitializeComponent();
    terminalListPanel.Controls.Add(terminalList);
    terminalList.Dock = System.Windows.Forms.DockStyle.Fill;
    Controls.Add(connectionCtl);
    HostName = hostName;
    Port = port;
    connectionCtl.DataReceived += new ConnectionDataEventHandler(ConnectionCtl_DataReceived);
    connectionCtl.ConnectionEstablished += new ConnectionEventHandler(ConnectionCtl_ConnectionEstablished);
    connectionCtl.ConnectionClosed += new ConnectionEventHandler(ConnectionCtl_ConnectionClosed);
    }

    #endregion

   #region ConnectionCtl

    void ConnectionCtl_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      connectionCtl.Send((UInt16)ServerCommands.GetConnectedTerminals);
    }

    void ConnectionCtl_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateButtons(false);
    }

    void ConnectionCtl_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        switch (e.Data.Command)
        {
          case (UInt16)ServerCommands.GetConnectedTerminals :
            List<Hakim.Network.Terminal> list = Conversion.ToTerminalList(e.Data.Content);
            if (list != null)
            {
              terminalList.UpdateList(list, TerminalList.TerminalListType.DateTime);
              terminalList.CheckAll();
            }
            UpdateButtons(true);
            CallGetDateTime();
            break;

          case (UInt16)TerminalCommands.GetDateTime:
            byte[] dbgBytes = System.Text.Encoding.Default.GetBytes(e.Data.Content);
            Debug.WriteLine("[DT] GetDateTime received - Source=" + e.Data.Source +
              " ContentLen=" + dbgBytes.Length +
              " Bytes=" + string.Join(" ", Array.ConvertAll(dbgBytes, b => b.ToString())));
            DateTime date;
            bool parsed = Entities.ToDateTime(e.Data.Content, out date);
            Debug.WriteLine("[DT] ToDateTime parsed=" + parsed + " date=" + date);
            if (parsed)
              terminalList.UpdateItem(e.Data.Source, date);
            break;
        }
      }
    }

    #endregion

   #region Form

   private void TerminalDateTime_Load(object sender, EventArgs e)
   {
    UpdateButtons(false);
    connectionCtl.Connect(HostName, Port);
   }

   private void cmdGetDateTime_Click(object sender, EventArgs e)
   {
    CallGetDateTime();
   }

   private void cmdSetDateTime_Click(object sender, EventArgs e)
   {
    List<EndPointData> list = terminalList.CheckedEndPoints;
      if (list.Count > 0)
      {
       connectionCtl.Send((UInt16)TerminalCommands.SetDateTime,
         Conversion.GetBytes(DateTime.Now),
         list);
      }
   }

   private void cmdClose_Click(object sender, EventArgs e)
   {
    Close();
   }
 
   private void TerminalDateTime_FormClosing(object sender, FormClosingEventArgs e)
   {
    connectionCtl.CloseConnection();
   }

   #endregion

   #region private methods

   void UpdateButtons(bool enabled)
    {
      try
      {
        Invoke(new MethodInvoker(delegate
        {
          cmdGetDateTime.Enabled = enabled;
          cmdSetDateTime.Enabled = enabled;
          //cmdClose.Enabled = enabled;   
        }));
      }
      catch { }
    }
    void CallGetDateTime()
    {
      if (connectionCtl.IsConnected)
      {
        connectionCtl.Send((UInt16)TerminalCommands.GetDateTime);
      }
    }

   #endregion  
   
  }
}
