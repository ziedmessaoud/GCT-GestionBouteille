using System;
using System.Collections.Generic;
using System.Text;
using Hakim.Network.Controls;
using System.Threading;

namespace Hakim.Network
{
  internal class TerminalServer : BaseServer
  {
    #region Fields

    readonly Dictionary<string, TerminalConnection> terminalConnections = new Dictionary<string, TerminalConnection>();
    public TerminalEventHandler TerminalStateChanged;
         
    #endregion
    
    #region Public methods

    internal void AddTerminal(Terminal terminal)
    {
      ConnectTerminal(terminal);
    }

    internal void AddTerminals(IList<Terminal> terminals)
    {
      if (terminals != null)
      {
        foreach (Terminal terminal in terminals)
        {
          ConnectTerminal(terminal);
        }
      }
    }

    internal void RemoveTerminal(Terminal terminal)
    {
      if (terminal == null)
      {
        return;
      }

      lock (terminalConnections)
      {
        if (terminalConnections.ContainsKey(terminal.UniqueId))
        {
          TerminalConnection terminalConnection = terminalConnections[terminal.UniqueId];
          if (terminalConnection != null)
          {
            terminalConnection.Close(false);
            return;
          }
          else
          {
            terminalConnections.Remove(terminal.UniqueId);
          }
        }
      }
    }

    internal void RemoveTerminals(IList<Terminal> terminals)
    {
      if (terminals != null)
      {
        foreach (Terminal terminal in terminals)
        {
          RemoveTerminal(terminal);
        }
      }
    }

    internal void Close()
    {
      if (terminalConnections != null)
      {
        lock (terminalConnections)
        {
          foreach (KeyValuePair<string, TerminalConnection> kvp in terminalConnections)
          {
            kvp.Value.Close(true);
          }
        }
      }
    }

    internal void Refresh()
    {
      if (terminalConnections != null)
      {
        lock (terminalConnections)
        {
          foreach (KeyValuePair<string, TerminalConnection> kvp in terminalConnections)
          {
            if (kvp.Value != null)
            {
              kvp.Value.RefreshConnection();
            }
          }
        }
      }
    }
   
    #endregion

    #region Terminals

    void Terminals_TerminalStateChanged(object sender, TerminalEventArgs e)
    {
      OnTerminalStateChanged(e);
    }
  
    #endregion

    #region private methods
    private void ConnectTerminal(Terminal terminal)
    {
      if (terminal == null)
      {
        return;
      }

      TerminalConnection terminalConnection = null;

      lock (terminalConnections)
      {
        if (terminalConnections.ContainsKey(terminal.UniqueId))
        {
          terminalConnection = terminalConnections[terminal.UniqueId];
          if (terminalConnection != null)
          {
            terminalConnection.RefreshConnection();
            return;
          }
          else
          {
            terminalConnections.Remove(terminal.UniqueId);
          }
        }
      }

      terminal.State = ConnectionState.Connecting;
      OnTerminalStateChanged(new TerminalEventArgs(terminal));

      terminalConnection = new TerminalConnection(terminal);
      if (terminalConnection != null)
      {
        terminalConnection.TerminalStateChanged += new TerminalEventHandler(TerminalConnection_TerminalStateChanged);
        terminalConnection.DataReceived = new ConnectionDataEventHandler(TerminalConnection_DataReceived);
        terminalConnection.ConnectionClosed += new ConnectionEventHandler(TerminalConnection_ConnectionClosed);
        terminalConnection.ConnectionError += new ConnectionErrorEventHandler(TerminalConnection_ConnectionError);

        lock (terminalConnections)
        {
          terminalConnections.Add(terminal.UniqueId, terminalConnection);
        }
        terminalConnection.Connect();
      }
    }

    void OnTerminalStateChanged(TerminalEventArgs e)
    {
      if (TerminalStateChanged != null)
      {
        TerminalStateChanged(this, e);
      }
    }

    void RemoveTerminalConnection(EndPointData endPointData)
    {
      if (endPointData != null)
      {
        lock (terminalConnections)
        {
          if (terminalConnections.ContainsKey(endPointData.UniqueId))
          {
            terminalConnections.Remove(endPointData.UniqueId);
          }
        }

      }
    }
    #endregion

    #region TerminalConnection

    void TerminalConnection_TerminalStateChanged(object sender, TerminalEventArgs e)
    {
      OnTerminalStateChanged(e);
      if (e.RemoveTerminal)
      {
        RemoveTerminalConnection(e.Terminal.EndPointData);
      }
    }

    void TerminalConnection_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      RemoveTerminalConnection(e.EndPointData);
    }

    void TerminalConnection_ConnectionError(object sender, ConnectionErrorEventArgs e)
    {
      RemoveTerminalConnection(e.EndPointData);
    }

    void TerminalConnection_DataReceived(object sender, ConnectionDataEventArgs e)
    {
      OnDataReceived(e);
    }

    #endregion

    #region overides

    internal override void Send(ConnectionData data)
    {
      if (data == null)
      {
        return;
      }

      lock (terminalConnections)
      {
        if (!EndPointData.IsEmpty(data.Target))
        {
          if (terminalConnections.ContainsKey(data.Target.UniqueId)){
            TerminalConnection terminalConnection = terminalConnections[data.Target.UniqueId];
            if (terminalConnection != null)
            {
              terminalConnection.Send(data);
            }
          }
        }
        else
        {

          foreach (KeyValuePair<string, TerminalConnection> kvp in terminalConnections)
          {
            if (kvp.Value != null && kvp.Value.IsConnected)
            {
              kvp.Value.Send(data);
            }
          }
        }
      }
    }
    #endregion

    #region internal methods
    internal List<Terminal> GetAllTerminals(bool onlyConnected)
    {
      List<Terminal> list = new List<Terminal>();
      lock (terminalConnections)
      {
        foreach (KeyValuePair<string, TerminalConnection> kvp in terminalConnections)
        {
          if (kvp.Value != null && (!onlyConnected || kvp.Value.IsConnected))
          {
              list.Add(kvp.Value.TerminalCopy);
          }
        }
      }
      return list;
    }
    #endregion


  }
}
