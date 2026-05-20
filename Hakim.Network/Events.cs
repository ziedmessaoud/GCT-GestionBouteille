using System;
using System.Collections.Generic;
using System.Text;

namespace Hakim.Network
{
  #region TerminalEventArgs


  public class TerminalEventArgs : EventArgs
  {
    public readonly Terminal Terminal;
    public readonly bool RemoveTerminal;
    public TerminalEventArgs(Terminal terminal): this (terminal, false){}
   
    public TerminalEventArgs(Terminal terminal, bool removeTerminal)
    {
      Terminal = terminal.Clone();
      RemoveTerminal = removeTerminal;
    }
  }

  public delegate void TerminalEventHandler(object sender, TerminalEventArgs e);
  
  #endregion


  #region ConnectionEventArgs

  public class ConnectionEventArgs : EventArgs
  {
    public readonly EndPointData EndPointData;
    public ConnectionEventArgs(EndPointData endPointData){
      EndPointData = endPointData;
    }
  }
  public delegate void ConnectionEventHandler(object sender, ConnectionEventArgs e);

  #endregion


  #region ConnectionErrorEventArgs
  public class ConnectionErrorEventArgs : ConnectionEventArgs
  {
    public readonly Exception Exception;

    public ConnectionErrorEventArgs(EndPointData endPointData) : this (endPointData, new Exception()){}

    public ConnectionErrorEventArgs(EndPointData endPointData, Exception exception): base (endPointData)
    {
      Exception = exception;
    }
  }

  public delegate void ConnectionErrorEventHandler(object sender, ConnectionErrorEventArgs e);

  #endregion

  #region ConnectionDataEventArgs

  public class ConnectionDataEventArgs : EventArgs
  {
    public readonly ConnectionData Data;
    public ConnectionDataEventArgs(ConnectionData data){ 
      Data = data;
    }
  }

  public delegate void ConnectionDataEventHandler(object sender, ConnectionDataEventArgs e);
  #endregion
}
