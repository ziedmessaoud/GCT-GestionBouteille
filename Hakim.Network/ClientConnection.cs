using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

namespace Hakim.Network
{
  public class ClientConnection : Connection
  {
    #region constructor

    public ClientConnection(string hostName, int port) : base(ConnectionType.Client) {
      EndPointData = new EndPointData(hostName, port);
      Name = "ClientConnection";
      SyncEvent.Set();
    }

    #endregion

    #region public methods
    public void RegisterTerminalCommand(ushort command)
    {
      Send((ushort) ServerCommands.RegisterTerminalCommand, BitConverter.GetBytes(command));
    }
    #endregion
  }
}
