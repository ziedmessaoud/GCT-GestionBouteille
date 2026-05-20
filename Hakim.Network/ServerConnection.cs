using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Diagnostics;
using System.Net;

namespace Hakim.Network
{
  internal class ServerConnection : Connection
  {
    #region Constructor

    internal ServerConnection(TcpClient client) : base(ConnectionType.Server)  {
      EndPointData = new EndPointData(client.Client.RemoteEndPoint as IPEndPoint);
      Client = client;
      Name = "ServerConnection";
      SyncEvent.Set();
    }

    #endregion

  }
}
