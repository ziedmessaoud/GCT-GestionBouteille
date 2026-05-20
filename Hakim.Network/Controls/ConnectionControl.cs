using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Hakim.Network;
using System.Net;

namespace Hakim.Network.Controls
{
  public partial class ConnectionControl : UserControl, IDataReceived
  {
    #region fields

    ClientConnection clientConnection;
    ConnectionDataEventHandler dataReceived;
    public ConnectionEventHandler ConnectionEstablished;
    public ConnectionEventHandler ConnectionClosed;

    #endregion

    #region constructor

    public ConnectionControl()
    {
      InitializeComponent();
      Anchor = statusBar.Anchor;
      Dock = statusBar.Dock;
      statusBar.ImageList = ConnectionStatesSmall;
    }

    #endregion

    #region public methods

    public void Connect( string hostName, int port)
    {
      if (clientConnection == null || !clientConnection.IsConnected)
      {
        clientConnection = new ClientConnection(hostName, port);
        if (clientConnection != null)
        {
          clientConnection.BeginConnection += new ConnectionEventHandler(ClientConnection_BeginConnection);
          clientConnection.ConnectionClosed += new ConnectionEventHandler(ClientConnection_ConnectionClosed);
          clientConnection.ConnectionError += new ConnectionErrorEventHandler(ClientConnection_ConnectionError);
          clientConnection.ConnectionEstablished += new ConnectionEventHandler(ClientConnection_ConnectionEstablished);
          clientConnection.DataReceived += new ConnectionDataEventHandler(ClientConnection_DataReceived);
          clientConnection.Connect();
        }
        else
        {
          UpdateConnexionStatus(Properties.Resources.ClientConnection_ObjectError, "",  ConnectionState.Disconnected);
        }
      }
    }

    public void CloseConnection()
    {
      if (clientConnection != null)
      {
        clientConnection.Close();
        clientConnection = null;
      }
    }

    public void Send(UInt16 command)
    {
      Send(command, null as EndPointData);
    }

    public void Send(UInt16 command, EndPointData target)
    {
      if (clientConnection != null)
      {
        clientConnection.Send(command, target);
      }
    }

    public void Send(UInt16 command, byte[] bytes)
    {
      Send(command, bytes, null as EndPointData);
    }

    public void Send(UInt16 command, byte[] bytes, EndPointData target)
    {
      if (clientConnection != null)
      {
        clientConnection.Send(command, bytes, target);
      }
    }

    public void Send(UInt16 command, List<EndPointData> targetList)
    {
      Send(command, null, targetList);
    }

    public void Send(UInt16 command, byte[] bytes, List<EndPointData> targetList)
    {
      if (clientConnection != null)
      {
        clientConnection.Send(command, bytes, targetList);
      }
    }

    public void RegisterTerminalCommand(ushort command)
    {
      if (clientConnection != null)
      {
        
        clientConnection.RegisterTerminalCommand(command);
      }
    }

    public void AddToolStripItem(ToolStripItem item){
      statusBar.Items.Add(item);
    }

    public ToolStripLabel AddToolStripLabel(){
      ToolStripLabel item = new ToolStripLabel();
      AddToolStripItem(item);
      return item;
    }
    #endregion

    #region private methods

    void UpdateConnexionStatus(string message, string uniqueId, ConnectionState imageIndex)
    {
     UpdateConnexionStatus (message, uniqueId, imageIndex, "");
    }

    void UpdateConnexionStatus(string message, string uniqueId, ConnectionState imageIndex, Exception ex)
    {
      UpdateConnexionStatus (message, uniqueId, imageIndex, ex != null? ex.Message : "");
    }

    void UpdateConnexionStatus(string message, string uniqueId, ConnectionState imageIndex, string errorMessage)
    {
      ConnectionStatus.Text = String.Format(message, uniqueId, errorMessage);
      ConnectionStatus.ImageIndex = (int) imageIndex;
    }

    void OnDataReceived(ConnectionDataEventArgs e)
    {
      if (DataReceived != null)
      {
        DataReceived(this, e);
      }
    }

    void OnConnectionEstablished(ConnectionEventArgs e)
    {
      if (ConnectionEstablished != null)
      {
        ConnectionEstablished(this, e);
      }
    }

    void OnConnectionClosed(ConnectionEventArgs e)
    {
      if (ConnectionClosed != null)
      {
        ConnectionClosed(this, e);
      }
    }
    #endregion 

    #region events

    void ClientConnection_BeginConnection(object sender, ConnectionEventArgs e)
    {
      UpdateConnexionStatus(
        Properties.Resources.ClientConnection_Connecting, 
        e.EndPointData.UniqueId, 
        ConnectionState.Connecting);
    }

    void ClientConnection_ConnectionEstablished(object sender, ConnectionEventArgs e)
    {
      UpdateConnexionStatus(
        Properties.Resources.ClientConnection_Connected,
        e.EndPointData.UniqueId,
        ConnectionState.Connected);
      OnConnectionEstablished(e);
    }

    void ClientConnection_ConnectionError(object sender, ConnectionErrorEventArgs e)
    {
      UpdateConnexionStatus(
        Properties.Resources.ClientConnection_Error, 
        e.EndPointData.UniqueId, 
        ConnectionState.Disconnected,
        e.Exception);
      OnConnectionClosed(new ConnectionEventArgs(e.EndPointData));
    }

    void ClientConnection_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      UpdateConnexionStatus(
        Properties.Resources.ClientConnection_DisConnected, 
        e.EndPointData.UniqueId,
        ConnectionState.Disconnected);
      OnConnectionClosed(e);
    }

    void ClientConnection_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      OnDataReceived(e);
    }
    #endregion

    #region public propeties

    public bool IsConnected
    {
      get
      {
        return clientConnection != null && clientConnection.IsConnected;
      }
    }

    #endregion

    #region IDataReceived Members

    public ConnectionDataEventHandler DataReceived
    {
      get
      {
        return dataReceived;
      }
      set
      {
        dataReceived = value;
      }
    }

    #endregion

  }
}
