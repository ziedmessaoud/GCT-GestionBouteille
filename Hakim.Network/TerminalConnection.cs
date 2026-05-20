using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net.Sockets;
using System.Diagnostics;

namespace Hakim.Network
{
  internal class TerminalConnection : Connection
  {
    #region Fields
    Terminal terminal;
    bool removeAfterClosing;
    
    internal TerminalEventHandler TerminalStateChanged;
   
    #endregion

    #region Constructor

    internal TerminalConnection(Terminal terminal): base(ConnectionType.Terminal)
    {
      EndPointData = terminal.EndPointData;
      this.terminal = terminal.Clone();
      Name = "TerminalConnection";
      SyncEvent.Set();
    }

    #endregion

    #region internal Methods

    internal void Close(bool finalClose)
    {
      removeAfterClosing = !finalClose;
      Close();
      if (terminal.IsDisconnected && !finalClose)
      {
        RefreshConnection();
      }
    }
      
    #endregion

    #region overrides

    protected override void OnDataReceived(ConnectionDataEventArgs e)
    {
      if (e.Data != null)
      {
        e.Data.Target = new EndPointData(e.Data.Source);
        e.Data.Source = EndPointData.EndPoint;
      }
      base.OnDataReceived(e);
    }

    protected override void OnBeginConnection(ConnectionEventArgs e) {
      ChangeTerminalState(ConnectionState.Connecting);
    }

    protected override void OnConnectionEstablished(ConnectionEventArgs e)
    {
      ChangeTerminalState(ConnectionState.Connected);
    }

    protected override void OnConnectionClosed(ConnectionEventArgs e)
    {
      ChangeTerminalState(ConnectionState.Disconnected);
      if (removeAfterClosing)
      {
        base.OnConnectionClosed(e);
      }
    }

    protected override void OnTerminateConnection(ConnectionEventArgs e)
    {
      removeAfterClosing = false;
    }

    protected override void OnConnectionError(ConnectionErrorEventArgs e)
    {
      ChangeTerminalState(ConnectionState.Disconnected);
      if (removeAfterClosing) { 
        base.OnConnectionError(e);
      }
    }

    protected override bool TargetEnabled
    {
      get
      {
        return false;
      }
    }

    #endregion

    #region private Methods

    void ChangeTerminalState(ConnectionState state)
    {
      terminal.State = state;
      OnTerminalStateChanged(new TerminalEventArgs(terminal, removeAfterClosing));
    }

    void OnTerminalStateChanged(TerminalEventArgs e)
    {
      if (TerminalStateChanged != null)
      {
        TerminalStateChanged(this, e);
      }
    }

    #endregion

    #region Internal properties

    internal Terminal TerminalCopy
    {
      get
      {
        return terminal.Clone();
      }
    }
    #endregion

  }
}

