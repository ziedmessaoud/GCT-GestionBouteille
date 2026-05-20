using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Threading;

namespace Hakim.Network
{
  public class ClientServer : BaseServer
  {
    #region fields

    int Port;
    IPAddress IP;
    Thread thread;
    bool aborting;
    TcpListener listener;
    readonly Dictionary<string, ServerConnection> serverConnections = new Dictionary<string, ServerConnection>();
    readonly Dictionary<ushort, List<string>> RegistredCommands = new Dictionary<ushort, List<string>>();

    #endregion

    #region constructor

    public ClientServer(string hostName, int port)
    {
      Port = port;

      try
      {
        IPHostEntry host = Dns.GetHostEntry(hostName);

        foreach (IPAddress address in host.AddressList)
        {
          if (address.AddressFamily == AddressFamily.InterNetwork)
          {
            IP = address;
            break; // 🔥 IMPORTANT
          }
        }

        // 🔥 Sécurité si aucune IP trouvée
        if (IP == null)
        {
          IP = IPAddress.Any;
        }
      }
      catch (Exception ex)
      {
        Debug.WriteLine("Error resolving host: " + ex.Message);
        IP = IPAddress.Any; // fallback
      }

      thread = new Thread(new ThreadStart(Listen));
      thread.Start();
    }
    #endregion

    #region public Methods

    public void Close()
    {
      aborting = true;
      if (serverConnections != null)
      {
        foreach (KeyValuePair<string, ServerConnection> kvp in serverConnections)
        {
          kvp.Value.Close();
        }
      }
    }

    #endregion

    #region Thread methods

    private void Listen()
    {
     try
     {
      listener = new TcpListener(IP, Port);
      listener.Start();
        Debug.WriteLine("Server listening on: " + IP + ":" + Port);
        while (!aborting)
      {
        if (listener.Pending())
        {
          ServerConnection serverConnection = new ServerConnection(listener.AcceptTcpClient());
          if (serverConnection != null)
          {
            serverConnection.DataReceived = new ConnectionDataEventHandler(ServerConnection_DataReceived);
            serverConnection.ConnectionClosed += new ConnectionEventHandler(ServerConnection_ConnectionClosed);
            serverConnection.ConnectionError += new ConnectionErrorEventHandler(ServerConnection_ConnectionError);

            lock (serverConnections)
            {
              serverConnections.Add(serverConnection.UniqueID, serverConnection);
            }
            serverConnection.Connect();
          }
        }
        Thread.Sleep(50);
      }
     } 
      catch (Exception ex)
      {
       Debug.WriteLine("Server Thread Ended.\r\n" + ex.Message);
      }
      Debug.WriteLine("ClientServer Thread Ended.");
     }

    #endregion

    #region ServerConnection

    void ServerConnection_ConnectionClosed(object sender, ConnectionEventArgs e)
    {
      RemoveServerConnection(e.EndPointData);
    }

    void ServerConnection_ConnectionError(object sender, ConnectionErrorEventArgs e)
    {
      RemoveServerConnection(e.EndPointData);
    }

    void ServerConnection_DataReceived(object sender, ConnectionDataEventArgs e)
    {
       OnDataReceived(e);
    }

    #endregion

    #region private methods

    void RemoveServerConnection(EndPointData endPointData)
    {
      if (endPointData != null)
      {
        lock (serverConnections)
        {
          if (serverConnections.ContainsKey(endPointData.UniqueId))
          {
            serverConnections.Remove(endPointData.UniqueId);
          }
        }

      }
    }
    #endregion

    #region overides

    internal override void Send(ConnectionData data)
    {
      if (data == null)
      {
        return;
      }

      lock (serverConnections)
      {
        if (!EndPointData.IsEmpty(data.Target))
        {
          if (serverConnections.ContainsKey(data.Target.UniqueId))
          {
            ServerConnection serverConnection = serverConnections[data.Target.UniqueId];
            if (serverConnection != null)
            {
              serverConnection.Send(data);
            }
          }
        }
        else
        {
          foreach (KeyValuePair<string, ServerConnection> kvp in serverConnections)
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

    internal void RegisterCommand(ConnectionData data)
    {
      ushort commandToRegister = BitConverter.ToUInt16(Entities.GetBytes(data.Content), 0);
      if (commandToRegister > 0)
      {
        lock (RegistredCommands)
        {
          List<string> list = null;
          if (RegistredCommands.ContainsKey(commandToRegister))
          {
            list = RegistredCommands[commandToRegister];
            if (list == null)
            {
              list = new List<string>();
              RegistredCommands[commandToRegister] = list;
            }
          }
          else
          {
            list = new List<string>();
            RegistredCommands.Add(commandToRegister, list);
          }
          string uniqueId = new EndPointData(data.Source).UniqueId;
          if (!list.Contains(uniqueId))
          {
            list.Add(uniqueId);
          }
        }
      }
    }


    internal void UnRegisterCommand(ConnectionData data)
    {
      ushort commandToUnRegister = BitConverter.ToUInt16(Entities.GetBytes(data.Content), 0);
      if (commandToUnRegister > 0)
      {
        lock (RegistredCommands)
        {
          List<string> list = null;
          if (RegistredCommands.ContainsKey(commandToUnRegister))
          {
            string uniqueId = new EndPointData(data.Source).UniqueId;
            list = RegistredCommands[commandToUnRegister];
            if (list != null && list.Contains(uniqueId))
            {
              list.Remove(uniqueId);
              if (list.Count == 0)
              {
                RegistredCommands.Remove(commandToUnRegister);
              }
            }
          }
        }
      }
    }
    internal void CheckRegistredCommands(ConnectionData data)
    {
      lock (RegistredCommands)
      {
        if (RegistredCommands.ContainsKey(data.Command))
        {
          List<string> list = RegistredCommands[data.Command];
          if (list != null)
          {
            foreach (string uniqueId in list)
            {
              lock (serverConnections)
              {
                if (serverConnections.ContainsKey(uniqueId))
                {
                  serverConnections[uniqueId].Send(data);
                }
              }
            }
          }
        }
      }
    }
    #endregion
  }
}
